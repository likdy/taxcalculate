using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TaxCalculate.Data;
using TaxCalculate.Models;

namespace TaxCalculate.Services
{
    public class CalculationHistoryService : ICalculationHistoryService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CalculationHistoryService> _logger;
        private readonly string _fallbackFilePath;
        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        public CalculationHistoryService(
            IServiceProvider serviceProvider,
            IWebHostEnvironment environment,
            ILogger<CalculationHistoryService> logger)
        {
            _serviceProvider = serviceProvider;
            _environment = environment;
            _logger = logger;

            string dataDir = Path.Combine(_environment.ContentRootPath, "App_Data");
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }
            _fallbackFilePath = Path.Combine(dataDir, "calculation_history.json");
        }

        public async Task<CalculationHistory> SaveCalculationAsync(TaxCalculationResult result)
        {
            var entity = new CalculationHistory
            {
                ReferenceNumber = result.ReferenceNumber,
                EmployeeName = result.EmployeeName,
                InputCurrency = result.InputCurrency,
                InputBasicSalary = result.InputBasicSalary,
                InputAdditionalBenefits = result.InputAdditionalBenefits,
                ExchangeRate = result.ExchangeRate,
                DependentsCount = result.DependentsCount,
                GrossSalaryKHR = result.GrossSalaryKHR,
                TaxableSalaryKHR = result.TaxableSalaryKHR,
                MonthlyTaxKHR = result.MonthlyTaxKHR,
                MonthlyTaxUSD = result.MonthlyTaxUSD,
                NetSalaryKHR = result.NetSalaryKHR,
                NetSalaryUSD = result.NetSalaryUSD,
                EffectiveTaxRate = result.EffectiveTaxRate,
                CalculationDate = result.CalculationDate,
                Notes = result.Notes
            };

            // Try SQL Server through EF Core
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetService<AppDbContext>();
                if (dbContext != null && await dbContext.Database.CanConnectAsync())
                {
                    await dbContext.Database.EnsureCreatedAsync();
                    dbContext.CalculationHistories.Add(entity);
                    await dbContext.SaveChangesAsync();
                    return entity;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SQL Server unavailable or not ready. Falling back to local file storage for history.");
            }

            // Fallback storage
            await _fileLock.WaitAsync();
            try
            {
                var list = await ReadFallbackListAsync();
                entity.Id = list.Count > 0 ? list.Max(x => x.Id) + 1 : 1;
                list.Insert(0, entity);
                await WriteFallbackListAsync(list);
            }
            finally
            {
                _fileLock.Release();
            }

            return entity;
        }

        public async Task<List<CalculationHistory>> GetHistoryAsync(string? searchTerm = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Try SQL Server through EF Core
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetService<AppDbContext>();
                if (dbContext != null && await dbContext.Database.CanConnectAsync())
                {
                    IQueryable<CalculationHistory> query = dbContext.CalculationHistories.AsNoTracking();

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        string term = searchTerm.Trim().ToLower();
                        query = query.Where(h =>
                            (h.EmployeeName != null && h.EmployeeName.ToLower().Contains(term)) ||
                            h.ReferenceNumber.ToLower().Contains(term));
                    }

                    if (fromDate.HasValue)
                    {
                        query = query.Where(h => h.CalculationDate >= fromDate.Value.Date);
                    }

                    if (toDate.HasValue)
                    {
                        var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                        query = query.Where(h => h.CalculationDate <= endOfDay);
                    }

                    return await query.OrderByDescending(h => h.CalculationDate).Take(100).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SQL Server query failed. Reading from local fallback storage.");
            }

            // Fallback
            await _fileLock.WaitAsync();
            try
            {
                var list = await ReadFallbackListAsync();
                IEnumerable<CalculationHistory> query = list;

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    string term = searchTerm.Trim().ToLower();
                    query = query.Where(h =>
                        (!string.IsNullOrEmpty(h.EmployeeName) && h.EmployeeName.ToLower().Contains(term)) ||
                        h.ReferenceNumber.ToLower().Contains(term));
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(h => h.CalculationDate >= fromDate.Value.Date);
                }

                if (toDate.HasValue)
                {
                    var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                    query = query.Where(h => h.CalculationDate <= endOfDay);
                }

                return query.OrderByDescending(h => h.CalculationDate).Take(100).ToList();
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<CalculationHistory?> GetByIdAsync(int id)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetService<AppDbContext>();
                if (dbContext != null && await dbContext.Database.CanConnectAsync())
                {
                    return await dbContext.CalculationHistories.FindAsync(id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get history record from SQL Server.");
            }

            await _fileLock.WaitAsync();
            try
            {
                var list = await ReadFallbackListAsync();
                return list.FirstOrDefault(x => x.Id == id);
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            bool deletedFromDb = false;

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetService<AppDbContext>();
                if (dbContext != null && await dbContext.Database.CanConnectAsync())
                {
                    var item = await dbContext.CalculationHistories.FindAsync(id);
                    if (item != null)
                    {
                        dbContext.CalculationHistories.Remove(item);
                        await dbContext.SaveChangesAsync();
                        deletedFromDb = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete history record from SQL Server.");
            }

            await _fileLock.WaitAsync();
            try
            {
                var list = await ReadFallbackListAsync();
                var item = list.FirstOrDefault(x => x.Id == id);
                if (item != null)
                {
                    list.Remove(item);
                    await WriteFallbackListAsync(list);
                    return true;
                }
            }
            finally
            {
                _fileLock.Release();
            }

            return deletedFromDb;
        }

        private async Task<List<CalculationHistory>> ReadFallbackListAsync()
        {
            if (!File.Exists(_fallbackFilePath))
            {
                return new List<CalculationHistory>();
            }

            try
            {
                string json = await File.ReadAllTextAsync(_fallbackFilePath);
                return JsonSerializer.Deserialize<List<CalculationHistory>>(json) ?? new List<CalculationHistory>();
            }
            catch
            {
                return new List<CalculationHistory>();
            }
        }

        private async Task WriteFallbackListAsync(List<CalculationHistory> list)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);
            await File.WriteAllTextAsync(_fallbackFilePath, json);
        }
    }
}
