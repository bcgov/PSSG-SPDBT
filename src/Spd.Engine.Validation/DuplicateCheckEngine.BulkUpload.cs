using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Engine.Validation
{
    internal partial class DuplicateCheckEngine : IDuplicateCheckEngine
    {
        public async Task<BulkUploadAppDuplicateCheckResponse> BulkUploadAppDuplicateCheckAsync(BulkUploadAppDuplicateCheckRequest bulkCheckRequest, CancellationToken ct)
        {
            List<AppBulkDuplicateCheckResult> results = new List<AppBulkDuplicateCheckResult>();
            List<QueryExpression> queries = new List<QueryExpression>();
            foreach (var check in bulkCheckRequest.BulkDuplicateChecks)
            {
                //check duplicates in tsv
                var duplicatedInTsv = bulkCheckRequest.BulkDuplicateChecks
                    .FirstOrDefault(c => c.FirstName == check.FirstName &&
                        c.LastName == check.LastName &&
                        c.DateOfBirth == check.DateOfBirth &&
                        c.OrgId == check.OrgId &&
                        c.LineNumber != check.LineNumber);

                var result = _mapper.Map<AppBulkDuplicateCheckResult>(check);
                if (duplicatedInTsv != null)
                {
                    result.HasPotentialDuplicateInTsv = true;
                    result.HasPotentialDuplicate = true;
                    result.Msg = $"this is duplicate to line {duplicatedInTsv.LineNumber}; ";
                }
                results.Add(result);

                //add query to list for batch query.
                queries.Add(GetAppDuplicateCheckQuery(check));
            }

            //check duplicates in existing apps
            int begin = 0;
            int oneBatchMaxQuery = 100; // A maximum number of '100' query operations and change sets are allowed in a batch message
            while (begin < queries.Count)
            {
                int len = queries.Count - begin;
                if (len > oneBatchMaxQuery)
                    len = oneBatchMaxQuery;
                List<QueryExpression> exeQueries = queries.GetRange(begin, len);

                ct.ThrowIfCancellationRequested();
                ExecuteMultipleRequest batchRequest = new()
                {
                    Settings = new ExecuteMultipleSettings
                    {
                        ContinueOnError = false,
                        ReturnResponses = true
                    },
                    Requests = new OrganizationRequestCollection()
                };
                foreach (QueryExpression query in exeQueries)
                {
                    batchRequest.Requests.Add(new RetrieveMultipleRequest { Query = query });
                }

                ExecuteMultipleResponse checkAppResponse = (ExecuteMultipleResponse)_context.Execute(batchRequest);
                if (checkAppResponse.Responses.Count != exeQueries.Count)
                    throw new InvalidOperationException("Dataverse did not return a response for every bulk duplicate check.");

                foreach (ExecuteMultipleResponseItem responseItem in checkAppResponse.Responses)
                {
                    ct.ThrowIfCancellationRequested();
                    if (responseItem.Fault != null)
                        throw new InvalidOperationException($"Dataverse bulk duplicate check failed: {responseItem.Fault.Message}");
                    if (responseItem.Response is not RetrieveMultipleResponse retrieveResponse)
                        throw new InvalidOperationException("Dataverse returned an unexpected response for a bulk duplicate check.");

                    List<Spd_Application> applications = retrieveResponse.EntityCollection.Entities
                        .Select(entity => (Spd_Application)entity)
                        .ToList();
                    if (applications.Any() && MeetDuplicateStatusCriteria(applications))
                    {
                        int lineNumber = begin + responseItem.RequestIndex + 1;
                        var result = results.FirstOrDefault(r => r.LineNumber == lineNumber);
                        if (result != null)
                        {
                            result.HasPotentialDuplicate = true;
                            result.HasPotentialDuplicateInDb = true;
                            result.Msg = $"{result.Msg}there is potential duplicates in existing application.";
                        }
                    }
                }
                begin += len;
            }

            return new BulkUploadAppDuplicateCheckResponse(results.Where(r => r.HasPotentialDuplicate).ToList());
        }

        private QueryExpression GetAppDuplicateCheckQuery(AppDuplicateCheck check)
        {
            return new QueryExpression(Spd_Application.EntityLogicalName)
            {
                ColumnSet = new ColumnSet(true),
                Criteria = new FilterExpression(LogicalOperator.And)
                {
                    Conditions =
                    {
                        new ConditionExpression(Spd_Application.Fields.Spd_OrganizationId, ConditionOperator.Equal, check.OrgId),
                        new ConditionExpression(Spd_Application.Fields.Spd_FirstName, ConditionOperator.Equal, check.FirstName),
                        new ConditionExpression(Spd_Application.Fields.Spd_LastName, ConditionOperator.Equal, check.LastName),
                        new ConditionExpression(Spd_Application.Fields.Spd_DateOfBirth, ConditionOperator.On, check.DateOfBirth)
                    }
                }
            };
        }

        private bool MeetDuplicateStatusCriteria(List<Spd_Application> apps)
        {
            if (apps.Any(a => a.StateCode == Spd_Application_StateCode.Active)) return true;

            DateTimeOffset completedAppCutOffTime = DateTimeOffset.UtcNow.AddDays(-28);
            foreach (Spd_Application app in apps)
            {
                _context.LoadProperty(app, nameof(Spd_Application.Spd_Spd_Application_Incident));
                var relatedCases = app.Spd_Spd_Application_Incident.ToList();
                if (relatedCases.Any(c => c.StateCode == Incident_StateCode.Active ||
                        (c.ModifiedOn > completedAppCutOffTime && (c.StatusCode == Incident_StatusCode.Cancelled || c.StatusCode == Incident_StatusCode.Completed))))
                    return true;
            }
            return false;
        }

    }
}