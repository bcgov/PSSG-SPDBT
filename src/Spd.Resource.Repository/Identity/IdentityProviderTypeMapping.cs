using Spd.Resource.Repository.Registration;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Resource.Repository.Identity;

internal static class IdentityProviderTypeMapping
{
    public static Spd_IdentityProvider ToDataverse(IdentityProviderTypeEnum identityProviderType) =>
        identityProviderType switch
        {
            IdentityProviderTypeEnum.BusinessBceId => Spd_IdentityProvider.BusinessBceid,
            IdentityProviderTypeEnum.BcServicesCard => Spd_IdentityProvider.BcServicesCard,
            IdentityProviderTypeEnum.Idir => Spd_IdentityProvider.IDIR,
            _ => throw new ArgumentOutOfRangeException(nameof(identityProviderType), identityProviderType, null)
        };
}
