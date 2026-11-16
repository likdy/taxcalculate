using Microsoft.Extensions.Configuration;
using TaxCalculate.Models;

namespace TaxCalculate.Services
{
    public class TaxCalculationService : ITaxCalculationService
    {
        private readonly List<TaxBracketConfig> _brackets;
        private const decimal DefaultDependentReliefKHR = 150000m; // Prakas No. 009 MEF: 150,000 KHR per dependent spouse/child

        public TaxCalculationService(IConfiguration? configuration = null)
        {
            var configuredList = configuration?.GetSection("TaxBrackets").Get<List<TaxBracketConfig>>();
            if (configuredList != null && configuredList.Count > 0)
            {
                _brackets = configuredList.OrderBy(b => b.MinSalary).ToList();
            }
            else
            {
                _brackets = GetDefaultBrackets();
            }
        }

        private static List<TaxBracketConfig> GetDefaultBrackets()
        {
            // Default official Cambodia Progressive Monthly Tax on Salary Brackets
            return new List<TaxBracketConfig>
            {
                new()
                {
                    Id = 1,
                    TierNumber = 1,
                    MinSalary = 0m,
                    MaxSalary = 1500000m,
                    RatePercent = 0m,
                    RangeKhmer = "0 – 1,500,000",
                    RangeEnglish = "0 – 1,500,000"
                },
                new()
                {
                    Id = 2,
                    TierNumber = 2,
                    MinSalary = 1500000m,
                    MaxSalary = 2000000m,
                    RatePercent = 5m,
                    RangeKhmer = "1,500,001 – 2,000,000",
                    RangeEnglish = "1,500,001 – 2,000,000"
                },
                new()
                {
                    Id = 3,
                    TierNumber = 3,
                    MinSalary = 2000000m,
                    MaxSalary = 8500000m,
                    RatePercent = 10m,
                    RangeKhmer = "2,000,001 – 8,500,000",
                    RangeEnglish = "2,000,001 – 8,500,000"
                },
                new()
                {
                    Id = 4,
                    TierNumber = 4,
                    MinSalary = 8500000m,
                    MaxSalary = 12500000m,
                    RatePercent = 15m,
                    RangeKhmer = "8,500,001 – 12,500,000",
                    RangeEnglish = "8,500,001 – 12,500,000"
                },
                new()
                {
                    Id = 5,
                    TierNumber = 5,
                    MinSalary = 12500000m,
                    MaxSalary = null,
                    RatePercent = 20m,
                    RangeKhmer = "លើសពី 12,500,000",
                    RangeEnglish = "Above 12,500,000"
                }
            };
        }

        public IReadOnlyList<TaxBracketConfig> GetConfiguredBrackets() => _brackets.AsReadOnly();

