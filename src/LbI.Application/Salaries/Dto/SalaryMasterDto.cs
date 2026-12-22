namespace LbI.Salaries.Dto
{
    public class SalaryMasterDto
    {
        public int Id { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int GrandTotal { get; set; }
        public int TotalDays { get; set; }
        public string Remarks { get; set; }
    }
}
