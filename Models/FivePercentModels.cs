using System.ComponentModel.DataAnnotations;

namespace TaxCalculate.Models
{
    /// <summary>
    /// Represents single monthly record for 5% calculation
    /// </summary>
    public class MonthlyOvertimeEntry
    {
        public int MonthIndex { get; set; } // 1 to 12
        public string MonthNameKhmer { get; set; } = string.Empty;
        public string MonthNameEnglish { get; set; } = string.Empty;
        public decimal BasicSalary { get; set; }
        public decimal Overtime { get; set; }
        public decimal TotalGross => BasicSalary + Overtime;
        public decimal FivePercentAmount => Math.Round(TotalGross * 0.05m, 2);
    }

    /// <summary>
    /// Request model for 5% Annual Calculation with Overtime
    /// </summary>
    public class FivePercentCalculationRequest
    {
        public string? EmployeeName { get; set; }

        public string Currency { get; set; } = "KHR"; // KHR or USD

        [Range(1, 100000, ErrorMessage = "Exchange rate must be positive")]
        public decimal ExchangeRate { get; set; } = 4034m;

        public int Year { get; set; } = DateTime.Now.Year;

        public decimal DefaultMonthlyBasicSalary { get; set; } = 1638000m;

        public decimal DefaultMonthlyOvertime { get; set; } = 1644800m;

        public List<MonthlyOvertimeEntry> MonthlyEntries { get; set; } = new();
    }

    /// <summary>
    /// Result model for 5% Annual Calculation
    /// </summary>
    public class FivePercentCalculationResult
    {
        public string? EmployeeName { get; set; }
        public string Currency { get; set; } = "KHR";
        public decimal ExchangeRate { get; set; } = 4034m;
        public int Year { get; set; }

        // Total 12-Month Calculations in Primary Currency
        public decimal TotalBasicSalary { get; set; }
        public decimal TotalOvertime { get; set; }
        public decimal TotalGrossEarnings { get; set; }
        public decimal TotalFivePercentAmount { get; set; }

        // Converted Currency Values
        public decimal TotalBasicSalaryKHR { get; set; }
        public decimal TotalBasicSalaryUSD { get; set; }

        public decimal TotalOvertimeKHR { get; set; }
        public decimal TotalOvertimeUSD { get; set; }

        public decimal TotalGrossEarningsKHR { get; set; }
        public decimal TotalGrossEarningsUSD { get; set; }

        public decimal TotalFivePercentKHR { get; set; }
        public decimal TotalFivePercentUSD { get; set; }

        public decimal AverageMonthlyFivePercentKHR { get; set; }
        public decimal AverageMonthlyFivePercentUSD { get; set; }

        public List<MonthlyOvertimeEntry> MonthlyEntries { get; set; } = new();
        public DateTime CalculatedAt { get; set; } = DateTime.Now;
    }
}
