using AutoMapper;
using Spd.Manager.Licence;
using Spd.Resource.Repository;
using Spd.Resource.Repository.Contact;
using Spd.Utilities.Dataverse.EarlyBound;
using ContactEntity = Spd.Utilities.Dataverse.EarlyBound.Contact;

namespace Spd.Manager.Licence.UnitTest;

public class ApplicantGenderMappingTests
{
    [Theory]
    [InlineData(Spd_Sex.Male, GenderEnum.M, "M")]
    [InlineData(Spd_Sex.Female, GenderEnum.F, "F")]
    [InlineData(Spd_Sex.Unspecified, GenderEnum.U, "U")]
    public void DataverseContactMapsGenderCode(Spd_Sex sex, GenderEnum expectedGender, string expectedCode)
    {
        var repositoryMapper = new MapperConfiguration(cfg =>
            cfg.AddMaps(typeof(IContactRepository).Assembly)).CreateMapper();
        var contact = new ContactEntity
        {
            Spd_Sex = sex,
            Spd_PeaceOfficerStatus = Spd_PoliceBackgroundRole.AuxiliaryOrReserveConstable
        };

        var response = repositoryMapper.Map<ContactResp>(contact);

        Assert.Equal(expectedGender, response.Gender);
        Assert.Equal(PoliceOfficerRoleEnum.AuxiliaryorReserveConstable, response.PoliceOfficerRoleCode);

        var managerMapper = new MapperConfiguration(cfg =>
            cfg.AddMaps(typeof(IApplicantProfileManager).Assembly)).CreateMapper();
        var profile = managerMapper.Map<ApplicantProfileResponse>(response);

        Assert.Equal(expectedCode, profile.GenderCode);
    }
}
