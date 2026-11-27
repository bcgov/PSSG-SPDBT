using AutoMapper;
using Microsoft.Dynamics.CRM.Microsoft.Dynamics.CRM;
using Spd.Resource.Repository.Alias;
using Spd.Utilities.Shared.Tools;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Dataverse.EarlyBound;
using CrmContact = Spd.Utilities.Dataverse.EarlyBound.Contact;

namespace Spd.Resource.Repository.PersonLicApplication;

internal class Mappings : Profile
{
    public Mappings()
    {
        _ = CreateMap<LicenceApplication, CrmContact>()
        .ForMember(d => d.FirstName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.GivenName)))
        .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName1)))
        .ForMember(d => d.Spd_MiddleName2, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName2)))
        .ForMember(d => d.LastName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Surname)))
        .ForMember(d => d.EmailAddress1, opt => opt.MapFrom(s => s.ContactEmailAddress))
        .ForMember(d => d.Spd_Sex, opt => opt.MapFrom(s => SharedMappingFuncs.GetGender(s.GenderCode)))
        .ForMember(d => d.GenderCode, opt => opt.Ignore())
        .ForMember(d => d.Birthdate, opt => opt.MapFrom(s => SharedMappingFuncs.GetDateFromDateOnly(s.DateOfBirth)))
        .ForMember(d => d.Telephone1, opt => opt.MapFrom(s => s.ContactPhoneNumber))
        .ForMember(d => d.Spd_BcDriversLicense, opt => opt.MapFrom(s => s.BcDriversLicenceNumber))
        .ForMember(d => d.Spd_Birthplace, opt => opt.Ignore())
        .ForMember(d => d.Address1_Line1, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).AddressLine1)))
        .ForMember(d => d.Address1_Line2, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).AddressLine2)))
        .ForMember(d => d.Address1_City, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).City)))
        .ForMember(d => d.Address1_PostalCode, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).PostalCode)))
        .ForMember(d => d.Address1_StateOrProvince, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).Province)))
        .ForMember(d => d.Address1_Country, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : StringHelper.SanitizeEmpty(GetMailingAddress(s).Country)))
        .ForMember(d => d.Address2_Line1, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.AddressLine1)))
        .ForMember(d => d.Address2_Line2, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.AddressLine2)))
        .ForMember(d => d.Address2_City, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.City)))
        .ForMember(d => d.Address2_PostalCode, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.PostalCode)))
        .ForMember(d => d.Address2_StateOrProvince, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.Province)))
        .ForMember(d => d.Address2_Country, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : StringHelper.SanitizeEmpty(s.ResidentialAddressData.Country)))
        .ForMember(d => d.Spd_SelfDisclosure, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasCriminalHistory)))
        .ForMember(d => d.Spd_SelfDisclosureDetails, opt => opt.MapFrom(s => s.CriminalChargeDescription))
        .ForMember(d => d.Spd_PeaceOfficer, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsPoliceOrPeaceOfficer)))
        .ForMember(d => d.Spd_PeaceOfficerStatus, opt => opt.MapFrom(s => SharedMappingFuncs.GetPoliceRoleOptionSet(s.PoliceOfficerRoleCode)))
        .ForMember(d => d.Spd_PeaceOfficerOther, opt => opt.MapFrom(s => s.OtherOfficerRole ?? string.Empty))
        .ForMember(d => d.Spd_MentalHealthCondition, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsTreatedForMHC)))
        .ForMember(d => d.Spd_HairColour, opt => opt.MapFrom(s => SharedMappingFuncs.GetHairColor(s.HairColourCode)))
        .ForMember(d => d.Spd_EyeColour, opt => opt.MapFrom(s => SharedMappingFuncs.GetEyeColor(s.EyeColourCode)))
        .ForMember(d => d.Spd_Height, opt => opt.MapFrom(s => SharedMappingFuncs.GetHeightStr(s.Height, s.HeightUnitCode)))
        .ForMember(d => d.Spd_Weight, opt => opt.MapFrom(s => SharedMappingFuncs.GetWeightStr(s.Weight, s.WeightUnitCode)))
        .ReverseMap()
        .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => SharedMappingFuncs.GetDateOnly(s.Birthdate)))
        .ForMember(d => d.GenderCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetGenderEnum((int)s.Spd_Sex)))
        .ForMember(d => d.MailingAddressData, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)))
        .ForMember(d => d.ResidentialAddressData, opt => opt.MapFrom(s => SharedMappingFuncs.GetResidentialAddressData(s)))
        .ForMember(d => d.IsMailingTheSameAsResidential, opt => opt.MapFrom(s => SharedMappingFuncs.IsMailingResidentialSame(s)))
        .ForMember(d => d.HasCriminalHistory, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int)s.Spd_SelfDisclosure)))
        .ForMember(d => d.IsPoliceOrPeaceOfficer, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int)s.Spd_PeaceOfficer)))
        .ForMember(d => d.PoliceOfficerRoleCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetPoliceRoleEnum((int)s.Spd_PeaceOfficerStatus)))
        .ForMember(d => d.IsTreatedForMHC, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int)s.Spd_MentalHealthCondition)))
        .ForMember(d => d.GivenName, opt => opt.MapFrom(s => s.FirstName))
        .ForMember(d => d.MiddleName1, opt => opt.MapFrom(s => s.Spd_MiddleName1))
        .ForMember(d => d.MiddleName2, opt => opt.MapFrom(s => s.Spd_MiddleName2))
        .ForMember(d => d.Surname, opt => opt.MapFrom(s => s.LastName))
        .ForMember(d => d.BcDriversLicenceNumber, opt => opt.Ignore());

        _ = CreateMap<contact, LicenceApplicationResp>()
        .IncludeBase<contact, LicenceApplication>();

        _ = CreateMap<CreateLicenceApplicationCmd, contact>()
        .IncludeBase<LicenceApplication, contact>()
        .ForMember(d => d.contactid, opt => opt.MapFrom(s => Guid.NewGuid()));

        _ = CreateMap<LicenceApplication, Spd_Application>()
         .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(s => Guid.NewGuid()))
         .ForMember(d => d.Spd_LicenceApplicationType, opt => opt.MapFrom(s => SharedMappingFuncs.GetLicenceApplicationTypeOptionSet(s.ApplicationTypeCode)))
         .ForMember(d => d.Spd_FirstName, opt => opt.MapFrom(s => s.GivenName))
         .ForMember(d => d.Spd_LastName, opt => opt.MapFrom(s => s.Surname))
         .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => s.MiddleName1))
         .ForMember(d => d.Spd_MiddleName2, opt => opt.MapFrom(s => s.MiddleName2))
         .ForMember(d => d.Spd_Origin, opt => opt.MapFrom(s => (int)SharedMappingFuncs.GetOptionset<ApplicationOriginTypeEnum, ApplicationOriginOptionSet>(s.ApplicationOriginTypeCode)))
         .ForMember(d => d.Spd_Payer, opt => opt.MapFrom(s => (int)PayerPreferenceOptionSet.Applicant))
         .ForMember(d => d.Spd_DateOfBirth, opt => opt.MapFrom(s => SharedMappingFuncs.GetDateFromDateOnly(s.DateOfBirth)))
         .ForMember(d => d.Spd_Sex, opt => opt.MapFrom(s => SharedMappingFuncs.GetGender(s.GenderCode)))
         .ForMember(d => d.Spd_LicenceTerm, opt => opt.MapFrom(s => GetLicenceTerm(s.LicenceTermCode)))
         .ForMember(d => d.Spd_CriminalHistory, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasCriminalHistory)))
         .ForMember(d => d.Spd_BcDriversLicense, opt => opt.MapFrom(s => s.BcDriversLicenceNumber))
         .ForMember(d => d.Spd_ApplicantHairColour, opt => opt.MapFrom(s => SharedMappingFuncs.GetHairColor(s.HairColourCode)))
         .ForMember(d => d.Spd_ApplicantEyeColour, opt => opt.MapFrom(s => SharedMappingFuncs.GetEyeColor(s.EyeColourCode)))
         .ForMember(d => d.Spd_Height, opt => opt.MapFrom(s => SharedMappingFuncs.GetHeightStr(s.Height, s.HeightUnitCode)))
         .ForMember(d => d.Spd_Weight, opt => opt.MapFrom(s => SharedMappingFuncs.GetWeightStr(s.Weight, s.WeightUnitCode)))
         .ForMember(d => d.Spd_EmailAddress1, opt => opt.MapFrom(s => s.ContactEmailAddress))
         .ForMember(d => d.Spd_PhoneNumber, opt => opt.MapFrom(s => s.ContactPhoneNumber))
         .ForMember(d => d.Spd_AddressLine1, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).AddressLine1))
         .ForMember(d => d.Spd_AddressLine2, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).AddressLine2))
         .ForMember(d => d.Spd_City, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).City))
         .ForMember(d => d.Spd_Province, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).Province))
         .ForMember(d => d.Spd_Country, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).Country))
         .ForMember(d => d.Spd_PostalCode, opt => opt.MapFrom(s => GetMailingAddress(s) == null ? null : GetMailingAddress(s).PostalCode))
         .ForMember(d => d.Spd_ResidentialAddress1, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.AddressLine1))
         .ForMember(d => d.Spd_ResidentialAddress2, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.AddressLine2))
         .ForMember(d => d.Spd_ResidentialCity, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.City))
         .ForMember(d => d.Spd_ResidentialCountry, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.Country))
         .ForMember(d => d.Spd_ResidentialProvince, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.Province))
         .ForMember(d => d.Spd_ResidentialPostalCode, opt => opt.MapFrom(s => s.ResidentialAddressData == null ? null : s.ResidentialAddressData.PostalCode))
         .ForMember(d => d.Spd_PeaceOfficer, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsPoliceOrPeaceOfficer)))
         .ForMember(d => d.Spd_PoliceBackgroundRole, opt => opt.MapFrom(s => SharedMappingFuncs.GetPoliceRoleOptionSet(s.PoliceOfficerRoleCode)))
         .ForMember(d => d.Spd_PoliceBackgroundOther, opt => opt.MapFrom(s => s.OtherOfficerRole))
         .ForMember(d => d.Spd_MentalHealthCondition, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsTreatedForMHC)))
         .ForMember(d => d.Spd_RequestRestraints, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.CarryAndUseRestraints)))
         .ForMember(d => d.Spd_CanadianCitizen, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsCanadianCitizen)))
         .ForMember(d => d.Spd_HasDriversLicence, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasBcDriversLicence)))
         .ForMember(d => d.Spd_HasExpiredLicence, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasExpiredLicence)))
         .ForMember(d => d.Spd_HasPreviousNames, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasPreviousName)))
         .ForMember(d => d.Spd_BusinessType, opt => opt.MapFrom(s => SharedMappingFuncs.GetBizType(s.BizTypeCode)))
         .ForMember(d => d.Spd_RequestDogs, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.UseDogs)))
         .ForMember(d => d.StateCode, opt => opt.MapFrom(s => DataverseConstants.StateCode_Active))
         .ForMember(d => d.Spd_RequestDogsReasons, opt => opt.MapFrom(s => SharedMappingFuncs.GetDogReasonOptionSets(s.IsDogsPurposeDetectionDrugs, s.IsDogsPurposeProtection, s.IsDogsPurposeDetectionExplosives)))
         .ForMember(d => d.Spd_SubmittedOn, opt => opt.Ignore())
         .ForMember(d => d.Spd_Declaration, opt => opt.MapFrom(s => s.AgreeToCompleteAndAccurate))
         .ForMember(d => d.Spd_Consent, opt => opt.MapFrom(s => s.AgreeToCompleteAndAccurate))
         .ForMember(d => d.Spd_DeclarationDate, opt => opt.MapFrom(s => SharedMappingFuncs.GetDeclarationDate(s.AgreeToCompleteAndAccurate)))
         .ForMember(d => d.Spd_LegalNameChange, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.HasLegalNameChanged)))
         .ForMember(d => d.Spd_EmployerAddress1, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.AddressLine1)))
         .ForMember(d => d.Spd_EmployerAddress2, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.AddressLine2)))
         .ForMember(d => d.Spd_EmployerCity, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.City)))
         .ForMember(d => d.Spd_EmployerCountry, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.Country)))
         .ForMember(d => d.Spd_EmployerPostalCode, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.PostalCode)))
         .ForMember(d => d.Spd_EmployerProvince, opt => opt.MapFrom(s => s.EmployerPrimaryAddress == null ? null : StringHelper.SanitizeEmpty(s.EmployerPrimaryAddress.Province)))
         .ForMember(d => d.Spd_EmployerEmail, opt => opt.MapFrom(s => StringHelper.SanitizeEmpty(s.SupervisorEmailAddress)))
         .ForMember(d => d.Spd_EmployerPhoneNumber, opt => opt.MapFrom(s => StringHelper.SanitizeEmpty(s.SupervisorPhoneNumber)))
         .ForMember(d => d.Spd_EmployerContactName, opt => opt.MapFrom(s => StringHelper.SanitizeEmpty(s.SupervisorName)))
         .ForMember(d => d.Spd_EmployerName, opt => opt.MapFrom(s => StringHelper.SanitizeEmpty(s.EmployerName)))
         .ForMember(d => d.Spd_Rationale, opt => opt.MapFrom(s => s.Rationale))
         .ForMember(d => d.Spd_PermitPurposeOther, opt => opt.MapFrom(s => s.PermitOtherRequiredReason))
         .ForMember(d => d.Spd_ResideInCanada, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsCanadianResident)))
         .ForMember(d => d.Spd_PermitPurpose, opt => opt.MapFrom(s => SharedMappingFuncs.GetPermitPurposeOptionSets(s.PermitPurposeEnums)))
         .ForMember(d => d.Spd_UploadedDocuments, opt => opt.MapFrom(s => SharedMappingFuncs.GetUploadedDocumentOptionSets(s.UploadedDocumentEnums)))
         .ForMember(d => d.Spd_CriminalChargesConvictionsDetails, opt => opt.MapFrom(s => s.CriminalChargeDescription))
         .ForMember(d => d.Spd_PortalModifiedOn, opt => opt.MapFrom(s => DateTimeOffset.UtcNow))
         .ForMember(d => d.Spd_IdentityConfirmed, opt => opt.MapFrom(s => SharedMappingFuncs.GetIdentityConfirmed(s.ApplicationOriginTypeCode, s.ApplicationTypeCode)))
         .ReverseMap()
         .ForMember(d => d.ServiceTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetServiceType(s.Spd_ServiceTypeId.Id)))
         .ForMember(d => d.ApplicationTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetLicenceApplicationTypeEnum((int?)s.Spd_LicenceApplicationType)))
         .ForMember(d => d.GenderCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetGenderEnum((int?)s.Spd_Sex)))
         .ForMember(d => d.BizTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetBizTypeEnum((int?)s.Spd_BusinessType)))
         .ForMember(d => d.LicenceTermCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetLicenceTermEnum((int?)s.Spd_LicenceTerm)))
         .ForMember(d => d.ApplicationOriginTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetEnum<ApplicationOriginOptionSet, ApplicationOriginTypeEnum>((int?)s.Spd_Origin)))
         .ForMember(d => d.HasCriminalHistory, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_CriminalHistory)))
         .ForMember(d => d.HairColourCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetHairColorEnum((int?)s.Spd_ApplicantHairColour)))
         .ForMember(d => d.EyeColourCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetEyeColorEnum((int?)s.Spd_ApplicantEyeColour)))
         .ForMember(d => d.MailingAddressData, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)))
         .ForMember(d => d.ResidentialAddressData, opt => opt.MapFrom(s => SharedMappingFuncs.GetResidentialAddressData(s)))
         .ForMember(d => d.IsMailingTheSameAsResidential, opt => opt.Ignore())
         .ForMember(d => d.Height, opt => opt.MapFrom(s => SharedMappingFuncs.GetHeightNumber(s.Spd_Height)))
         //Todo fix mapping
         //.ForMember(d => d.HasLegalNameChanged, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_HasLegalNameChanged)))
         .ForMember(d => d.HeightUnitCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetHeightUnitCode(s.Spd_Height)))
         .ForMember(d => d.Weight, opt => opt.MapFrom(s => SharedMappingFuncs.GetWeightNumber(s.Spd_Weight)))
         .ForMember(d => d.WeightUnitCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetWeightUnitCode(s.Spd_Weight)))
         //Todo fix mapping
         //.ForMember(d => d.IsPoliceOrPeaceOfficer, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_IsPoliceOrPeaceOfficer)))
         //.ForMember(d => d.IsTreatedForMHC, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_IsTreatedForMHC)))
         //.ForMember(d => d.IsDogsPurposeProtection, opt => opt.MapFrom(s => SharedMappingFuncs.GetDogReasonFlag(s.Spd_RequestDogsReasons, RequestDogPurposeOptionSet.Protection)))
         //.ForMember(d => d.IsDogsPurposeDetectionDrugs, opt => opt.MapFrom(s => SharedMappingFuncs.GetDogReasonFlag(s.Spd_RequestDogsReasons, RequestDogPurposeOptionSet.DetectionDrugs)))
         //.ForMember(d => d.IsDogsPurposeDetectionExplosives, opt => opt.MapFrom(s => SharedMappingFuncs.GetDogReasonFlag(s.Spd_RequestDogsReasons, RequestDogPurposeOptionSet.DetectionExplosives)))
         //.ForMember(d => d.CarryAndUseRestraints, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_CarryAndUseRestraints)))
         //.ForMember(d => d.IsCanadianCitizen, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_IsCanadianCitizen)))
         //.ForMember(d => d.HasBcDriversLicence, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_HasBcDriversLicence)))
         //.ForMember(d => d.HasExpiredLicence, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_HasExpiredLicence)))
         //.ForMember(d => d.HasPreviousName, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_HasPreviousName)))
         //.ForMember(d => d.UseDogs, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_UseDogs)))
         .ForMember(d => d.PoliceOfficerRoleCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetPoliceRoleEnum((int?)s.Spd_PoliceBackgroundRole)))
         .ForMember(d => d.CategoryCodes, opt => opt.MapFrom(s => SharedMappingFuncs.GetWorkerCategoryTypeEnums(s.Spd_Application_Spd_LicenceCategory)))
         .ForMember(d => d.ExpiredLicenceId, opt => opt.MapFrom(s => s.Spd_CurrentExpiredLicenceId == null ? (Guid?)null : s.Spd_CurrentExpiredLicenceId.Id))
         .ForMember(d => d.EmployerPrimaryAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetEmployerAddressData(s)))
         .ForMember(d => d.IsCanadianResident, opt => opt.MapFrom(s => SharedMappingFuncs.GetBool((int?)s.Spd_ResideInCanada)))
         .ForMember(d => d.PermitPurposeEnums, opt => opt.MapFrom(s => s.Spd_PermitPurpose))
         .ForMember(d => d.UploadedDocumentEnums, opt => opt.MapFrom(s => s.Spd_UploadedDocuments))
         .ForMember(d => d.SupervisorEmailAddress, opt => opt.MapFrom(s => s.Spd_EmployerEmail))
         .ForMember(d => d.SupervisorPhoneNumber, opt => opt.MapFrom(s => s.Spd_EmployerPhoneNumber))
         .ForMember(d => d.SupervisorName, opt => opt.MapFrom(s => s.Spd_EmployerContactName))
         .ForMember(d => d.EmployerName, opt => opt.MapFrom(s => s.Spd_EmployerName));

        _ = CreateMap<CreateLicenceApplicationCmd, spd_application>()
          .ForMember(d => d.spd_applicationid, opt => opt.MapFrom(s => Guid.NewGuid()))
          .ForMember(d => d.spd_submittedon, opt => opt.MapFrom(s => DateTimeOffset.UtcNow))
          .ForMember(d => d.spd_updatesummary, opt => opt.MapFrom(s => s.ChangeSummary))
          .IncludeBase<LicenceApplication, spd_application>();

        _ = CreateMap<SaveLicenceApplicationCmd, spd_application>()
          .ForMember(d => d.statuscode, opt => opt.MapFrom(s => SharedMappingFuncs.GetApplicationStatus(s.ApplicationStatusEnum)))
          .ForMember(d => d.spd_applicationid, opt => opt.MapFrom(s => s.LicenceAppId ?? Guid.NewGuid()))
          .IncludeBase<LicenceApplication, spd_application>();

        _ = CreateMap<SaveLicenceApplicationCmd, contact>()
          .IncludeBase<LicenceApplication, contact>();

        _ = CreateMap<spd_application, LicenceApplicationResp>()
          .ForMember(d => d.ContactId, opt => opt.MapFrom(s => s.spd_ApplicantId_contact.contactid))
          .ForMember(d => d.ExpiryDate, opt => opt.MapFrom(s => s.spd_CurrentExpiredLicenceId == null ? null : SharedMappingFuncs.GetDateOnlyFromDateTimeOffset(s.spd_CurrentExpiredLicenceId.spd_expirydate)))
          .ForMember(d => d.ApplicationPortalStatus, opt => opt.MapFrom(s => s.spd_portalstatus == null ? null : ((ApplicationPortalStatus)s.spd_portalstatus.Value).ToString()))
          .ForMember(d => d.CaseNumber, opt => opt.MapFrom(s => s.spd_name))
          .ForMember(d => d.LicenceAppId, opt => opt.MapFrom(s => s.spd_applicationid))
          .ForMember(d => d.OriginalLicenceTermCode, opt => opt.MapFrom(s => s.spd_CurrentExpiredLicenceId == null ? null : SharedMappingFuncs.GetLicenceTermEnum(s.spd_CurrentExpiredLicenceId.spd_licenceterm)))
          .ForMember(d => d.ExpiredLicenceNumber, opt => opt.MapFrom(s => s.spd_CurrentExpiredLicenceId == null ? null : s.spd_CurrentExpiredLicenceId.spd_licencenumber))
          .ForMember(d => d.SoleProprietorBizAppId, opt => opt.MapFrom(s => DataverseContextLookupHelpers.GetServiceTypeName(s._spd_servicetypeid_value) == ServiceTypeEnum.SecurityWorkerLicence.ToString() ? s._spd_businesslicenseid_value : null))
          .IncludeBase<spd_application, LicenceApplication>();

        _ = CreateMap<AliasResp, spd_alias>()
          .ForMember(d => d.spd_firstname, opt => opt.MapFrom(s => s.GivenName))
          .ForMember(d => d.spd_surname, opt => opt.MapFrom(s => s.Surname))
          .ForMember(d => d.spd_middlename1, opt => opt.MapFrom(s => s.MiddleName1))
          .ForMember(d => d.spd_middlename2, opt => opt.MapFrom(s => s.MiddleName2))
          .ForMember(d => d.spd_source, opt => opt.MapFrom(s => AliasSourceTypeOptionSet.UserEntered))
          .ReverseMap();
    }

    private static int? GetLicenceTerm(LicenceTermEnum? code)
    {
        if (code == null) return null;
        return (int)Enum.Parse<LicenceTermOptionSet>(code.ToString());
    }
    private static Addr GetMailingAddress(LicenceApplication app)
    {
        //if residential address is the same as mailing address, fe will send an empty mailing address
        if (app.IsMailingTheSameAsResidential == null || !(bool)app.IsMailingTheSameAsResidential)
            return app.MailingAddressData;
        if ((bool)app.IsMailingTheSameAsResidential) return app.ResidentialAddressData;
        return app.MailingAddressData;
    }
}

