using AutoMapper;
using Spd.Utilities.Dataverse.EarlyBound;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Shared.Tools;
using CrmContact = Spd.Utilities.Dataverse.EarlyBound.Contact;
namespace Spd.Resource.Repository.GDSDApp;
internal class Mappings : Profile
{
    public Mappings()
    {
        _ = CreateMap<GDSDApp, Spd_Application>()
            .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.Spd_LicenceApplicationType, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<ApplicationTypeEnum, Spd_LicenceApplicationType>(s.ApplicationTypeCode)))
            .ForMember(d => d.Spd_FirstName, opt => opt.MapFrom(s => s.GivenName))
            .ForMember(d => d.Spd_LastName, opt => opt.MapFrom(s => s.Surname))
            .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => s.MiddleName))
            .ForMember(d => d.Spd_DateOfBirth, opt => opt.MapFrom(s => GetDataverseDate(s.DateOfBirth)))
            .ForMember(d => d.Spd_EmailAddress1, opt => opt.MapFrom(s => s.EmailAddress))
            .ForMember(d => d.Spd_PhoneNumber, opt => opt.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Spd_Origin, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<ApplicationOriginTypeEnum, Incident_CaseOriginCode>(s.ApplicationOriginTypeCode)))
            .ForMember(d => d.StateCode, opt => opt.MapFrom(_ => Spd_Application_StateCode.Active))
            .ForMember(d => d.Spd_NameOfApplicantOrLegalGuardian, opt => opt.MapFrom(s => s.ApplicantOrLegalGuardianName))
            .ForMember(d => d.Spd_DogStrainingAccredited, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.IsDogTrainedByAccreditedSchool)))
            .ForMember(d => d.Spd_AddressLine1, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.AddressLine1)))
            .ForMember(d => d.Spd_AddressLine2, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.AddressLine2)))
            .ForMember(d => d.Spd_City, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.City)))
            .ForMember(d => d.Spd_PostalCode, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.PostalCode)))
            .ForMember(d => d.Spd_Province, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.Province)))
            .ForMember(d => d.Spd_Country, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.Country)))
            .ForMember(d => d.Spd_SubmittedOn, opt => opt.Ignore())
            .ForMember(d => d.Spd_PortalModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Spd_LicenceTerm, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<LicenceTermEnum, Spd_LicenceTerm>(s.LicenceTermCode)))
            .ForMember(d => d.Spd_Declaration, opt => opt.MapFrom(s => s.AgreeToCompleteAndAccurate))
            .ForMember(d => d.Spd_Consent, opt => opt.MapFrom(s => s.AgreeToCompleteAndAccurate))
            .ForMember(d => d.Spd_DeclarationDate, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetDeclarationDate(s.AgreeToCompleteAndAccurate).HasValue
                    ? SharedMappingFuncs.GetDeclarationDate(s.AgreeToCompleteAndAccurate)!.Value.UtcDateTime
                    : (DateTime?)null))
            .ForMember(d => d.Spd_IdentityConfirmed, opt => opt.MapFrom(s =>
                s.ApplicationTypeCode.HasValue && SharedMappingFuncs.GetIdentityConfirmed(s.ApplicationOriginTypeCode, s.ApplicationTypeCode.Value)))
            .AfterMap((s, d, context) =>
            {
                if (s.DogInfo != null)
                    context.Mapper.Map(s.DogInfo, d);
            }).ReverseMap()
            .ForMember(d => d.ServiceTypeCode, opt => opt.MapFrom(s => s.Spd_ServiceTypeId))
            .ForMember(d => d.ApplicationOriginTypeCode, opt => opt.MapFrom(s => s.Spd_Origin))
            .ForMember(d => d.ApplicationTypeCode, opt => opt.MapFrom(s => s.Spd_LicenceApplicationType))
            .ForMember(d => d.LicenceTermCode, opt => opt.MapFrom(s => s.Spd_LicenceTerm))
            .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.Spd_DateOfBirth))
            .ForMember(d => d.MailingAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)))
            .ForMember(d => d.DogInfo, opt => opt.MapFrom((src, dest, destMember, context) => GetDogInfo(src, context)))
            .ForMember(d => d.IsDogTrainedByAccreditedSchool, opt => opt.MapFrom(s => s.Spd_IsDogTrainedByAccreditedSchool)); ;

        _ = CreateMap<CreateGDSDAppCmd, Spd_Application>()
            .IncludeBase<GDSDApp, Spd_Application>()
            .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.Spd_SubmittedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Spd_DogsRequiredForDisabilityOrImpairment, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.IsAssistanceStillRequired)));

        _ = CreateMap<SaveGDSDAppCmd, Spd_Application>()
            .IncludeBase<GDSDApp, Spd_Application>()
            .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(s => s.LicenceAppId ?? Guid.NewGuid()))
            .ForMember(d => d.StatusCode, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetOptionset<ApplicationStatusEnum, Spd_Application_StatusCode>(s.ApplicationStatusEnum)));

        _ = CreateMap<GDSDApp, CrmContact>()
            .ForMember(d => d.ContactId, opt => opt.Condition((_, dest, _) => dest.ContactId == null))
            .ForMember(d => d.ContactId, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.GivenName)))
            .ForMember(d => d.Spd_MiddleName1, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.MiddleName)))
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => StringHelper.ToTitleCase(s.Surname)))
            .ForMember(d => d.EmailAddress1, opt => opt.MapFrom(s => s.EmailAddress))
            .ForMember(d => d.Birthdate, opt => opt.MapFrom(s => GetDataverseDate(s.DateOfBirth)))
            .ForMember(d => d.Telephone1, opt => opt.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Address1_Line1, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.AddressLine1)))
            .ForMember(d => d.Address1_Line2, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.AddressLine2)))
            .ForMember(d => d.Address1_City, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.City)))
            .ForMember(d => d.Address1_PostalCode, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.PostalCode)))
            .ForMember(d => d.Address1_StateOrProvince, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.Province)))
            .ForMember(d => d.Address1_Country, opt => opt.MapFrom(s => GetAddressPart(s.MailingAddress == null ? null : s.MailingAddress.Country)))
            .ReverseMap()
            .ForMember(d => d.MailingAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s))); ;

        _ = CreateMap<CreateGDSDAppCmd, CrmContact>()
            .IncludeBase<GDSDApp, CrmContact>();

        _ = CreateMap<SaveGDSDAppCmd, CrmContact>()
            .IncludeBase<GDSDApp, CrmContact>();

        _ = CreateMap<AccreditedSchoolQuestions, Spd_Application>()
            .ForMember(d => d.Spd_DogType, opt => opt.MapFrom(s => (Spd_DogType?)GetDogTypeOptionSet(s.IsGuideDog)))
            .ForMember(d => d.Spd_DogsAssistanceInDailyLiving, opt => opt.MapFrom(s =>
                s.IsGuideDog == true ? null : s.ServiceDogTasks))
            .ForMember(d => d.Spd_DogSpayedOrNeutered, opt => opt.MapFrom(_ => Spd_YesNo.Yes));

        _ = CreateMap<NonAccreditedSchoolQuestions, Spd_Application>()
            .ForMember(d => d.Spd_DogType, opt => opt.MapFrom(_ => Spd_DogType.ServiceDog))
            .ForMember(d => d.Spd_DogsInoculationsUpToDate, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.AreInoculationsUpToDate)))
            .ForMember(d => d.Spd_DogSpayedOrNeutered, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.IsDogSterilized)))
            .ForMember(d => d.Spd_DoctorIsProvidingGDSDMedicalForm, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.DoctorIsProvidingNeedDogMedicalForm)));

        _ = CreateMap<DogInfo, Spd_Application>()
            .ForMember(d => d.Spd_DogName, opt => opt.MapFrom(s => s.DogName))
            .ForMember(d => d.Spd_DogsDateOfBirth, opt => opt.MapFrom(s => GetDataverseDate(s.DogDateOfBirth)))
            .ForMember(d => d.Spd_DogBreed, opt => opt.MapFrom(s => s.DogBreed))
            .ForMember(d => d.Spd_DogColourAndMarkings, opt => opt.MapFrom(s => s.DogColorAndMarkings))
            .ForMember(d => d.Spd_DogsGender, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<GenderEnum, Spd_Sex>((int?)s.DogGender)))
            .ForMember(d => d.Spd_MicrochipNumber, opt => opt.MapFrom(s => s.MicrochipNumber))
            .ReverseMap();

        _ = CreateMap<GraduationInfo, Spd_DogTrainingSchool>()
            .ForMember(d => d.Spd_TrainingSchoolName, opt => opt.MapFrom(s => s.AccreditedSchoolName))
            .ForMember(d => d.Spd_ContactSurname, opt => opt.MapFrom(s => s.SchoolContactSurname))
            .ForMember(d => d.Spd_ContactFirstName, opt => opt.MapFrom(s => s.SchoolContactGivenName))
            .ForMember(d => d.Spd_ContactPhone, opt => opt.MapFrom(s => s.SchoolContactPhoneNumber))
            .ForMember(d => d.Spd_ContactEmail, opt => opt.MapFrom(s => s.SchoolContactEmailAddress))
            .ReverseMap()
            .ForMember(d => d.AccreditedSchoolId, opt => opt.MapFrom(s => s.Spd_OrganizationId)); ;

        _ = CreateMap<TrainingSchoolInfo, Spd_DogTrainingSchool>()
            .ForMember(d => d.Spd_TrainingSchoolName, opt => opt.MapFrom(s => s.TrainingBizName))
            .ForMember(d => d.Spd_ContactFirstName, opt => opt.MapFrom(s => s.ContactGivenName))
            .ForMember(d => d.Spd_ContactSurname, opt => opt.MapFrom(s => s.ContactSurname))
            .ForMember(d => d.Spd_ContactEmail, opt => opt.MapFrom(s => s.ContactEmailAddress))
            .ForMember(d => d.Spd_ContactPhone, opt => opt.MapFrom(s => s.ContactPhoneNumber))
            .ForMember(d => d.Spd_TrainingHours, opt => opt.MapFrom(s => s.TotalTrainingHours))
            .ForMember(d => d.Spd_StartDate, opt => opt.MapFrom(s => GetDataverseDate(s.TrainingStartDate)))
            .ForMember(d => d.Spd_EndDate, opt => opt.MapFrom(s => GetDataverseDate(s.TrainingEndDate)))
            .ForMember(d => d.Spd_NameAndOrTypeOfTrainingProgram, opt => opt.MapFrom(s => s.TrainingName))
            .ForMember(d => d.Spd_TrainingDetails, opt => opt.MapFrom(s => s.WhatLearned))
            .ForMember(d => d.Spd_TrainingSchoolType, opt => opt.MapFrom(_ => Spd_DogTrainingSchoolType.UnaccreditedSchool))
            .ForMember(d => d.Spd_Street1, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.AddressLine1)))
            .ForMember(d => d.Spd_Street2, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.AddressLine2)))
            .ForMember(d => d.Spd_City, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.City)))
            .ForMember(d => d.Spd_PostalZipCode, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.PostalCode)))
            .ForMember(d => d.Spd_ProvinceState, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.Province)))
            .ForMember(d => d.Spd_Country, opt => opt.MapFrom(s => GetAddressPart(s.TrainingBizMailingAddress == null ? null : s.TrainingBizMailingAddress.Country)));

        _ = CreateMap<OtherTraining, Spd_DogTrainingSchool>()
            .ForMember(d => d.Spd_TrainingDetails, opt => opt.MapFrom(s => s.TrainingDetail))
            .ForMember(d => d.Spd_TrainingSchoolType, opt => opt.MapFrom(_ => Spd_DogTrainingSchoolType.Other))
            .ForMember(d => d.Spd_USeaPersonalDogTrainer, opt => opt.MapFrom(s =>
                (Spd_YesNo?)SharedMappingFuncs.GetYesNo(s.UsePersonalDogTrainer)))
            .ForMember(d => d.Spd_PersonalDogTrainerCredentials, opt => opt.MapFrom(s => s.DogTrainerCredential))
            .ForMember(d => d.Spd_HowMuchTimeWasSpentTraining, opt => opt.MapFrom(s => s.TrainingTime))
            .ForMember(d => d.Spd_ContactSurname, opt => opt.MapFrom(s => s.TrainerSurname))
            .ForMember(d => d.Spd_ContactFirstName, opt => opt.MapFrom(s => s.TrainerGivenName))
            .ForMember(d => d.Spd_ContactEmail, opt => opt.MapFrom(s => s.TrainerEmailAddress))
            .ForMember(d => d.Spd_ContactPhone, opt => opt.MapFrom(s => s.TrainerPhoneNumber))
            .ForMember(d => d.Spd_HoursSpentPracticingSkills, opt => opt.MapFrom(s => s.HoursPracticingSkill));

        _ = CreateMap<Spd_Application, GDSDApp>()
            .ForMember(d => d.ServiceTypeCode, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetServiceType(s.Spd_ServiceTypeId == null ? null : s.Spd_ServiceTypeId.Id)))
            .ForMember(d => d.ApplicationTypeCode, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetLicenceApplicationTypeEnum((int?)s.Spd_LicenceApplicationType)))
            .ForMember(d => d.LicenceTermCode, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetLicenceTermEnum((int?)s.Spd_LicenceTerm)))
            .ForMember(d => d.ApplicationOriginTypeCode, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<ApplicationOriginOptionSet, ApplicationOriginTypeEnum>((int?)s.Spd_Origin)))
            .ForMember(d => d.AgreeToCompleteAndAccurate, opt => opt.MapFrom(s => s.Spd_Declaration))
            .ForMember(d => d.Surname, opt => opt.MapFrom(s => s.Spd_LastName))
            .ForMember(d => d.GivenName, opt => opt.MapFrom(s => s.Spd_FirstName))
            .ForMember(d => d.MiddleName, opt => opt.MapFrom(s => s.Spd_MiddleName1))
            .ForMember(d => d.MailingAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)))
            .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => GetDateOnly(s.Spd_DateOfBirth)))
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.Spd_PhoneNumber))
            .ForMember(d => d.EmailAddress, opt => opt.MapFrom(s => s.Spd_EmailAddress1))
            .ForMember(d => d.ApplicantOrLegalGuardianName, opt => opt.MapFrom(s => s.Spd_NameOfApplicantOrLegalGuardian))
            .ForMember(d => d.DogInfo, opt => opt.MapFrom(s => s))
            .ForMember(d => d.IsDogTrainedByAccreditedSchool, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetBool((int?)s.Spd_DogStrainingAccredited)));

        _ = CreateMap<Spd_Application, GDSDAppResp>()
            .IncludeBase<Spd_Application, GDSDApp>()
            .ForMember(d => d.ApplicationPortalStatus, opt => opt.MapFrom(s => GetPortalStatus(s.Spd_PortalStatus)))
            .ForMember(d => d.CaseNumber, opt => opt.MapFrom(s => s.Spd_Name))
            .ForMember(d => d.LicenceAppId, opt => opt.MapFrom(s => s.Spd_ApplicationId))
            .ForMember(d => d.AccreditedSchoolQuestions, opt => opt.MapFrom((s, _, _, context) => GetAccreditedSchoolQuestions(s, context)))
            .ForMember(d => d.NonAccreditedSchoolQuestions, opt => opt.MapFrom((s, _, _, context) => GetNonAccreditedSchoolQuestions(s, context)));

        _ = CreateMap<Spd_Application, DogInfo>()
            .ForMember(d => d.DogName, opt => opt.MapFrom(s => s.Spd_DogName))
            .ForMember(d => d.DogDateOfBirth, opt => opt.MapFrom(s => GetDateOnly(s.Spd_DogsDateOfBirth)))
            .ForMember(d => d.DogBreed, opt => opt.MapFrom(s => s.Spd_DogBreed))
            .ForMember(d => d.DogColorAndMarkings, opt => opt.MapFrom(s => s.Spd_DogColourAndMarkings))
            .ForMember(d => d.DogGender, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetEnum<GenderOptionSet, GenderEnum>((int?)s.Spd_DogsGender)))
            .ForMember(d => d.MicrochipNumber, opt => opt.MapFrom(s => s.Spd_MicrochipNumber));

        _ = CreateMap<Spd_Application, AccreditedSchoolQuestions>()
            .ForMember(d => d.IsGuideDog, opt => opt.MapFrom(s =>
                s.Spd_DogType == Spd_DogType.GuideDog ? true
                : s.Spd_DogType == Spd_DogType.ServiceDog ? false
                : (bool?)null))
            .ForMember(d => d.ServiceDogTasks, opt => opt.MapFrom(s =>
                s.Spd_DogType == Spd_DogType.GuideDog ? null : s.Spd_DogsAssistanceInDailyLiving))
            .ForMember(d => d.GraduationInfo, opt => opt.MapFrom((s, _, _, context) => GetGraduationInfo(s, context)));

        _ = CreateMap<Spd_Application, NonAccreditedSchoolQuestions>()
            .ForMember(d => d.AreInoculationsUpToDate, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetBool((int?)s.Spd_DogsInoculationsUpToDate)))
            .ForMember(d => d.DoctorIsProvidingNeedDogMedicalForm, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetBool((int?)s.Spd_DoctorIsProvidingGDSDMedicalForm)))
            .ForMember(d => d.TrainingInfo, opt => opt.MapFrom((s, _, _, context) => GetTrainingInfo(s, context)));

        _ = CreateMap<Spd_DogTrainingSchool, GraduationInfo>()
            .ForMember(d => d.AccreditedSchoolId, opt => opt.MapFrom(s => s.Spd_OrganizationId == null ? (Guid?)null : s.Spd_OrganizationId.Id))
            .ForMember(d => d.AccreditedSchoolName, opt => opt.MapFrom(s => s.Spd_TrainingSchoolName))
            .ForMember(d => d.SchoolContactSurname, opt => opt.MapFrom(s => s.Spd_ContactSurname))
            .ForMember(d => d.SchoolContactGivenName, opt => opt.MapFrom(s => s.Spd_ContactFirstName))
            .ForMember(d => d.SchoolContactEmailAddress, opt => opt.MapFrom(s => s.Spd_ContactEmail))
            .ForMember(d => d.SchoolContactPhoneNumber, opt => opt.MapFrom(s => s.Spd_ContactPhone));

        _ = CreateMap<Spd_DogTrainingSchool, TrainingSchoolInfo>()
            .ForMember(d => d.TrainingId, opt => opt.MapFrom(s => s.Spd_DogTrainingSchoolId))
            .ForMember(d => d.TrainingBizName, opt => opt.MapFrom(s => s.Spd_TrainingSchoolName))
            .ForMember(d => d.TrainingBizMailingAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)))
            .ForMember(d => d.ContactSurname, opt => opt.MapFrom(s => s.Spd_ContactSurname))
            .ForMember(d => d.ContactGivenName, opt => opt.MapFrom(s => s.Spd_ContactFirstName))
            .ForMember(d => d.ContactEmailAddress, opt => opt.MapFrom(s => s.Spd_ContactEmail))
            .ForMember(d => d.ContactPhoneNumber, opt => opt.MapFrom(s => s.Spd_ContactPhone))
            .ForMember(d => d.TotalTrainingHours, opt => opt.MapFrom(s => s.Spd_TrainingHours))
            .ForMember(d => d.TrainingStartDate, opt => opt.MapFrom(s => GetDateOnly(s.Spd_StartDate)))
            .ForMember(d => d.TrainingEndDate, opt => opt.MapFrom(s => GetDateOnly(s.Spd_EndDate)))
            .ForMember(d => d.TrainingName, opt => opt.MapFrom(s => s.Spd_NameAndOrTypeOfTrainingProgram))
            .ForMember(d => d.WhatLearned, opt => opt.MapFrom(s => s.Spd_TrainingDetails));

        _ = CreateMap<Spd_DogTrainingSchool, OtherTraining>()
            .ForMember(d => d.TrainingId, opt => opt.MapFrom(s => s.Spd_DogTrainingSchoolId))
            .ForMember(d => d.TrainingDetail, opt => opt.MapFrom(s => s.Spd_TrainingDetails))
            .ForMember(d => d.UsePersonalDogTrainer, opt => opt.MapFrom(s =>
                SharedMappingFuncs.GetBool((int?)s.Spd_USeaPersonalDogTrainer)))
            .ForMember(d => d.DogTrainerCredential, opt => opt.MapFrom(s => s.Spd_PersonalDogTrainerCredentials))
            .ForMember(d => d.TrainingTime, opt => opt.MapFrom(s => s.Spd_HowMuchTimeWasSpentTraining))
            .ForMember(d => d.TrainerSurname, opt => opt.MapFrom(s => s.Spd_ContactSurname))
            .ForMember(d => d.TrainerGivenName, opt => opt.MapFrom(s => s.Spd_ContactFirstName))
            .ForMember(d => d.TrainerEmailAddress, opt => opt.MapFrom(s => s.Spd_ContactEmail))
            .ForMember(d => d.TrainerPhoneNumber, opt => opt.MapFrom(s => s.Spd_ContactPhone))
            .ForMember(d => d.HoursPracticingSkill, opt => opt.MapFrom(s => s.Spd_HoursSpentPracticingSkills));

        _ = CreateMap<CrmContact, GDSDApp>()
            .ForMember(d => d.GivenName, opt => opt.MapFrom(s => s.FirstName))
            .ForMember(d => d.MiddleName, opt => opt.MapFrom(s => s.Spd_MiddleName1))
            .ForMember(d => d.Surname, opt => opt.MapFrom(s => s.LastName))
            .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => GetDateOnly(s.Birthdate)))
            .ForMember(d => d.EmailAddress, opt => opt.MapFrom(s => s.EmailAddress1))
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.Telephone1))
            .ForMember(d => d.MailingAddress, opt => opt.MapFrom(s => SharedMappingFuncs.GetMailingAddressData(s)));

        _ = CreateMap<AccreditedSchoolQuestions, Spd_Application>()
        .ForMember(d => d.Spd_DogType, opt => opt.MapFrom(s => GetDogTypeOptionSet(s.IsGuideDog)))
        .ForMember(d => d.Spd_DogsAssistanceInDailyLiving, opt => opt.MapFrom(s => (s.IsGuideDog != null && s.IsGuideDog.Value) ? null : s.ServiceDogTasks))
        .ForMember(d => d.Spd_DogSpayedOrNeutered, opt => opt.MapFrom(s => (int)YesNoOptionSet.Yes))
        .ReverseMap()
        .ForMember(d => d.IsGuideDog, opt => opt.MapFrom(s => GetBoolFromDogType(s.Spd_DogType)))
        .ForMember(d => d.ServiceDogTasks, opt => opt.MapFrom(s => GetBoolFromDogType(s.Spd_DogType) == true ? null : s.Spd_DogsAssistanceInDailyLiving))
        .ForMember(d => d.GraduationInfo, opt => opt.MapFrom((src, dest, destMember, context) => GetGraduationInfo(src, context)));

        _ = CreateMap<NonAccreditedSchoolQuestions, Spd_Application>()
        .ForMember(d => d.Spd_DogType, opt => opt.MapFrom(s => (int)DogTypeOptionSet.ServiceDog))
        .ForMember(d => d.Spd_DogsInoculationsUpToDate, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.AreInoculationsUpToDate))) //refine
        .ForMember(d => d.Spd_DogSpayedOrNeutered, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsDogSterilized)))
        .ForMember(d => d.Spd_DoctorIsProvidingGDSDMedicalForm, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.DoctorIsProvidingNeedDogMedicalForm)))
        .ReverseMap()
        .ForMember(d => d.AreInoculationsUpToDate, opt => opt.MapFrom(s => s.Spd_DogsInoculationsUpToDate == null? (bool?)null : s.Spd_DogsInoculationsUpToDate == Spd_YesNo.Yes))
        .ForMember(d => d.TrainingInfo, opt => opt.MapFrom((src, dest, destMember, context) => GetTrainingInfo(src, context)))
        .ForMember(d => d.DoctorIsProvidingNeedDogMedicalForm, opt => opt.MapFrom(s => s.Spd_DoctorIsProvidingGDSDMedicalForm == null ? (bool?)null : s.Spd_DoctorIsProvidingGDSDMedicalForm == Spd_YesNo.Yes))
        ;

        _ = CreateMap<OtherTraining, Spd_DogTrainingSchool>()
           .ForMember(d => d.Spd_TrainingDetails, opt => opt.MapFrom(s => s.TrainingDetail))
           .ForMember(d => d.Spd_TrainingSchoolType, opt => opt.MapFrom(s => (int)DogTrainingSchoolTypeOptionSet.Other))
            .ForMember(d => d.Spd_USeaPersonalDogTrainer, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.UsePersonalDogTrainer)))
            .ForMember(d => d.Spd_PersonalDogTrainerCredentials, opt => opt.MapFrom(s => s.DogTrainerCredential))
            .ForMember(d => d.Spd_HowMuchTimeWasSpentTraining, opt => opt.MapFrom(s => s.TrainingTime))
            .ForMember(d => d.Spd_ContactSurname, opt => opt.MapFrom(s => s.TrainerSurname))
            .ForMember(d => d.Spd_ContactFirstName, opt => opt.MapFrom(s => s.TrainerGivenName))
            .ForMember(d => d.Spd_ContactEmail, opt => opt.MapFrom(s => s.TrainerEmailAddress))
            .ForMember(d => d.Spd_ContactPhone, opt => opt.MapFrom(s => s.TrainerPhoneNumber))
            .ForMember(d => d.Spd_HoursSpentPracticingSkills, opt => opt.MapFrom(s => s.HoursPracticingSkill))
            .ReverseMap()
            .ForMember(d => d.TrainingId, opt => opt.MapFrom(s => s.Spd_DogTrainingSchoolId))
            .ForMember(d => d.UsePersonalDogTrainer, opt => opt.MapFrom(s =>
                s.Spd_USeaPersonalDogTrainer == null
                    ? (bool?)null
                    : s.Spd_USeaPersonalDogTrainer == Spd_YesNo.Yes))
            ;

        CreateMap<SaveGDSDAppCmd, Spd_Application>()
         .ForMember(d => d.StatusCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetApplicationStatus(s.ApplicationStatusEnum)))
         .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(s => s.LicenceAppId ?? Guid.NewGuid()))
         .IncludeBase<GDSDApp, Spd_Application>();

        CreateMap<CreateGDSDAppCmd, Spd_Application>()
         .ForMember(d => d.Spd_ApplicationId, opt => opt.MapFrom(s => Guid.NewGuid()))
         .ForMember(d => d.Spd_SubmittedOn, opt => opt.MapFrom(s => DateTimeOffset.UtcNow))
         .ForMember(d => d.Spd_DogsRequiredForDisabilityOrImpairment, opt => opt.MapFrom(s => SharedMappingFuncs.GetYesNo(s.IsAssistanceStillRequired)))
         .IncludeBase<GDSDApp, Spd_Application>();

        _ = CreateMap<Spd_Application, GDSDAppResp>()
         .IncludeBase<Spd_Application, GDSDApp>()
          .ForMember(d => d.ApplicationPortalStatus, opt => opt.MapFrom(s => s.Spd_PortalStatus == null ? null : ((ApplicationPortalStatus)s.Spd_PortalStatus.Value).ToString()))
          .ForMember(d => d.CaseNumber, opt => opt.MapFrom(s => s.Spd_Name))
          .ForMember(d => d.LicenceAppId, opt => opt.MapFrom(s => s.Spd_ApplicationId))
          .ForMember(d => d.AccreditedSchoolQuestions, opt => opt.MapFrom((src, dest, destMember, context) => GetAccreditedSchoolQuestions(src, context)))
          .ForMember(d => d.NonAccreditedSchoolQuestions, opt => opt.MapFrom((src, dest, destMember, context) => GetNonAccreditedSchoolQuestions(src, context)))
          ;
    }



    private static DateOnly? GetDateOnly(DateTime? date)
    {
        return date.HasValue ? DateOnly.FromDateTime(date.Value) : null;
    }

    private static ApplicationPortalStatusEnum? GetPortalStatus(Spd_PortalStatus? portalStatus)
    {
        return portalStatus.HasValue
            ? Enum.Parse<ApplicationPortalStatusEnum>(portalStatus.Value.ToString())
            : null;
    }

    private static GraduationInfo? GetGraduationInfo(Spd_Application app, ResolutionContext context)
    {
        if (app.Spd_DogStrainingAccredited != Spd_YesNo.Yes)
            return null;

        Spd_DogTrainingSchool? graduation = app.Spd_Application_Spd_DogTrainingSchool_ApplicationId
            .FirstOrDefault(s => s.Spd_TrainingSchoolType == Spd_DogTrainingSchoolType.AccreditedSchool);
        return graduation == null ? null : context.Mapper.Map<GraduationInfo>(graduation);
    }

    private static AccreditedSchoolQuestions? GetAccreditedSchoolQuestions(Spd_Application app, ResolutionContext context)
    {
        return app.Spd_DogStrainingAccredited == Spd_YesNo.Yes
            ? context.Mapper.Map<AccreditedSchoolQuestions>(app)
            : null;
    }

    private static NonAccreditedSchoolQuestions? GetNonAccreditedSchoolQuestions(Spd_Application app, ResolutionContext context)
    {
        return app.Spd_DogStrainingAccredited == Spd_YesNo.No
            ? context.Mapper.Map<NonAccreditedSchoolQuestions>(app)
            : null;
    }

    private static TrainingInfo? GetTrainingInfo(Spd_Application app, ResolutionContext context)
    {
        if (app.Spd_DogStrainingAccredited != Spd_YesNo.No)
            return null;

        var trainingInfo = new TrainingInfo
        {
            SpecializedTasksWhenPerformed = app.Spd_DogsAssistanceInDailyLiving
        };
        var trainingSchools = app.Spd_Application_Spd_DogTrainingSchool_ApplicationId;
        if (trainingSchools.Any(s => s.Spd_TrainingSchoolType == Spd_DogTrainingSchoolType.UnaccreditedSchool))
        {
            trainingInfo.HasAttendedTrainingSchool = true;
            trainingInfo.SchoolTrainings = context.Mapper.Map<List<TrainingSchoolInfo>>(trainingSchools
                .Where(s => s.Spd_TrainingSchoolType == Spd_DogTrainingSchoolType.UnaccreditedSchool)
                .ToList());
        }
        else
        {
            trainingInfo.HasAttendedTrainingSchool = false;
            trainingInfo.OtherTrainings = context.Mapper.Map<List<OtherTraining>>(trainingSchools
                .Where(s => s.Spd_TrainingSchoolType == Spd_DogTrainingSchoolType.Other)
                .ToList());
        }

        return trainingInfo;
    }

    private static int? GetDogTypeOptionSet(bool? isGuidDog)
    {
        if (isGuidDog == null) return null;
        else
            return isGuidDog.Value ? (int)DogTypeOptionSet.GuideDog : (int)DogTypeOptionSet.ServiceDog;
    }

    private static DateTime? GetDataverseDate(DateOnly? date)
    {
        return date.HasValue
            ? DateTime.SpecifyKind(date.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc)
            : null;
    }

    private static string? GetAddressPart(string? value)
    {
        return value == null ? null : StringHelper.SanitizeEmpty(value);
    }

    private static bool? GetBoolFromDogType(Spd_DogType? dogType)
    {
        if (dogType == null) return null;
        else
            return dogType == Spd_DogType.GuideDog ? true : false;
    }

    private static DogInfo? GetDogInfo(Spd_Application app, ResolutionContext context)
    {
        return context.Mapper.Map<DogInfo>(app);
    }

}
