using System.Collections.Generic;

namespace LbI.Salaries.Dto
{
    public class SalaryProcessSaveInputDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Remarks { get; set; }
        public List<SalaryProcessOutputDto> Items { get; set; }
    }
}
