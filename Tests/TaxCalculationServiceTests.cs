using TaxCalculate.Models;
using TaxCalculate.Services;

namespace TaxCalculate.Tests
{
    public static class TaxCalculationServiceTests
    {
        public static void RunAllTests()
        {
            var service = new TaxCalculationService();

            // Test 1: Zero Salary
            var t1 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 0m, Currency = "KHR" });
            Assert(t1.MonthlyTaxKHR == 0m, "Test 1 Failed: Tax on 0 KHR should be 0");
            Assert(t1.NetSalaryKHR == 0m, "Test 1 Failed: Net salary should be 0");

            // Test 2: Salary inside 0% bracket (e.g. 1,400,000 KHR)
            var t2 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 1400000m, Currency = "KHR" });
            Assert(t2.MonthlyTaxKHR == 0m, "Test 2 Failed: Tax on 1.4M KHR should be 0");
            Assert(t2.NetSalaryKHR == 1400000m, "Test 2 Failed: Net on 1.4M KHR should be 1.4M");

            // Test 3: Exactly at boundary 1,500,000 KHR
            var t3 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 1500000m, Currency = "KHR" });
            Assert(t3.MonthlyTaxKHR == 0m, "Test 3 Failed: Tax on 1.5M KHR should be 0");

            // Test 4: In 5% bracket (1,800,000 KHR)
            // (1,800,000 - 1,500,000) = 300,000 KHR * 5% = 15,000 KHR
            var t4 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 1800000m, Currency = "KHR" });
            Assert(t4.MonthlyTaxKHR == 15000m, $"Test 4 Failed: Expected 15,000 KHR but got {t4.MonthlyTaxKHR}");
            Assert(t4.NetSalaryKHR == 1785000m, $"Test 4 Failed: Expected net 1,785,000 but got {t4.NetSalaryKHR}");

            // Test 5: Full 5% bracket cap (2,000,000 KHR)
            // 500,000 * 5% = 25,000 KHR
            var t5 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 2000000m, Currency = "KHR" });
            Assert(t5.MonthlyTaxKHR == 25000m, $"Test 5 Failed: Expected 25,000 KHR but got {t5.MonthlyTaxKHR}");

            // Test 6: In 10% bracket (4,034,000 KHR - equivalent to $1,000 @ 4034 exchange rate)
            // Tier 1 (0 to 1.5M): 0
            // Tier 2 (1.5M to 2M): 500,000 * 5% = 25,000 KHR
            // Tier 3 (2M to 4,034,000): 2,034,000 * 10% = 203,400 KHR
            // Total Tax = 25,000 + 203,400 = 228,400 KHR
            var t6 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 1000m, Currency = "USD", ExchangeRate = 4034m });
            Assert(t6.MonthlyTaxKHR == 228400m, $"Test 6 Failed: Expected 228,400 KHR but got {t6.MonthlyTaxKHR}");
            Assert(t6.MonthlyTaxUSD == 56.62m, $"Test 6 Failed: Expected 56.62 USD but got {t6.MonthlyTaxUSD}");

            // Test 7: Full 10% bracket cap (8,500,000 KHR)
            // Tier 2: 25,000 KHR
            // Tier 3: 6,500,000 * 10% = 650,000 KHR
            // Total = 675,000 KHR
            var t7 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 8500000m, Currency = "KHR" });
            Assert(t7.MonthlyTaxKHR == 675000m, $"Test 7 Failed: Expected 675,000 KHR but got {t7.MonthlyTaxKHR}");

            // Test 8: In 15% bracket (10,000,000 KHR)
            // Tier 2: 25,000 KHR
            // Tier 3: 650,000 KHR
            // Tier 4: (10,000,000 - 8,500,000) = 1,500,000 * 15% = 225,000 KHR
            // Total = 25,000 + 650,000 + 225,000 = 900,000 KHR
            var t8 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 10000000m, Currency = "KHR" });
            Assert(t8.MonthlyTaxKHR == 900000m, $"Test 8 Failed: Expected 900,000 KHR but got {t8.MonthlyTaxKHR}");

            // Test 9: Full 15% bracket cap (12,500,000 KHR)
            // Tier 2: 25,000 KHR
            // Tier 3: 650,000 KHR
            // Tier 4: 4,000,000 * 15% = 600,000 KHR
            // Total = 1,275,000 KHR
            var t9 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 12500000m, Currency = "KHR" });
            Assert(t9.MonthlyTaxKHR == 1275000m, $"Test 9 Failed: Expected 1,275,000 KHR but got {t9.MonthlyTaxKHR}");

            // Test 10: In 20% bracket (15,000,000 KHR)
            // Prior tiers total = 1,275,000 KHR
            // Tier 5: (15,000,000 - 12,500,000) = 2,500,000 * 20% = 500,000 KHR
            // Total = 1,775,000 KHR
            var t10 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 15000000m, Currency = "KHR" });
            Assert(t10.MonthlyTaxKHR == 1775000m, $"Test 10 Failed: Expected 1,775,000 KHR but got {t10.MonthlyTaxKHR}");

            // Test 11: Dependent Relief (150,000 KHR per dependent)
            // Salary: 4,034,000 KHR ($1000) with 2 dependents (300,000 KHR deduction)
            // Taxable salary = 4,034,000 - 300,000 = 3,734,000 KHR
            // Tier 2: 25,000 KHR
            // Tier 3: (3,734,000 - 2,000,000) = 1,734,000 * 10% = 173,400 KHR
            // Total tax = 25,000 + 173,400 = 198,400 KHR
            var t11 = service.CalculateTax(new TaxCalculationRequest { BasicSalary = 1000m, Currency = "USD", ExchangeRate = 4034m, DependentsCount = 2 });
            Assert(t11.MonthlyTaxKHR == 198400m, $"Test 11 Failed: Expected 198,400 KHR with 2 dependents but got {t11.MonthlyTaxKHR}");

            // Test 12: Reference Screenshot Exact Test Case
            // Basic: 1,638,000 KHR, Overtime: 1,644,800 KHR, Exchange Rate: 4034 KHR/USD
            // Gross: 3,282,800 KHR
            // Tier 1 (0 to 1.5M): 0 KHR
            // Tier 2 (1.5M to 2M): 500,000 * 5% = 25,000 KHR
            // Tier 3 (2M to 3,282,800): 1,282,800 * 10% = 128,280 KHR
            // Total Tax = 153,280 KHR (Top Rate = 10%)
            // Net Salary = 3,282,800 - 153,280 = 3,129,520 KHR
            // 1st Payment (1/2) = 1,638,000 / 2 = 819,000 KHR
            // 2nd Payment = 3,129,520 - 819,000 = 2,310,520 KHR
            // 2nd Payment USD Whole = Round(2,310,520 / 4034) = 573 USD
            var t12 = service.CalculateTax(new TaxCalculationRequest 
            { 
                BasicSalary = 1638000m, 
                AdditionalBenefits = 1644800m, 
                Currency = "KHR", 
                ExchangeRate = 4034m 
            });
            Assert(t12.GrossSalaryKHR == 3282800m, $"Test 12 Failed: Expected gross 3,282,800 KHR but got {t12.GrossSalaryKHR}");
            Assert(t12.MonthlyTaxKHR == 153280m, $"Test 12 Failed: Expected tax 153,280 KHR but got {t12.MonthlyTaxKHR}");
            Assert(t12.TopTaxRatePercent == 10m, $"Test 12 Failed: Expected top rate 10% but got {t12.TopTaxRatePercent}");
            Assert(t12.FirstPaymentKHR == 819000m, $"Test 12 Failed: Expected 1st payment 819,000 KHR but got {t12.FirstPaymentKHR}");
            Assert(t12.SecondPaymentKHR == 2310520m, $"Test 12 Failed: Expected 2nd payment 2,310,520 KHR but got {t12.SecondPaymentKHR}");
            Assert(t12.SecondPaymentUSDWhole == 573m, $"Test 12 Failed: Expected 2nd payment USD 573 but got {t12.SecondPaymentUSDWhole}");

            // Test 13: 5% Annual Calculation with Overtime (12 months)
            var t13 = service.CalculateFivePercent(new FivePercentCalculationRequest
            {
                DefaultMonthlyBasicSalary = 1638000m,
                DefaultMonthlyOvertime = 1644800m,
                Currency = "KHR",
                ExchangeRate = 4034m,
                Year = 2026
            });
            Assert(t13.TotalGrossEarningsKHR == 39393600m, $"Test 13 Failed: Expected total gross 39,393,600 KHR but got {t13.TotalGrossEarningsKHR}");
            Assert(t13.TotalFivePercentKHR == 1969680m, $"Test 13 Failed: Expected 5% 1,969,680 KHR but got {t13.TotalFivePercentKHR}");
            Assert(t13.TotalFivePercentUSD == 488.27m, $"Test 13 Failed: Expected 5% USD 488.27 but got {t13.TotalFivePercentUSD}");

            Console.WriteLine("ALL 13 TEST CASES (INCLUDING 5% ANNUAL CALCULATION) PASSED SUCCESSFULLY!");
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException($"Assertion failure: {message}");
            }
        }
    }
}
