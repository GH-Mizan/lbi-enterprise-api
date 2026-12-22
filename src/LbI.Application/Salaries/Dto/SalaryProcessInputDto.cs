using LbI.Common;

namespace LbI.Salaries.Dto
{
    public class SalaryProcessInputDto: FilterBaseDto   
    {
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
