using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Dataverse.EarlyBound;
using Spd.Utilities.Dynamics;
using DataverseContext = Spd.Utilities.Dataverse.EarlyBound.DataverseContext;

namespace Spd.Resource.Repository.ServiceTypes;

internal class ServiceTypeRepository(DataverseContext ctx, IMapper mapper, IDistributedCache cache) : IServiceTypeRepository
{
    private readonly DataverseContext _context = ctx;

    public async Task<ServiceTypeListResp> QueryAsync(ServiceTypeQry qry, CancellationToken cancellationToken)
    {
        if (qry.ServiceTypeCode == null && qry.ServiceTypeId == null)
        {
            throw new ArgumentException("must be at leaset one qry parameter.");
        }

        List<ServiceTypeResp> servicetypes = await cache.GetAsync(
            "spd_servicetypes_v2",
            ct => ValueTask.FromResult(mapper.Map<IEnumerable<ServiceTypeResp>>(_context.Spd_ServiceTypeSet.ToList()).ToList()),
            TimeSpan.FromMinutes(60),
            cancellationToken) ?? [];

        if (qry.ServiceTypeId != null)
        {
            servicetypes = servicetypes.Where(s => s.Id == qry.ServiceTypeId).ToList();
        }
        if (qry.ServiceTypeCode != null && DataverseContextLookupHelpers.ServiceTypeGuidDictionary.TryGetValue(qry.ServiceTypeCode.ToString()!, out Guid guid))
        {
            servicetypes = servicetypes.Where(s => s.Id == guid).ToList();
        }
        return new ServiceTypeListResp
        {
            Items = servicetypes
        };
    }
}
