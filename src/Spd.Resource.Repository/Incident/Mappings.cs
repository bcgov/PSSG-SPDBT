using AutoMapper;
using Microsoft.Xrm.Sdk;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Resource.Repository.Incident
{
    internal class Mappings : Profile
    {
        public Mappings()
        {
            CreateMap<global::Spd.Utilities.Dataverse.EarlyBound.Incident, IncidentResp>()
                .ConvertUsing((src, destination, context) => new IncidentResp
                {
                    ApplicationId = src.Spd_ApplicationId != null ? src.Spd_ApplicationId.Id : Guid.Empty,
                    IncidentId = src.IncidentId ?? Guid.Empty,
                    OrgId = src.Spd_OrganizationId != null ? src.Spd_OrganizationId.Id : null,
                    Title = src.Title ?? string.Empty,
                    ApproverName = src.Spd_DSGApproverName,
                    ApproverTitle = TryGetAliasedString(src, "spd_approver.spd_title"),
                    Conditions = Enumerable.Empty<Condition>()
                });

            CreateMap<Spd_LicenceCondition, Condition>()
                .ConvertUsing(src => new Condition
                {
                    Id = src.Spd_LicenceConditionId ?? Guid.Empty,
                    Name = src.Spd_ConditionName ?? string.Empty
                });
        }

        private static string TryGetAliasedString(Entity entity, string key)
        {
            if (!entity.Attributes.TryGetValue(key, out object? raw))
            {
                return "";
            }

            if (raw is not AliasedValue alias)
            {
                return "";
            }

            return alias.Value as string ?? "";
        }
    }
}
