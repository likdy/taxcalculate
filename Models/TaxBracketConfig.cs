namespace TaxCalculate.Models
{
    public class TaxBracketConfig
    {
        public int Id { get; set; }
        public int TierNumber { get; set; }
        public decimal MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public decimal RatePercent { get; set; }
        public string RangeKhmer { get; set; } = string.Empty;
        public string RangeEnglish { get; set; } = string.Empty;

        public bool IsUncapped => !MaxSalary.HasValue;

        public decimal BracketCap => MaxSalary.HasValue ? (MaxSalary.Value - MinSalary) : decimal.MaxValue;
    }
}
