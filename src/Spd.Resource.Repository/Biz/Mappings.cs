using AutoMapper;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Resource.Repository.Biz
{
    public class Mappings : Profile
    {
        public Mappings()
        {
            CreateMap<Biz, Account>()
                .ForMember(d => d.AccountId, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.EmailAddress1, opt => opt.MapFrom(s => s.Email))
                .ForMember(d => d.Telephone1, opt => opt.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Name, opt => opt.MapFrom(s => s.BizName))
                .ForMember(d => d.Spd_OrgGuid, opt => opt.MapFrom(s =>
                    s.BizGuid.HasValue ? s.BizGuid.Value.ToString() : null))
                .ForMember(d => d.Spd_OrganizationLegalName, opt => opt.MapFrom(s => s.BizLegalName))
                .ForMember(d => d.Address1_City, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.City))
                .ForMember(d => d.Address1_Country, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.Country))
                .ForMember(d => d.Address1_PostalCode, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.PostalCode))
                .ForMember(d => d.Address1_StateOrProvince, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.Province))
                .ForMember(d => d.Address1_Line1, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.AddressLine1))
                .ForMember(d => d.Address1_Line2, opt => opt.MapFrom(s =>
                    s.MailingAddress == null ? null : s.MailingAddress.AddressLine2))
                .ForMember(d => d.Spd_BcBusinessAddressCity, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.City))
                .ForMember(d => d.Spd_BcBusinessAddressCountry, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.Country))
                .ForMember(d => d.Spd_BcBusinessAddressPostalCode, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.PostalCode))
                .ForMember(d => d.Spd_BcBusinessAddressProvince, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.Province))
                .ForMember(d => d.Spd_BcBusinessAddressLine1, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.AddressLine1))
                .ForMember(d => d.Spd_BcBusinessAddressLine2, opt => opt.MapFrom(s =>
                    s.BCBusinessAddress == null ? null : s.BCBusinessAddress.AddressLine2))
                .ForMember(d => d.Address2_City, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.City))
                .ForMember(d => d.Address2_Country, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.Country))
                .ForMember(d => d.Address2_PostalCode, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.PostalCode))
                .ForMember(d => d.Address2_StateOrProvince, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.Province))
                .ForMember(d => d.Address2_Line1, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.AddressLine1))
                .ForMember(d => d.Address2_Line2, opt => opt.MapFrom(s =>
                    s.BusinessAddress == null ? null : s.BusinessAddress.AddressLine2))
                .ForMember(d => d.Spd_BusinessManagerFirstName, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.GivenName))
                .ForMember(d => d.Spd_BusinessManagerSurname, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.Surname))
                .ForMember(d => d.Spd_BusinessManagerMiddleName1, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.MiddleName1))
                .ForMember(d => d.Spd_BusinessManagerMiddleName2, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.MiddleName2))
                .ForMember(d => d.Spd_BusinessmanAgeRemail, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.EmailAddress))
                .ForMember(d => d.Spd_BusinessManagerPhone, opt => opt.MapFrom(s =>
                    s.BizManagerContactInfo == null ? null : s.BizManagerContactInfo.PhoneNumber));

            CreateMap<Account, Biz>()
                .ForMember(d => d.Id, opt => opt.MapFrom(s => s.AccountId ?? Guid.Empty))
                .ForMember(d => d.Email, opt => opt.MapFrom(s => s.EmailAddress1))
                .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.Telephone1))
                .ForMember(d => d.BizName, opt => opt.MapFrom(s => s.Name))
                .ForMember(d => d.BizLegalName, opt => opt.MapFrom(s => s.Spd_OrganizationLegalName))
                .ForMember(d => d.BizGuid, opt => opt.MapFrom(s => ParseGuid(s.Spd_OrgGuid)))
                .ForMember(d => d.MailingAddress, opt => opt.MapFrom(s => GetMailingAddress(s)))
                .ForMember(d => d.BusinessAddress, opt => opt.MapFrom(s => GetBusinessAddress(s)))
                .ForMember(d => d.BCBusinessAddress, opt => opt.MapFrom(s => GetBCBusinessAddress(s)))
                .ForMember(d => d.BizManagerContactInfo, opt => opt.MapFrom(s => GetBizManagerContactInfo(s)));

            CreateMap<Account, BizResult>()
                .IncludeBase<Account, Biz>()
                .ForMember(d => d.MaxContacts, opt => opt.MapFrom(s =>
                    s.Spd_MaximumNumberOfContacts.HasValue && s.Spd_NoOfPrimaryAuthorizedContacts.HasValue
                        ? s.Spd_MaximumNumberOfContacts.Value + s.Spd_NoOfPrimaryAuthorizedContacts.Value
                        : 0))
                .ForMember(d => d.ParentBizId, opt => opt.MapFrom(s =>
                    s.ParentAccountId == null ? (Guid?)null : s.ParentAccountId.Id))
                .ForMember(d => d.MaxPrimaryContacts, opt => opt.MapFrom(s =>
                    s.Spd_NoOfPrimaryAuthorizedContacts ?? 0))
                .ForMember(d => d.ServiceTypes, opt => opt.MapFrom(s =>
                    GetServiceTypeEnums(s.Spd_Account_Spd_ServiceType)))
                .ForMember(d => d.AccessCode, opt => opt.MapFrom(s => s.Spd_AccessCode))
                .ForMember(d => d.BizType, opt => opt.MapFrom(s =>
                    SharedMappingFuncs.GetBizTypeEnum(s.Spd_LicensingBusinessType)))
                .ForMember(d => d.SoleProprietorSwlContactInfo, opt => opt.Ignore())
                .ForMember(d => d.BranchAddresses, opt => opt.Ignore())
                .AfterMap((s, d, context) => d.BranchAddresses = GetBranchAddrs(s, context));

            CreateMap<UpdateBizCmd, Account>()
                .IncludeBase<Biz, Account>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.AccountId, opt => opt.Ignore())
                .ForMember(d => d.Spd_LicensingBusinessType, opt => opt.MapFrom(s => GetBusinessType(s.BizType)))
                .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

            CreateMap<CreateBizCmd, Account>()
                .IncludeBase<Biz, Account>()
                .ForMember(d => d.AccountId, opt => opt.MapFrom(_ => Guid.NewGuid()))
                .ForMember(d => d.Spd_LicensingBusinessType, opt => opt.MapFrom(s => GetBusinessType(s.BizType)));

            CreateMap<Spd_Address, BranchAddr>()
                .ForMember(d => d.AddressLine1, opt => opt.MapFrom(s => s.Spd_Address1))
                .ForMember(d => d.AddressLine2, opt => opt.MapFrom(s => s.Spd_Address2))
                .ForMember(d => d.City, opt => opt.MapFrom(s => s.Spd_City))
                .ForMember(d => d.Province, opt => opt.MapFrom(s => s.Spd_ProvinceState))
                .ForMember(d => d.PostalCode, opt => opt.MapFrom(s => s.Spd_PostalCode))
                .ForMember(d => d.Country, opt => opt.MapFrom(s => s.Spd_Country))
                .ForMember(d => d.BranchId, opt => opt.MapFrom(s => s.Spd_AddressId))
                .ForMember(d => d.BranchManager, opt => opt.MapFrom(s => s.Spd_BranchManagerName))
                .ForMember(d => d.BranchPhoneNumber, opt => opt.MapFrom(s => s.Spd_BranchPhone))
                .ForMember(d => d.BranchEmailAddr, opt => opt.MapFrom(s => s.Spd_BranchEmail));
        }

        private static IEnumerable<ServiceTypeEnum> GetServiceTypeEnums(IEnumerable<Spd_ServiceType>? serviceTypes)
        {
            if (serviceTypes == null)
                return Array.Empty<ServiceTypeEnum>();

            return serviceTypes
                .Select(serviceType => DataverseContextLookupHelpers.GetServiceTypeName(serviceType.Spd_ServiceTypeId))
                .Select(name => Enum.TryParse<ServiceTypeEnum>(name, out ServiceTypeEnum serviceType)
                    ? (ServiceTypeEnum?)serviceType
                    : null)
                .Where(serviceType => serviceType.HasValue)
                .Select(serviceType => serviceType.GetValueOrDefault());
        }

        private static IEnumerable<BranchAddr> GetBranchAddrs(Account account, ResolutionContext context)
        {
            bool includeMainOffice = context.TryGetItems(out var items)
                && items != null
                && items.TryGetValue("includeMainOffice", out object? value)
                && value is true;

            IEnumerable<Spd_Address> addresses = account.Spd_Organization_Addresses ?? [];
            IEnumerable<Spd_Address> filteredAddresses = addresses.Where(address =>
                (address.Spd_Type == Spd_AddressType.Branch ||
                 (includeMainOffice && address.Spd_Type == Spd_AddressType.MainOffice)) &&
                address.StateCode == Spd_Address_StateCode.Active);

            return context.Mapper.Map<IEnumerable<BranchAddr>>(filteredAddresses);
        }

        private static Addr GetMailingAddress(Account account)
        {
            return new Addr
            {
                AddressLine1 = account.Address1_Line1,
                AddressLine2 = account.Address1_Line2,
                City = account.Address1_City,
                Country = account.Address1_Country,
                PostalCode = account.Address1_PostalCode,
                Province = account.Address1_StateOrProvince
            };
        }

        private static Addr GetBusinessAddress(Account account)
        {
            return new Addr
            {
                AddressLine1 = account.Address2_Line1,
                AddressLine2 = account.Address2_Line2,
                City = account.Address2_City,
                Country = account.Address2_Country,
                PostalCode = account.Address2_PostalCode,
                Province = account.Address2_StateOrProvince
            };
        }

        private static Addr GetBCBusinessAddress(Account account)
        {
            return new Addr
            {
                AddressLine1 = account.Spd_BcBusinessAddressLine1,
                AddressLine2 = account.Spd_BcBusinessAddressLine2,
                City = account.Spd_BcBusinessAddressCity,
                Country = account.Spd_BcBusinessAddressCountry,
                PostalCode = account.Spd_BcBusinessAddressPostalCode,
                Province = account.Spd_BcBusinessAddressProvince
            };
        }

        private static ContactInfo GetBizManagerContactInfo(Account account)
        {
            return new ContactInfo
            {
                GivenName = account.Spd_BusinessManagerFirstName,
                Surname = account.Spd_BusinessManagerSurname,
                MiddleName1 = account.Spd_BusinessManagerMiddleName1,
                MiddleName2 = account.Spd_BusinessManagerMiddleName2,
                EmailAddress = account.Spd_BusinessmanAgeRemail,
                PhoneNumber = account.Spd_BusinessManagerPhone
            };
        }

        private static Guid? ParseGuid(string? value)
        {
            return value == null ? null : Guid.Parse(value);
        }

        private static Spd_BusinessType? GetBusinessType(BizTypeEnum? bizType)
        {
            return SharedMappingFuncs.GetSpdBusinessType(bizType);
        }
    }
}
