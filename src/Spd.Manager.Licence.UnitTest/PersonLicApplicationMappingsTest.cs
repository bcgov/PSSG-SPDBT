using AutoMapper;
using Spd.Resource.Repository.PersonLicApplication;

namespace Spd.Manager.Licence.UnitTest;

public class PersonLicApplicationMappingsTest
{
    [Fact]
    public void RepositoryMappingsCompile()
    {
        var configuration = new MapperConfiguration(cfg =>
            cfg.AddMaps(typeof(IPersonLicApplicationRepository).Assembly));

        configuration.CompileMappings();
    }
}
