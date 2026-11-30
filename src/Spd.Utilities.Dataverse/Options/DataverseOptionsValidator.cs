using Microsoft.Extensions.Options;

namespace Spd.Utilities.Dataverse;

public class DataverseOptionsValidator : IValidateOptions<DataverseOptions>
{
    public ValidateOptionsResult Validate(string? name, DataverseOptions options)
    {
        var errors = new List<string>();
        if (options.DynamicsApiEndpoint is null)
        {   
            
            errors.Add($"{nameof(options.DynamicsApiEndpoint)} is required");
        }

        if (options.DynamicsApiBaseUri is null)
        {
            errors.Add($"{nameof(options.DynamicsApiBaseUri)} is required");
        }

        if (options.AuthenticationType == DynamicsAuthenticationType.Cloud &&
            string.IsNullOrWhiteSpace(options.EntraId.TenantId))
        {
            errors.Add($"{nameof(options.EntraId.TenantId)} is required for Cloud authentication");
        }

        if (options.AuthenticationType == DynamicsAuthenticationType.Cloud &&
            string.IsNullOrWhiteSpace(options.EntraId.ClientId))
        {
            errors.Add($"{nameof(options.EntraId.ClientId)} is required for Cloud authentication");
        }

        if (options.AuthenticationType == DynamicsAuthenticationType.Cloud &&
            string.IsNullOrWhiteSpace(options.EntraId.ClientSecret))
        {
            errors.Add($"{nameof(options.EntraId.ClientSecret)} is required for Cloud authentication");
        }

        if (options.AuthenticationType == DynamicsAuthenticationType.OnPremise)
        {
            if (options.AuthenticationSettings.OAuth2TokenEndpointUrl is null)
                errors.Add($"{nameof(options.AuthenticationSettings.OAuth2TokenEndpointUrl)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ClientId))
                errors.Add($"{nameof(options.AuthenticationSettings.ClientId)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ClientSecret))
                errors.Add($"{nameof(options.AuthenticationSettings.ClientSecret)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ServiceAccountDomain))
                errors.Add($"{nameof(options.AuthenticationSettings.ServiceAccountDomain)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ServiceAccountName))
                errors.Add($"{nameof(options.AuthenticationSettings.ServiceAccountName)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ServiceAccountPassword))
                errors.Add($"{nameof(options.AuthenticationSettings.ServiceAccountPassword)} is required for OnPremise authentication");
            if (string.IsNullOrWhiteSpace(options.AuthenticationSettings.ResourceName))
                errors.Add($"{nameof(options.AuthenticationSettings.ResourceName)} is required for OnPremise authentication");
        }

        if (options.CircuitBreakerNumberOfErrors < 2)
        {
            errors.Add($"{nameof(options.CircuitBreakerNumberOfErrors)} must be at least 2");
        }

        if (options.CircuitBreakerResetInSeconds <= 0)
        {
            errors.Add($"{nameof(options.CircuitBreakerResetInSeconds)} must be greater than 0");
        }

        return errors.Count > 0 ? ValidateOptionsResult.Fail(errors) : ValidateOptionsResult.Success;
    }
}
