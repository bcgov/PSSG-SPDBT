using Microsoft.Dynamics.CRM.Microsoft.Dynamics.CRM;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;
using Spd.Utilities.Dataverse.EarlyBound;
using Spd.Utilities.Hosting;

namespace Spd.Utilities.Dataverse;

public class Configurer : IConfigureComponents
{
    public void Configure(ConfigurationContext configurationServices)
    {
        var configuration = configurationServices.Configuration;
        var services = configurationServices.Services;

        var dynamicsSection = configuration.GetSection("Dynamics");
        var dynamicsSettings = dynamicsSection.Get<DynamicsSettings>()
            ?? throw new InvalidOperationException("Dynamics configuration is required.");
        services.Configure<DynamicsSettings>(opts => dynamicsSection.Bind(opts));
        services.AddHttpClient("oauth").SetHandlerLifetime(TimeSpan.FromMinutes(50));
        switch (dynamicsSettings.AuthenticationType)
        {
            case DynamicsAuthenticationType.OnPremise:
                services.AddSingleton<ISecurityTokenProvider, AdfsSecurityTokenProvider>();
                break;
            case DynamicsAuthenticationType.Cloud:
                services.AddSingleton<ISecurityTokenProvider, EntraIdSecurityTokenProvider>();
                break;
            default:
                throw new InvalidOperationException($"Unsupported Dynamics authentication type: {dynamicsSettings.AuthenticationType}");
        }
        services.Configure<DataverseOptions>(opts =>
        {
            dynamicsSection.Bind(opts);
            opts.DynamicsApiEndpoint = dynamicsSettings.EndpointUrl;
            opts.DynamicsApiBaseUri = dynamicsSettings.EntityBaseUri;
        });

        // Register the Dataverse options validator, which ensures that the configuration for Dataverse is valid
        services.AddSingleton<IValidateOptions<DataverseOptions>, DataverseOptionsValidator>();

        services.AddSingleton<IDataverseClientFactory, DataverseClientFactory>();
        services.AddSingleton<IDataverseContextFactory, DataverseContextFactory>();

        services.AddSingleton<IOrganizationServiceAsync2>(sp => sp.GetRequiredService<IDataverseClientFactory>().CreateClient());
        services.AddSingleton<IOrganizationService>(sp => sp.GetRequiredService<IOrganizationServiceAsync2>());
        services.AddScoped<DataverseContext>(sp => sp.GetRequiredService<IDataverseContextFactory>().Create());

        // Register a hosted service to initialize the Dataverse connection on application startup
        services.AddHostedService<DataverseConnectionWarmup>();
    }
}
