using AutoMapper;
using Spd.Manager.Shared;
using Spd.Resource.Repository;
using Spd.Resource.Repository.Contact;
using Spd.Resource.Repository.Identity;
using Spd.Resource.Repository.Org;
using Spd.Resource.Repository.PortalUser;
using Spd.Resource.Repository.User;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Spd.Manager.Screening
{
    internal class UserProfileMappings : Profile
    {
        public UserProfileMappings()
        {
            CreateMap<OrgResult, OrgSettings>();
            CreateMap<UserResult, UserInfo>()
               .ForMember(d => d.OrgName, opt => opt.Ignore())
               .ForMember(d => d.OrgSettings, opt => opt.Ignore())
               .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.Id))
               .ForMember(d => d.OrgRegistrationId, opt => opt.Ignore())
               .ForMember(d => d.OrgId, opt => opt.MapFrom(s => s.OrganizationId));

            CreateMap<Identity, ApplicantProfileResponse>()
                .ForMember(d => d.ApplicantId, opt => opt.MapFrom(s => s.ContactId))
                .ForMember(d => d.Email, opt => opt.MapFrom(s => s.EmailAddress))
            ;

            CreateMap<PortalUserResp, IdirUserProfileResponse>()
               .ForMember(d => d.OrgId, opt => opt.MapFrom(s => s.OrganizationId))
               .ForMember(d => d.IdentityProviderType, opt => opt.MapFrom(s => IdentityProviderTypeCode.Idir))
               .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.Id));

            CreateMap<ManageApplicantProfileCommand, CreateContactCmd>()
               .ForMember(d => d.Sub, opt => opt.MapFrom(s => s.BcscIdentityInfo.Sub))
               .IncludeBase<ManageApplicantProfileCommand, ContactCmd>();

            CreateMap<ManageApplicantProfileCommand, UpdateContactCmd>()
                .IncludeBase<ManageApplicantProfileCommand, ContactCmd>();

            CreateMap<ManageApplicantProfileCommand, ContactCmd>()
               .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.BcscIdentityInfo.FirstName))
               .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.BcscIdentityInfo.LastName))
               .ForMember(d => d.EmailAddress, opt => opt.MapFrom(s => s.BcscIdentityInfo.Email))
               .ForMember(d => d.MiddleName1, opt => opt.MapFrom(s => s.BcscIdentityInfo.MiddleName1))
               .ForMember(d => d.MiddleName2, opt => opt.MapFrom(s => s.BcscIdentityInfo.MiddleName2))
               .ForMember(d => d.BirthDate, opt => opt.MapFrom(s => s.BcscIdentityInfo.BirthDate))
               .ForMember(d => d.Gender, opt => opt.MapFrom(s => GetGenderEnum(s.BcscIdentityInfo.Gender)));

            CreateMap<ContactResp, ApplicantProfileResponse>()
               .ForMember(d => d.ApplicantId, opt => opt.MapFrom(s => s.Id))
               .ForMember(d => d.Email, opt => opt.MapFrom(s => s.EmailAddress))
               .ForMember(d => d.Gender, opt => opt.MapFrom(s => GetGenderCode(s.Gender)))
               .ForMember(d => d.ResidentialAddress, opt => opt.MapFrom(s => GetResidentialAddress(s.ResidentialAddress)));
        }
        //.ForMember(d => d.Gender, opt => opt.MapFrom(s => GetGenderCode(s.Gender).ToString()))
        private static GenderCode? GetGenderCode(GenderEnum? gender) =>
            gender switch
            {
                GenderEnum.M => GenderCode.M,
                GenderEnum.F => GenderCode.F,
                GenderEnum.U => GenderCode.U,
                _ => null
            };

        private static Address? GetResidentialAddress(ResidentialAddr? address) =>
            address == null
                ? null
                : new Address
                {
                    AddressLine1 = address.AddressLine1,
                    AddressLine2 = address.AddressLine2,
                    City = address.City,
                    Country = address.Country,
                    PostalCode = address.PostalCode,
                    Province = address.Province
                };

        public static GenderEnum? GetGenderEnum(string? bscsGender)
        {
            if (bscsGender == null) return null;
            string? str = bscsGender?.ToLower();
            GenderEnum? gender = str switch
            {
                "female" => GenderEnum.F,
                "male" => GenderEnum.M,
                "diverse" => GenderEnum.U,
                _ => null,
            };
            return gender;
        }
    }
}
