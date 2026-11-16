using TaxCalculate.Models;

namespace TaxCalculate.Services
{
    public interface ICalculationHistoryService
    {
        Task<CalculationHistory> SaveCalculationAsync(TaxCalculationResult result);
        Task<List<CalculationHistory>> GetHistoryAsync(string? searchTerm = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<CalculationHistory?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
