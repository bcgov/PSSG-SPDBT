using AutoMapper;
using Microsoft.Xrm.Sdk;
using Spd.Resource.Repository.ApplicationInvite;
using Spd.Resource.Repository.Incident;
using Spd.Resource.Repository.Payment;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Shared.Tools;
using Spd.Utilities.Dataverse.EarlyBound;
using CrmContact = Spd.Utilities.Dataverse.EarlyBound.Contact;
using CrmIncident = Spd.Utilities.Dataverse.EarlyBound.Incident;

namespace Spd.Resource.Repository.Application
{
    internal partial class Mappings : Profile
    {
        public Mappings()
        {
            _ = CreateMap<ApplicationCreateCmd, Spd_Application>()
                .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(d => d.Spd_Origin, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetOptionset<ApplicationOriginTypeEnum, Incident_CaseOriginCode>(s.OriginTypeCode)))
                .ForMember(d => d.Spd_FirstName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.GivenName)))
                .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName1)))
                .ForMember(d => d.Spd_MiddleName2, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName2)))
                .ForMember(d => d.Spd_LastName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Surname)))
                .ForMember(d => d.Spd_EmailAddress1, opt => opt.MapFrom(s => s.EmailAddress))
                .ForMember(d => d.Spd_DateOfBirth, opt => opt.MapFrom(s => GetDateTime(s.DateOfBirth)))
                .ForMember(d => d.Spd_PhoneNumber, opt => opt.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Spd_BcDriversLicense, opt => opt.MapFrom(s => s.DriversLicense))
                .ForMember(d => d.Spd_Birthplace, opt => opt.MapFrom(s => s.BirthPlace))
                .ForMember(d => d.Spd_ContractedCompanyName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.ContractedCompanyName)))
                .ForMember(d => d.Spd_ApplicantsPosition, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.JobTitle)))
                .ForMember(d => d.Spd_AddressLine1, opt => opt.MapFrom(s => s.AddressLine1))
                .ForMember(d => d.Spd_AddressLine2, opt => opt.MapFrom(s => s.AddressLine2))
                .ForMember(d => d.Spd_City, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.City)))
                .ForMember(d => d.Spd_PostalCode, opt => opt.MapFrom(s => s.PostalCode))
                .ForMember(d => d.Spd_Province, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Province)))
                .ForMember(d => d.Spd_Country, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Country)))
                .ForMember(d => d.Spd_SubmittedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(d => d.Spd_Declaration, opt => opt.MapFrom(s => s.AgreeToCompleteAndAccurate))
                .ForMember(d => d.Spd_Consent, opt => opt.MapFrom(s => s.AgreeToConsent))
                .ForMember(d => d.Spd_Payer, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetOptionset<PayerPreferenceTypeCode, Spd_PayerType>(s.PayeeType)))
                .ForMember(d => d.Spd_DeclarationDate, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(d => d.Spd_IdentityConfirmed, opt => opt.MapFrom(s => s.HaveVerifiedIdentity))
                .ForMember(d => d.Spd_ScreeningRequestType, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetOptionset<ScreenTypeEnum, Spd_ScreeningRequestType>(s.ScreeningType)))
                .ForMember(d => d.Spd_Sex, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetSpdSex(s.GenderCode)))
                .ForMember(d => d.Spd_EmployeeId, opt => opt.MapFrom(s => s.EmployeeId))
                .ForMember(d => d.Spd_UploadId, opt => opt.MapFrom(s => s.UploadId))
                .ForMember(d => d.StatusCode, opt => opt.MapFrom(s => GetInitialStatusCode(s.HaveVerifiedIdentity)))
                .ForMember(d => d.StateCode, opt => opt.MapFrom(_ => Spd_Application_StateCode.Active))
                .ForMember(d => d.Spd_OrganizationId, opt => opt.MapFrom(s => CreateOrganizationReference(s.OrgId)))
                .ForMember(d => d.Spd_ParentOrganizationId, opt => opt.MapFrom(s => CreateParentOrganizationReference(s.ParentOrgId)))
                .ForMember(d => d.Spd_SubmittedBy, opt => opt.MapFrom(s => CreateSubmittedByReference(s.CreatedByUserId)))
                .ForMember(d => d.Spd_ServiceTypeId, opt => opt.MapFrom(s => GetServiceTypeReference(s.ServiceType)));

            _ = CreateMap<AliasCreateCmd, Spd_Alias>()
                .ForMember(d => d.Spd_AliasId, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(d => d.Spd_AliasType, opt => opt.MapFrom(_ => Spd_AliasType.FormerName))
                .ForMember(d => d.Spd_FirstName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.GivenName)))
                .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName1)))
                .ForMember(d => d.Spd_MiddleName2, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName2)))
                .ForMember(d => d.Spd_Surname, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Surname)));

            _ = CreateMap<ApplicationCreateCmd, CrmContact>()
                .ForMember(d => d.ContactId, opt => opt.Ignore())
                .ForMember(d => d.FirstName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.GivenName)))
                .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName1)))
                .ForMember(d => d.Spd_MiddleName2, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName2)))
                .ForMember(d => d.LastName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Surname)))
                .ForMember(d => d.EmailAddress1, opt => opt.MapFrom(s => s.EmailAddress))
                .ForMember(d => d.JobTitle, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.JobTitle)))
                .ForMember(d => d.Spd_Sex, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetSpdSex(s.GenderCode)))
                .ForMember(d => d.GenderCode, opt => opt.Ignore())
                .ForMember(d => d.Birthdate, opt => opt.MapFrom(s => GetDateTime(s.DateOfBirth)))
                .ForMember(d => d.Telephone1, opt => opt.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Spd_BcDriversLicense, opt => opt.MapFrom(s => s.DriversLicense))
                .ForMember(d => d.Spd_Birthplace, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.BirthPlace)))
                .ForMember(d => d.Address1_Line1, opt => opt.MapFrom(s => s.AddressLine1))
                .ForMember(d => d.Address1_Line2, opt => opt.MapFrom(s => s.AddressLine2))
                .ForMember(d => d.Address1_City, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.City)))
                .ForMember(d => d.Address1_PostalCode, opt => opt.MapFrom(s => s.PostalCode))
                .ForMember(d => d.Address1_StateOrProvince, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Province)))
                .ForMember(d => d.Address1_Country, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Country)));

            _ = CreateMap<Spd_Application, ApplicationResult>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Spd_ApplicationId ?? Guid.Empty))
                .ForMember(d => d.OrgId, opt => opt.MapFrom(s => GetReferenceIdOrEmpty(s.Spd_OrganizationId)))
                .ForMember(d => d.ApplicationNumber, opt => opt.MapFrom(s => s.Spd_Name))
                .ForMember(d => d.ApplicationPortalStatus, opt => opt.MapFrom(s => GetPortalStatus(s.Spd_PortalStatus)))
                .ForMember(d => d.GivenName, opt => opt.MapFrom(s => s.Spd_FirstName))
                .ForMember(d => d.MiddleName1, opt => opt.MapFrom(s => s.Spd_MiddleName1))
                .ForMember(d => d.MiddleName2, opt => opt.MapFrom(s => s.Spd_MiddleName2))
                .ForMember(d => d.Surname, opt => opt.MapFrom(s => s.Spd_LastName))
                .ForMember(d => d.JobTitle, opt => opt.MapFrom(s => s.Spd_ApplicantsPosition))
                .ForMember(d => d.PayeeType, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetEnum<Spd_PayerType, PayerPreferenceTypeCode>((int?)s.Spd_Payer)))
                .ForMember(d => d.EmailAddress, opt => opt.MapFrom(s => s.Spd_EmailAddress1))
                .ForMember(d => d.ContractedCompanyName, opt => opt.MapFrom(s => s.Spd_ContractedCompanyName))
                .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => GetDateOnly(s.Spd_DateOfBirth)))
                .ForMember(d => d.CreatedOn, opt => opt.MapFrom(s => GetDateTimeOffset(s.CreatedOn)))
                .ForMember(d => d.HaveVerifiedIdentity, opt => opt.MapFrom(s => s.Spd_IdentityConfirmed))
                .ForMember(d => d.CaseStatus, opt => opt.MapFrom(s => GetCaseStatus(s.Spd_CaseStatus)))
                .ForMember(d => d.CaseSubStatus, opt => opt.MapFrom(s => GetSubStatusEnum(s.Spd_CaseSubStatus)))
                .ForMember(d => d.OrgName, opt => opt.MapFrom(s => GetReferenceName(s.Spd_OrganizationId)))
                .ForMember(d => d.ServiceType, opt => opt.MapFrom(s => GetServiceType(GetNullableReferenceId(s.Spd_ServiceTypeId))))
                .ForMember(d => d.PaidOn, opt => opt.MapFrom(s => GetDateTimeOffset(s.Spd_PaidOn)))
                .ForMember(d => d.PaymentTypeCode, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetEnum<PaymentTypeOptionSet, PaymentTypeEnum>((int?)s.Spd_PaymentType)))
                .ForMember(d => d.ScreeningType, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetEnum<Spd_ScreeningRequestType, ScreenTypeEnum>((int?)s.Spd_ScreeningRequestType)))
                .ForMember(d => d.NumberOfAttempts, opt => opt.MapFrom(s => s.Spd_NumberOfAttempts))
                .ForMember(d => d.ApplicantId, opt => opt.MapFrom(s => GetNullableReferenceId(s.Spd_ApplicantId)));

            _ = CreateMap<Spd_ClearanceAccess, ClearanceAccessResp>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Spd_ClearanceAccessId ?? Guid.Empty))
                .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.Spd_ApplicantFirstName))
                .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.Spd_ApplicantLastName))
                .ForMember(d => d.Facility, opt => opt.MapFrom(s => s.Spd_ContractedCompanyName))
                .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Spd_EmailAddress1))
                .ForMember(d => d.ExpiresOn, opt => opt.MapFrom(s => GetDateTimeOffset(s.Spd_ExpiryDate)))
                .ForMember(d => d.ClearanceId, opt => opt.MapFrom(s => GetReferenceIdOrEmpty(s.Spd_ClearanceId)))
                .ForMember(d => d.ClearanceAccessNumber, opt => opt.MapFrom(s => s.Spd_ClearanceAccessNumber))
                .ForMember(d => d.Status, opt => opt.MapFrom(s => GetStatusCodeString(s.StatusCode)));

            _ = CreateMap<Spd_GenericUpload, BulkHistoryResp>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Spd_GenericUploadId ?? Guid.Empty))
                .ForMember(d => d.BatchNumber, opt => opt.MapFrom(s => s.Spd_BatchNumber))
                .ForMember(d => d.FileName, opt => opt.MapFrom(s => s.Spd_FileName))
                .ForMember(d => d.UploadedDateTime, opt => opt.MapFrom(s => GetRequiredDateTimeOffset(s.Spd_DateTimeUploaded)))
                .ForMember(d => d.UploadedByUserFullName, opt => opt.MapFrom(s => GetReferenceName(s.Spd_UploadedBy)));

            _ = CreateMap<Spd_Clearance, ClearanceResp>()
                .ForMember(d => d.OrgId, opt => opt.MapFrom(s => GetOrgIdFromRelatedIncident(s.Spd_Incident_Spd_Clearance)))
                .ForMember(d => d.ApplicationId, opt => opt.MapFrom(s => GetApplicationIdFromRelatedIncident(s.Spd_Incident_Spd_Clearance)))
                .ForMember(d => d.GrantedDate, opt => opt.MapFrom(s => GetDateTimeOffset(s.Spd_DateGranted)))
                .ForMember(d => d.ExpiryDate, opt => opt.MapFrom(s => GetDateTimeOffset(s.Spd_ExpiryDate)))
                .ForMember(d => d.WorkWith, opt => opt.MapFrom(s => GetEmployeeInteractionCode(s.Spd_WorksWith)))
                .ForMember(d => d.ServiceType, opt => opt.MapFrom(s => GetRequiredServiceType(GetNullableReferenceId(s.Spd_ServiceType))))
                .ForMember(d => d.ClearanceId, opt => opt.MapFrom(s => s.Spd_ClearanceId ?? Guid.Empty));
        }

        private static Spd_Application_StatusCode GetInitialStatusCode(bool? haveVerifiedIdentity) =>
            haveVerifiedIdentity == true
                ? Spd_Application_StatusCode.PaymentPending
                : Spd_Application_StatusCode.ApplicantVerification;

        private static EntityReference CreateOrganizationReference(Guid orgId) =>
            new(Account.EntityLogicalName, orgId);

        private static EntityReference? CreateParentOrganizationReference(Guid? parentOrgId) =>
            parentOrgId.HasValue
                ? new EntityReference(Account.EntityLogicalName, parentOrgId.Value)
                : null;

        private static EntityReference? CreateSubmittedByReference(Guid createdByUserId) =>
            createdByUserId != Guid.Empty
                ? new EntityReference(Spd_PortalUser.EntityLogicalName, createdByUserId)
                : null;

        private static Guid GetReferenceIdOrEmpty(EntityReference? reference) => reference?.Id ?? Guid.Empty;

        private static Guid? GetNullableReferenceId(EntityReference? reference) => reference?.Id;

        private static string? GetReferenceName(EntityReference? reference) => reference?.Name;

        private static string? GetStatusCodeString(object? statusCode) => statusCode?.ToString();

        private static Guid GetOrgIdFromRelatedIncident(CrmIncident? incident) =>
            incident?.Spd_OrganizationId?.Id ?? Guid.Empty;

        private static Guid GetApplicationIdFromRelatedIncident(CrmIncident? incident) =>
            incident?.Spd_ApplicationId?.Id ?? Guid.Empty;

        private static DateTime? GetDateTime(DateOnly? value) =>
            value.HasValue ? value.Value.ToDateTime(TimeOnly.MinValue) : null;

        private static DateOnly? GetDateOnly(DateTime? value) =>
            value.HasValue ? DateOnly.FromDateTime(value.Value) : null;

        private static DateTimeOffset? GetDateTimeOffset(DateTime? value)
        {
            if (!value.HasValue)
                return null;

            DateTime dateTime = value.Value;
            if (dateTime.Kind == DateTimeKind.Unspecified)
                dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

            return new DateTimeOffset(dateTime);
        }

        private static DateTimeOffset GetRequiredDateTimeOffset(DateTime? value) =>
            GetDateTimeOffset(value) ?? throw new InvalidOperationException("Generic upload timestamp is missing.");

        private static EntityReference? GetServiceTypeReference(ServiceTypeEnum? serviceType)
        {
            if (!serviceType.HasValue)
                return null;

            Guid? serviceTypeId = DataverseContextLookupHelpers.GetServiceTypeGuid(serviceType.Value.ToString());
            return serviceTypeId.HasValue
                ? new EntityReference(Spd_ServiceType.EntityLogicalName, serviceTypeId.Value)
                : null;
        }

        private static ServiceTypeEnum? GetServiceType(Guid? serviceTypeId)
        {
            if (!serviceTypeId.HasValue)
                return null;

            return Enum.Parse<ServiceTypeEnum>(DataverseContextLookupHelpers.GetServiceTypeName(serviceTypeId));
        }

        private static ServiceTypeEnum GetRequiredServiceType(Guid? serviceTypeId) =>
            GetServiceType(serviceTypeId) ?? throw new InvalidOperationException("Clearance service type is missing.");

        private static ApplicationPortalStatusEnum? GetPortalStatus(Spd_PortalStatus? status)
        {
            if (!status.HasValue)
                return null;

            return status.Value switch
            {
                Spd_PortalStatus.CompletedRiskFound => ApplicationPortalStatusEnum.RiskFound,
                Spd_PortalStatus.ClosedNoApplicantConsent => ApplicationPortalStatusEnum.ClosedNoConsent,
                _ => Enum.Parse<ApplicationPortalStatusEnum>(status.Value.ToString())
            };
        }

        private static CaseStatusEnum? GetCaseStatus(string? status) =>
            Enum.TryParse(status, true, out CaseStatusEnum result) ? result : null;

        private static CaseSubStatusEnum? GetSubStatusEnum(string? status) =>
            Enum.TryParse(status, true, out CaseSubStatusEnum result) ? result : null;

        private static EmployeeInteractionTypeCode? GetEmployeeInteractionCode(Spd_OrganizationClientBase? code) =>
            code switch
            {
                Spd_OrganizationClientBase.Children => EmployeeInteractionTypeCode.Children,
                Spd_OrganizationClientBase.VulnerableAdults => EmployeeInteractionTypeCode.Adults,
                Spd_OrganizationClientBase.ChildrenAndVulnerableAdults => EmployeeInteractionTypeCode.ChildrenAndAdults,
                _ => null
            };
    }
}
