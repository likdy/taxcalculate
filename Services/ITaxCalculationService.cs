using TaxCalculate.Models;

namespace TaxCalculate.Services
{
    public interface ITaxCalculationService
    {
        /// <summary>
        /// Calculates monthly salary tax progressively according to Cambodian Tax Regulations.
        /// </summary>
        TaxCalculationResult CalculateTax(TaxCalculationRequest request);

        /// <summary>
        /// Gets the configured progressive tax brackets.
        /// </summary>
        IReadOnlyList<TaxBracketConfig> GetConfiguredBrackets();

        /// <summary>
        /// Calculates 5% allowance/indemnity for 1 year (12 months) including overtime.
        /// </summary>
        FivePercentCalculationResult CalculateFivePercent(FivePercentCalculationRequest request);
    }
}
