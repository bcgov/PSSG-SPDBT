using AutoMapper;
using Spd.Utilities.Dataverse;
using Spd.Utilities.Dataverse.EarlyBound;

namespace Spd.Resource.Repository.LicenceFee;

internal class Mappings : Profile
{
    public Mappings()
    {
        _ = CreateMap<Spd_LicenceFee, LicenceFeeResp>()
         .ForMember(d => d.ServiceTypeCode, opt => opt.MapFrom(s => Enum.Parse<ServiceTypeEnum>(DataverseContextLookupHelpers.GetServiceTypeName(s.Spd_ServiceTypeId != null ? s.Spd_ServiceTypeId.Id : null))))
         .ForMember(d => d.BizTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetBizTypeEnum(s.Spd_BusinessType)))
         .ForMember(d => d.ApplicationTypeCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetLicenceApplicationTypeEnum(s.Spd_Type)))
         .ForMember(d => d.LicenceTermCode, opt => opt.MapFrom(s => SharedMappingFuncs.GetLicenceTermEnum(s.Spd_Term)))
         .ForMember(d => d.HasValidSwl90DayLicence, opt => opt.MapFrom(s => s.Spd_HasValidSwL90DayLicence == Spd_YesNo.Yes))
         .ForMember(d => d.Amount, opt => opt.MapFrom(s => s.Spd_Amount != null ? s.Spd_Amount.Value : (decimal?)null));
    }
}

