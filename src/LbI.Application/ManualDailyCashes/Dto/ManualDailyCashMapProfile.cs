using AutoMapper;
using LbI.Entities;

namespace LbI.ManualDailyCashes.Dto
{
    public class ManualDailyCashMapProfile : Profile
    {
        public ManualDailyCashMapProfile()
        {
            CreateMap<ManualDailyCash, ManualDailyCashDto>();
            CreateMap<ManualDailyCashDto, ManualDailyCash>();

            CreateMap<ManualDailyCashExpenseDetail, ManualDailyCashExpenseDetailsDto>();
            CreateMap<ManualDailyCashExpenseDetailsDto, ManualDailyCashExpenseDetail>();

            CreateMap<ManualDailyCashIncomeDetail, ManualDailyCashIncomeDetailsDto>();
            CreateMap<ManualDailyCashIncomeDetailsDto, ManualDailyCashIncomeDetail>();
        }
        
    }
}
