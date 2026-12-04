using AutoMapper;
using Spd.Resource.Repository.Biz;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Manager.Licence.UnitTest;

public class BizAccountUpdateMappingTests
{
    [Fact]
    public void UpdateBizMappingPreservesAccountId()
    {
        var mapper = new MapperConfiguration(cfg =>
            cfg.AddProfile<Spd.Resource.Repository.Biz.Mappings>()).CreateMapper();
        var accountId = Guid.NewGuid();
        var account = new Account { AccountId = accountId };
        var command = new UpdateBizCmd
        {
            Id = Guid.NewGuid(),
            BizName = "Updated business"
        };

        var result = mapper.Map(command, account);

        Assert.Equal(accountId, result.Id);
        Assert.Equal(accountId, result.AccountId);
        Assert.Equal("Updated business", result.Name);
    }
}
