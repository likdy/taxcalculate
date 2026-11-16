namespace TaxCalculate.Models
{
    public class TaxCalculationResult
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public DateTime CalculationDate { get; set; } = DateTime.Now;
        public string? EmployeeName { get; set; }
        public string InputCurrency { get; set; } = "KHR";
        public decimal ExchangeRate { get; set; } = 4034m;

        // Base input values
        public decimal InputBasicSalary { get; set; }
        public decimal InputAdditionalBenefits { get; set; }
        public int DependentsCount { get; set; }
        public decimal DependentReliefPerPersonKHR { get; set; } = 150000m; // Cambodia standard dependent relief
        public decimal InputCustomDeduction { get; set; }

        // KHR Values
        public decimal BasicSalaryKHR { get; set; }
        public decimal AdditionalBenefitsKHR { get; set; }
        public decimal GrossSalaryKHR { get; set; }
        public decimal DependentReliefKHR { get; set; }
        public decimal CustomDeductionKHR { get; set; }
        public decimal TotalDeductionsKHR { get; set; }
        public decimal TaxableSalaryKHR { get; set; }
        public decimal MonthlyTaxKHR { get; set; }
        public decimal NetSalaryKHR { get; set; }

        // USD Values
        public decimal BasicSalaryUSD { get; set; }
        public decimal AdditionalBenefitsUSD { get; set; }
        public decimal GrossSalaryUSD { get; set; }
        public decimal DependentReliefUSD { get; set; }
        public decimal CustomDeductionUSD { get; set; }
        public decimal TotalDeductionsUSD { get; set; }
        public decimal TaxableSalaryUSD { get; set; }
        public decimal MonthlyTaxUSD { get; set; }
        public decimal NetSalaryUSD { get; set; }

        // Effective Rate (%)
        public decimal EffectiveTaxRate { get; set; }
        public decimal TopTaxRatePercent { get; set; }

        // Cambodia 2-Time Monthly Salary Payments (លើកទី១ = 1/2 ប្រាក់ខែគោល, លើកទី២ = សល់ពីប្រាក់ខែសុទ្ធ)
        public decimal FirstPaymentKHR { get; set; }
        public decimal FirstPaymentUSD { get; set; }
        public decimal SecondPaymentKHR { get; set; }
        public decimal SecondPaymentUSD { get; set; }
        public decimal SecondPaymentUSDWhole { get; set; }

        // Detailed progressive brackets breakdown
        public List<TaxBracketBreakdown> BracketBreakdowns { get; set; } = new();

        public string? Notes { get; set; }

        // Quick helper status
        public bool IsTaxFree => MonthlyTaxKHR <= 0;
        public string HighestTierNameKhmer { get; set; } = string.Empty;
        public string HighestTierNameEnglish { get; set; } = string.Empty;
    }
}