        public TaxCalculationResult CalculateTax(TaxCalculationRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            // Sanitization & Safe defaults
            decimal basicSalaryInput = Math.Max(0m, request.BasicSalary);
            decimal additionalBenefitsInput = Math.Max(0m, request.AdditionalBenefits);
            decimal exchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 4034m;
            int dependentsCount = Math.Max(0, Math.Min(20, request.DependentsCount));
            decimal customDeductionInput = Math.Max(0m, request.CustomDeduction);
            string currency = string.Equals(request.Currency, "USD", StringComparison.OrdinalIgnoreCase) ? "USD" : "KHR";

            // Convert inputs into base KHR and USD representations
            decimal basicSalaryKHR;
            decimal basicSalaryUSD;
            decimal additionalBenefitsKHR;
            decimal additionalBenefitsUSD;
            decimal customDeductionKHR;
            decimal customDeductionUSD;

            if (currency == "USD")
            {
                basicSalaryUSD = basicSalaryInput;
                basicSalaryKHR = Math.Round(basicSalaryUSD * exchangeRate, 0, MidpointRounding.AwayFromZero);

                additionalBenefitsUSD = additionalBenefitsInput;
                additionalBenefitsKHR = Math.Round(additionalBenefitsUSD * exchangeRate, 0, MidpointRounding.AwayFromZero);

                customDeductionUSD = customDeductionInput;
                customDeductionKHR = Math.Round(customDeductionUSD * exchangeRate, 0, MidpointRounding.AwayFromZero);
            }
            else
            {
                basicSalaryKHR = Math.Round(basicSalaryInput, 0, MidpointRounding.AwayFromZero);
                basicSalaryUSD = exchangeRate > 0 ? Math.Round(basicSalaryKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

                additionalBenefitsKHR = Math.Round(additionalBenefitsInput, 0, MidpointRounding.AwayFromZero);
                additionalBenefitsUSD = exchangeRate > 0 ? Math.Round(additionalBenefitsKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

                customDeductionKHR = Math.Round(customDeductionInput, 0, MidpointRounding.AwayFromZero);
                customDeductionUSD = exchangeRate > 0 ? Math.Round(customDeductionKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;
            }

            // Gross salary
            decimal grossSalaryKHR = basicSalaryKHR + additionalBenefitsKHR;
            decimal grossSalaryUSD = exchangeRate > 0 ? Math.Round(grossSalaryKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Dependent relief (in Cambodia: 150,000 KHR per dependent)
            decimal dependentReliefKHR = dependentsCount * DefaultDependentReliefKHR;
            decimal dependentReliefUSD = exchangeRate > 0 ? Math.Round(dependentReliefKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Total deductions
            decimal totalDeductionsKHR = dependentReliefKHR + customDeductionKHR;
            decimal totalDeductionsUSD = exchangeRate > 0 ? Math.Round(totalDeductionsKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Taxable salary
            decimal taxableSalaryKHR = Math.Max(0m, grossSalaryKHR - totalDeductionsKHR);
            decimal taxableSalaryUSD = exchangeRate > 0 ? Math.Round(taxableSalaryKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Progressive Bracket Calculation
            var breakdowns = new List<TaxBracketBreakdown>();
            decimal totalTaxKHR = 0m;
            int highestTierNumber = 1;

            foreach (var bracket in _brackets.OrderBy(b => b.MinSalary))
            {
                decimal lowerBound = bracket.MinSalary;
                decimal? upperBound = bracket.MaxSalary;
                decimal rateFraction = bracket.RatePercent / 100m;

                decimal taxableInBracketKHR = 0m;

                if (taxableSalaryKHR > lowerBound)
                {
                    if (upperBound.HasValue)
                    {
                        taxableInBracketKHR = Math.Min(taxableSalaryKHR, upperBound.Value) - lowerBound;
                    }
                    else
                    {
                        taxableInBracketKHR = taxableSalaryKHR - lowerBound;
                    }
                }

                taxableInBracketKHR = Math.Max(0m, taxableInBracketKHR);
                decimal taxInBracketKHR = Math.Round(taxableInBracketKHR * rateFraction, 0, MidpointRounding.AwayFromZero);
                totalTaxKHR += taxInBracketKHR;

                bool isApplicable = taxableSalaryKHR > lowerBound || (lowerBound == 0 && taxableSalaryKHR == 0);
                if (isApplicable)
                {
                    highestTierNumber = bracket.TierNumber;
                }

                decimal taxableInBracketUSD = exchangeRate > 0 ? Math.Round(taxableInBracketKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;
                decimal taxInBracketUSD = exchangeRate > 0 ? Math.Round(taxInBracketKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

                breakdowns.Add(new TaxBracketBreakdown
                {
                    TierNumber = bracket.TierNumber,
                    RangeDisplayKhmer = bracket.RangeKhmer,
                    RangeDisplayEnglish = bracket.RangeEnglish,
                    RatePercent = bracket.RatePercent,
                    MinSalary = bracket.MinSalary,
                    MaxSalary = bracket.MaxSalary,
                    TaxableAmountInBracketKHR = taxableInBracketKHR,
                    TaxableAmountInBracketUSD = taxableInBracketUSD,
                    TaxAmountInBracketKHR = taxInBracketKHR,
                    TaxAmountInBracketUSD = taxInBracketUSD,
                    IsApplicable = isApplicable,
                    IsCurrentHighestTier = false // updated after loop
                });
            }

            // Flag the highest applicable tier
            var highestTierBreakdown = breakdowns.FirstOrDefault(b => b.TierNumber == highestTierNumber)
                                     ?? breakdowns.FirstOrDefault();
            if (highestTierBreakdown != null)
            {
                highestTierBreakdown.IsCurrentHighestTier = true;
            }

            decimal totalTaxUSD = exchangeRate > 0 ? Math.Round(totalTaxKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Net Salary = Gross Salary - Total Tax
            decimal netSalaryKHR = Math.Max(0m, grossSalaryKHR - totalTaxKHR);
            decimal netSalaryUSD = exchangeRate > 0 ? Math.Round(netSalaryKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;

            // Effective tax rate based on gross salary
            decimal effectiveTaxRate = grossSalaryKHR > 0 ? Math.Round((totalTaxKHR / grossSalaryKHR) * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

            // 1st & 2nd installment payments according to Cambodian salary payment practice
            decimal firstPaymentKHR = Math.Round(basicSalaryKHR / 2m, 0, MidpointRounding.AwayFromZero);
            decimal firstPaymentUSD = exchangeRate > 0 ? Math.Round(firstPaymentKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;
            decimal secondPaymentKHR = Math.Max(0m, netSalaryKHR - firstPaymentKHR);
            decimal secondPaymentUSD = exchangeRate > 0 ? Math.Round(secondPaymentKHR / exchangeRate, 2, MidpointRounding.AwayFromZero) : 0m;
            decimal secondPaymentUSDWhole = exchangeRate > 0 ? Math.Round(secondPaymentKHR / exchangeRate, 0, MidpointRounding.AwayFromZero) : 0m;
            decimal topTaxRatePercent = highestTierBreakdown?.RatePercent ?? 0m;

            string referenceNumber = $"TAX-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

            return new TaxCalculationResult
            {
                ReferenceNumber = referenceNumber,
                CalculationDate = DateTime.Now,
                EmployeeName = string.IsNullOrWhiteSpace(request.EmployeeName) ? "General Employee" : request.EmployeeName.Trim(),
                InputCurrency = currency,
                ExchangeRate = exchangeRate,
                InputBasicSalary = basicSalaryInput,
                InputAdditionalBenefits = additionalBenefitsInput,
                DependentsCount = dependentsCount,
                DependentReliefPerPersonKHR = DefaultDependentReliefKHR,
                InputCustomDeduction = customDeductionInput,

                BasicSalaryKHR = basicSalaryKHR,
                BasicSalaryUSD = basicSalaryUSD,
                AdditionalBenefitsKHR = additionalBenefitsKHR,
                AdditionalBenefitsUSD = additionalBenefitsUSD,
                GrossSalaryKHR = grossSalaryKHR,
                GrossSalaryUSD = grossSalaryUSD,

                DependentReliefKHR = dependentReliefKHR,
                DependentReliefUSD = dependentReliefUSD,
                CustomDeductionKHR = customDeductionKHR,
                CustomDeductionUSD = customDeductionUSD,
                TotalDeductionsKHR = totalDeductionsKHR,
                TotalDeductionsUSD = totalDeductionsUSD,

                TaxableSalaryKHR = taxableSalaryKHR,
                TaxableSalaryUSD = taxableSalaryUSD,

                MonthlyTaxKHR = totalTaxKHR,
                MonthlyTaxUSD = totalTaxUSD,
                NetSalaryKHR = netSalaryKHR,
                NetSalaryUSD = netSalaryUSD,
                EffectiveTaxRate = effectiveTaxRate,
                TopTaxRatePercent = topTaxRatePercent,

                FirstPaymentKHR = firstPaymentKHR,
                FirstPaymentUSD = firstPaymentUSD,
                SecondPaymentKHR = secondPaymentKHR,
                SecondPaymentUSD = secondPaymentUSD,
                SecondPaymentUSDWhole = secondPaymentUSDWhole,

                BracketBreakdowns = breakdowns,
                Notes = request.Notes,
                HighestTierNameKhmer = highestTierBreakdown?.RangeDisplayKhmer ?? string.Empty,
                HighestTierNameEnglish = highestTierBreakdown?.RangeDisplayEnglish ?? string.Empty
            };
        }

        public FivePercentCalculationResult CalculateFivePercent(FivePercentCalculationRequest request)
        {
            var isUSD = string.Equals(request.Currency, "USD", StringComparison.OrdinalIgnoreCase);
            var exchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 4034m;

            var monthNamesKhmer = new[]
            {
                "មករា (ខែទី ១)", "កុម្ភៈ (ខែទី ២)", "មីនា (ខែទី ៣)", "មេសា (ខែទី ៤)",
                "ឧសភា (ខែទី ៥)", "មិថុនា (ខែទី ៦)", "កក្កដា (ខែទី ៧)", "សីហា (ខែទី ៨)",
                "កញ្ញា (ខែទី ៩)", "តុលា (ខែទី ១០)", "វិច្ឆិកា (ខែទី ១១)", "ធ្នូ (ខែទី ១២)"
            };

            var monthNamesEnglish = new[]
            {
                "January (M1)", "February (M2)", "March (M3)", "April (M4)",
                "May (M5)", "June (M6)", "July (M7)", "August (M8)",
                "September (M9)", "October (M10)", "November (M11)", "December (M12)"
            };

            var entries = new List<MonthlyOvertimeEntry>();

            for (int i = 0; i < 12; i++)
            {
                var monthIdx = i + 1;
                var existing = request.MonthlyEntries?.FirstOrDefault(m => m.MonthIndex == monthIdx);

                var basic = existing != null ? existing.BasicSalary : request.DefaultMonthlyBasicSalary;
                var ot = existing != null ? existing.Overtime : request.DefaultMonthlyOvertime;

                entries.Add(new MonthlyOvertimeEntry
                {
                    MonthIndex = monthIdx,
                    MonthNameKhmer = monthNamesKhmer[i],
                    MonthNameEnglish = monthNamesEnglish[i],
                    BasicSalary = Math.Max(0m, basic),
                    Overtime = Math.Max(0m, ot)
                });
            }

            var totalBasic = entries.Sum(e => e.BasicSalary);
            var totalOvertime = entries.Sum(e => e.Overtime);
            var totalGross = totalBasic + totalOvertime;
            var totalFivePercent = Math.Round(totalGross * 0.05m, 2);

            decimal totalBasicKHR, totalBasicUSD;
            decimal totalOtKHR, totalOtUSD;
            decimal totalGrossKHR, totalGrossUSD;
            decimal totalFivePercentKHR, totalFivePercentUSD;

            if (isUSD)
            {
                totalBasicUSD = totalBasic;
                totalBasicKHR = Math.Round(totalBasic * exchangeRate, 0);

                totalOtUSD = totalOvertime;
                totalOtKHR = Math.Round(totalOvertime * exchangeRate, 0);

                totalGrossUSD = totalGross;
                totalGrossKHR = Math.Round(totalGross * exchangeRate, 0);

                totalFivePercentUSD = totalFivePercent;
                totalFivePercentKHR = Math.Round(totalFivePercent * exchangeRate, 0);
            }
            else
            {
                totalBasicKHR = totalBasic;
                totalBasicUSD = Math.Round(totalBasic / exchangeRate, 2);

                totalOtKHR = totalOvertime;
                totalOtUSD = Math.Round(totalOvertime / exchangeRate, 2);

                totalGrossKHR = totalGross;
                totalGrossUSD = Math.Round(totalGross / exchangeRate, 2);

                totalFivePercentKHR = totalFivePercent;
                totalFivePercentUSD = Math.Round(totalFivePercent / exchangeRate, 2);
            }

            return new FivePercentCalculationResult
            {
                EmployeeName = request.EmployeeName,
                Currency = isUSD ? "USD" : "KHR",
                ExchangeRate = exchangeRate,
                Year = request.Year > 0 ? request.Year : DateTime.Now.Year,

                TotalBasicSalary = totalBasic,
                TotalOvertime = totalOvertime,
                TotalGrossEarnings = totalGross,
                TotalFivePercentAmount = totalFivePercent,

                TotalBasicSalaryKHR = totalBasicKHR,
                TotalBasicSalaryUSD = totalBasicUSD,

                TotalOvertimeKHR = totalOtKHR,
                TotalOvertimeUSD = totalOtUSD,

                TotalGrossEarningsKHR = totalGrossKHR,
                TotalGrossEarningsUSD = totalGrossUSD,

                TotalFivePercentKHR = totalFivePercentKHR,
                TotalFivePercentUSD = totalFivePercentUSD,

                AverageMonthlyFivePercentKHR = Math.Round(totalFivePercentKHR / 12m, 0),
                AverageMonthlyFivePercentUSD = Math.Round(totalFivePercentUSD / 12m, 2),

                MonthlyEntries = entries,
                CalculatedAt = DateTime.Now
            };
        }
    }
}
