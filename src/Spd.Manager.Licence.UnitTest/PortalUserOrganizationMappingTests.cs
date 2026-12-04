using AutoMapper;
using Microsoft.Xrm.Sdk;
using Spd.Resource.Repository.PortalUser;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Manager.Licence.UnitTest;

public class PortalUserOrganizationMappingTests
{
    [Fact]
    public void PortalUserMappingIncludesOrganizationId()
    {
        var mapper = new MapperConfiguration(cfg =>
            cfg.AddMaps(typeof(IPortalUserRepository).Assembly)).CreateMapper();
        var organizationId = Guid.NewGuid();
        var portalUser = new Spd_PortalUser
        {
            Spd_OrganizationId = new EntityReference(Account.EntityLogicalName, organizationId)
        };

        var result = mapper.Map<PortalUserResp>(portalUser);

        Assert.Equal(organizationId, result.OrganizationId);
    }
}
