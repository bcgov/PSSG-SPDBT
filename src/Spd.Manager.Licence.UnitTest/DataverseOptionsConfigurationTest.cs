using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Hosting;

namespace Spd.Manager.Licence.UnitTest;

public class DataverseOptionsConfigurationTest
{
    [Fact]
    public void Configure_BindsDataverseOptionsFromDynamicsSettings()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Dynamics:EndpointUrl"] = "https://org.example.com/",
                ["Dynamics:EntityBaseUri"] = "https://org.example.com/api/data/v9.2/",
                ["Dynamics:AuthenticationType"] = "Cloud",
                ["Dynamics:EntraId:TenantId"] = "tenant-id",
                ["Dynamics:EntraId:ClientId"] = "client-id",
                ["Dynamics:EntraId:ClientSecret"] = "client-secret"
            })
            .Build();
        var services = new ServiceCollection();
        var context = new ConfigurationContext(
            services,
            configuration,
            new Mock<IWebHostEnvironment>().Object,
            Mock.Of<ILogger>());

        new Spd.Utilities.Dataverse.Configurer().Configure(context);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<DataverseOptions>>().Value;

        Assert.Equal(new Uri("https://org.example.com/"), options.DynamicsApiEndpoint);
        Assert.Equal(new Uri("https://org.example.com/api/data/v9.2/"), options.DynamicsApiBaseUri);
        Assert.Equal("tenant-id", options.EntraId.TenantId);
        Assert.Equal("client-id", options.EntraId.ClientId);
        Assert.Equal("client-secret", options.EntraId.ClientSecret);
    }

    [Fact]
    public void Configure_BindsOnPremiseAuthenticationSettings()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Dynamics:EndpointUrl"] = "https://org.example.com/",
                ["Dynamics:EntityBaseUri"] = "https://org.example.com/api/data/v9.2/",
                ["Dynamics:AuthenticationType"] = "OnPremise",
                ["Dynamics:AuthenticationSettings:OAuth2TokenEndpointUrl"] = "https://adfs.example.com/adfs/oauth2/token",
                ["Dynamics:AuthenticationSettings:ClientId"] = "adfs-client-id",
                ["Dynamics:AuthenticationSettings:ClientSecret"] = "adfs-client-secret",
                ["Dynamics:AuthenticationSettings:ServiceAccountDomain"] = "domain",
                ["Dynamics:AuthenticationSettings:ServiceAccountName"] = "service-account",
                ["Dynamics:AuthenticationSettings:ServiceAccountPassword"] = "password",
                ["Dynamics:AuthenticationSettings:ResourceName"] = "https://org.example.com/"
            })
            .Build();
        var services = new ServiceCollection();
        var context = new ConfigurationContext(
            services,
            configuration,
            new Mock<IWebHostEnvironment>().Object,
            Mock.Of<ILogger>());

        new Spd.Utilities.Dataverse.Configurer().Configure(context);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<DataverseOptions>>().Value;

        Assert.Equal(DynamicsAuthenticationType.OnPremise, options.AuthenticationType);
        Assert.Equal("adfs-client-id", options.AuthenticationSettings.ClientId);
        Assert.Equal("https://adfs.example.com/adfs/oauth2/token", options.AuthenticationSettings.OAuth2TokenEndpointUrl.AbsoluteUri);
    }
}
