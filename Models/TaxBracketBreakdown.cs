namespace TaxCalculate.Models
{
    public class TaxBracketBreakdown
    {
        public int TierNumber { get; set; }
        public string RangeDisplayKhmer { get; set; } = string.Empty;
        public string RangeDisplayEnglish { get; set; } = string.Empty;
        public decimal RatePercent { get; set; }
        public decimal MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        
        /// <summary>
        /// The portion of taxable salary that falls into this bracket (KHR)
        /// </summary>
        public decimal TaxableAmountInBracketKHR { get; set; }

        /// <summary>
        /// The portion of taxable salary that falls into this bracket (USD)
        /// </summary>
        public decimal TaxableAmountInBracketUSD { get; set; }

        /// <summary>
        /// The calculated tax for this bracket (KHR)
        /// </summary>
        public decimal TaxAmountInBracketKHR { get; set; }

        /// <summary>
        /// The calculated tax for this bracket (USD)
        /// </summary>
        public decimal TaxAmountInBracketUSD { get; set; }

        /// <summary>
        /// True if employee's taxable income touches or exceeds this tier
        /// </summary>
        public bool IsApplicable { get; set; }

        /// <summary>
        /// True if this is the highest tier reached by the employee's income
        /// </summary>
        public bool IsCurrentHighestTier { get; set; }
    }
}
