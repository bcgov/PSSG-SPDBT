using AutoMapper;
using Microsoft.Extensions.Caching.Distributed;
using Spd.Utilities.Dataverse.EarlyBound;
using DataverseContext = Spd.Utilities.Dataverse.EarlyBound.DataverseContext;

namespace Spd.Resource.Repository.WorkerLicenceCategory;

internal class WorkerLicenceCategoryRepository(DataverseContext ctx, IMapper mapper, IDistributedCache cache) : IWorkerLicenceCategoryRepository
{
    private readonly DataverseContext _context = ctx;
    private const string WorkerLicenceCategoryCacheKey = "spd_licencecategory_projection_v3";

    public async Task<WorkerLicenceCategoryListResp> QueryAsync(WorkerLicenceCategoryQry qry, CancellationToken cancellationToken)
    {
        if (qry.WorkerCategoryType == null && qry.WorkerCategoryTypeId == null)
        {
            throw new ArgumentException("must have at least one qry parameter.");
        }

        IEnumerable<WorkerLicenceCategoryCacheItem> categories = await cache.GetAsync(
            WorkerLicenceCategoryCacheKey,
            ct => ValueTask.FromResult(_context.Spd_LicenceCategorySet
                .Select(s => new WorkerLicenceCategoryCacheItem(s.Spd_LicenceCategoryId, s.Spd_CategoryName))
                .ToList()),
            TimeSpan.FromMinutes(10),
            cancellationToken) ?? [];

        if (qry.WorkerCategoryTypeId != null)
        {
            categories = categories.Where(s => s.Id == qry.WorkerCategoryTypeId);
        }
        if (qry.WorkerCategoryType != null && global::Spd.Utilities.Dynamics.DynamicsContextLookupHelpers.LicenceCategoryDictionary.TryGetValue(qry.WorkerCategoryType.ToString()!, out Guid guid))
        {
            categories = categories.Where(s => s.Id == guid);
        }

        // Convert to enum-backed response only after query filters have been applied.
        IEnumerable<Spd_LicenceCategory> entityProjection = categories.Select(c => new Spd_LicenceCategory
        {
            Spd_LicenceCategoryId = c.Id,
            Spd_CategoryName = c.Name
        });

        var list = mapper.Map<IEnumerable<WorkerLicenceCategoryResp>>(entityProjection);
        return new WorkerLicenceCategoryListResp
        {
            Items = list
        };
    }

    private sealed record WorkerLicenceCategoryCacheItem(Guid? Id, string? Name);
}