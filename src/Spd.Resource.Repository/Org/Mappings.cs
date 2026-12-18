using AutoMapper;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Resource.Repository.Org
{
    public class Mappings : Profile
    {
        public Mappings()
        {
            _ = CreateMap<Org, Account>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.AccountId, opt =>
            {
                // Only map key for new destination objects; skip for updates to existing Dataverse entities.
                opt.PreCondition((src, dest) => dest == null);
                opt.MapFrom(s => s.Id);
            })
            .ForMember(d => d.Address1_City, opt => opt.MapFrom(s => s.AddressCity))
            .ForMember(d => d.Address1_Country, opt => opt.MapFrom(s => s.AddressCountry))
            .ForMember(d => d.Address1_PostalCode, opt => opt.MapFrom(s => s.AddressPostalCode))
            .ForMember(d => d.Address1_StateOrProvince, opt => opt.MapFrom(s => s.AddressProvince))
            .ForMember(d => d.Address1_Line1, opt => opt.MapFrom(s => s.AddressLine1))
            .ForMember(d => d.Address1_Line2, opt => opt.MapFrom(s => s.AddressLine2))
            .ForMember(d => d.EmailAddress1, opt => opt.MapFrom(s => s.Email))
            .ForMember(d => d.Spd_WorksWith, opt => opt.MapFrom(s => GetOrganizationClientBase(s.EmployeeInteractionType)))
            .ForMember(d => d.Telephone1, opt => opt.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Spd_PayerPreference, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<PayerPreferenceTypeCode, Spd_PayerType>(s.PayerPreference)))
            .ForMember(d => d.Spd_HaveContractors, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<BooleanTypeCode, Spd_YesNo>(s.ContractorsNeedVulnerableSectorScreening)))
            .ForMember(d => d.Spd_HaveLicenseesOrRegistrants, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<BooleanTypeCode, Spd_YesNo>(s.LicenseesNeedVulnerableSectorScreening)))
            .ReverseMap()
            .ForMember(d => d.PayerPreference, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<Spd_PayerType, PayerPreferenceTypeCode>((int?)s.Spd_PayerPreference) ?? PayerPreferenceTypeCode.Organization))
            .ForMember(d => d.ContractorsNeedVulnerableSectorScreening, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<Spd_YesNo, BooleanTypeCode>((int?)s.Spd_HaveContractors) ?? BooleanTypeCode.Yes))
            .ForMember(d => d.EmployeeInteractionType, opt => opt.MapFrom(s => GetEmployeeInteractionCode(s.Spd_WorksWith)))
            .ForMember(d => d.OrgRegistrationId, opt => opt.MapFrom(s =>
                s.Spd_OrgRegistrationId == null ? (Guid?)null : s.Spd_OrgRegistrationId.Id))
            .ForMember(d => d.LicenseesNeedVulnerableSectorScreening, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<Spd_YesNo, BooleanTypeCode>((int?)s.Spd_HaveLicenseesOrRegistrants)));

            _ = CreateMap<Account, OrgResult>()
            .IncludeBase<Account, Org>()
            .ForMember(d => d.GenericUploadEnabled, opt => opt.MapFrom(s => s.Spd_AllowGenericUploads == Spd_YesNo.Yes))
            .ForMember(d => d.OrganizationName, opt => opt.MapFrom(s => s.Name))
            .ForMember(d => d.OrganizationLegalName, opt => opt.MapFrom(s => s.Spd_OrganizationLegalName))
            .ForMember(d => d.MaxContacts, opt => opt.MapFrom(s =>
                s.Spd_MaximumNumberOfContacts.HasValue && s.Spd_NoOfPrimaryAuthorizedContacts.HasValue
                    ? s.Spd_MaximumNumberOfContacts.Value + s.Spd_NoOfPrimaryAuthorizedContacts.Value
                    : 0))
            .ForMember(d => d.ParentOrgId, opt => opt.MapFrom(s =>
                s.ParentAccountId == null ? (Guid?)null : s.ParentAccountId.Id))
            .ForMember(d => d.MaxPrimaryContacts, opt => opt.MapFrom(s => s.Spd_NoOfPrimaryAuthorizedContacts ?? 0))
            .ForMember(d => d.ServiceTypes, opt => opt.MapFrom(s => GetServiceTypeEnums(s.Spd_Account_Spd_ServiceType)))
            .ForMember(d => d.AccessCode, opt => opt.MapFrom(s => s.Spd_AccessCode))
            .ForMember(d => d.HasInvoiceSupport, opt => opt.MapFrom(s => s.Spd_EligibleForCreditPayment == Spd_YesNo.Yes))
            .ForMember(d => d.EmployeeOrganizationTypeCode, opt => opt.MapFrom(s =>
                DynamicsContextLookupHelpers.GetTypeFromTypeId(s.Spd_OrganizationTypeId == null ? (Guid?)null : s.Spd_OrganizationTypeId.Id).Item1))
            .ForMember(d => d.VolunteerOrganizationTypeCode, opt => opt.MapFrom(s =>
                DynamicsContextLookupHelpers.GetTypeFromTypeId(s.Spd_OrganizationTypeId == null ? (Guid?)null : s.Spd_OrganizationTypeId.Id).Item2))
            .ForMember(d => d.IsActive, opt => opt.MapFrom(s => s.StateCode != Account_StateCode.Inactive));
        }

        private static Spd_OrganizationClientBase? GetOrganizationClientBase(EmployeeInteractionTypeCode? code)
        {
            return code switch
            {
                EmployeeInteractionTypeCode.Children => Spd_OrganizationClientBase.Children,
                EmployeeInteractionTypeCode.Adults => Spd_OrganizationClientBase.VulnerableAdults,
                EmployeeInteractionTypeCode.ChildrenAndAdults => Spd_OrganizationClientBase.ChildrenAndVulnerableAdults,
                _ => null
            };
        }

        private static EmployeeInteractionTypeCode? GetEmployeeInteractionCode(Spd_OrganizationClientBase? code)
        {
            return code switch
            {
                Spd_OrganizationClientBase.Children => EmployeeInteractionTypeCode.Children,
                Spd_OrganizationClientBase.VulnerableAdults => EmployeeInteractionTypeCode.Adults,
                Spd_OrganizationClientBase.ChildrenAndVulnerableAdults => EmployeeInteractionTypeCode.ChildrenAndAdults,
                _ => null
            };
        }

        private static IEnumerable<ServiceTypeEnum> GetServiceTypeEnums(IEnumerable<Spd_ServiceType>? serviceTypes)
        {
            if (serviceTypes == null)
                return Array.Empty<ServiceTypeEnum>();

            return serviceTypes
                .Select(serviceType => DynamicsContextLookupHelpers.GetServiceTypeName(serviceType.Spd_ServiceTypeId))
                .Select(name => Enum.TryParse<ServiceTypeEnum>(name, out ServiceTypeEnum serviceType) ? (ServiceTypeEnum?)serviceType : null)
                .Where(serviceType => serviceType.HasValue)
                .Select(serviceType => serviceType.GetValueOrDefault());
        }
    }
}
