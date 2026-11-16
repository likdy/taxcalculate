using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaxCalculate.Models;
using TaxCalculate.Services;

namespace TaxCalculate.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaxCalculationService _taxService;
        private readonly ICalculationHistoryService _historyService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ITaxCalculationService taxService,
            ICalculationHistoryService historyService,
            ILogger<HomeController> logger)
        {
            _taxService = taxService;
            _historyService = historyService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var defaultRequest = new TaxCalculationRequest
            {
                Currency = "KHR",
                BasicSalary = 0m,
                AdditionalBenefits = 0m,
                ExchangeRate = 4034m,
                DependentsCount = 0,
                CustomDeduction = 0m
            };

            ViewBag.TaxBrackets = _taxService.GetConfiguredBrackets();
            return View(defaultRequest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CalculateForm(TaxCalculationRequest request)
        {
            ViewBag.TaxBrackets = _taxService.GetConfiguredBrackets();

            if (!ModelState.IsValid)
            {
                return View("Index", request);
            }

            var result = _taxService.CalculateTax(request);
            ViewBag.CalculationResult = result;
            return View("Index", request);
        }

        [HttpPost]
        public IActionResult Calculate([FromBody] TaxCalculationRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Invalid calculation request payload." });
            }

            try
            {
                var result = _taxService.CalculateTax(request);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing tax calculation.");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveHistory([FromBody] TaxCalculationRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Invalid request payload." });
            }

            try
            {
                var result = _taxService.CalculateTax(request);
                var historyEntity = await _historyService.SaveCalculationAsync(result);
                return Json(new { success = true, referenceNumber = historyEntity.ReferenceNumber, id = historyEntity.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save history.");
                return StatusCode(500, new { success = false, message = "Failed to save calculation history." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory(string? search, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var history = await _historyService.GetHistoryAsync(search, fromDate, toDate);
                return Json(new { success = true, data = history });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve history.");
                return StatusCode(500, new { success = false, message = "Failed to retrieve history records." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHistory(int id)
        {
            try
            {
                var success = await _historyService.DeleteAsync(id);
                return Json(new { success });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete history record {Id}", id);
                return StatusCode(500, new { success = false, message = "Could not delete record." });
            }
        }

        [HttpGet]
        public IActionResult TestCases()
        {
            var cases = new List<(string Name, TaxCalculationRequest Request, string Description)>
            {
                (
                    "Case 1: Below Tax Threshold (0% Bracket)",
                    new TaxCalculationRequest { Currency = "KHR", BasicSalary = 1400000m, AdditionalBenefits = 0m, ExchangeRate = 4034m },
                    "Salary of 1,400,000 KHR falls below 1,500,000 KHR. Resulting monthly tax is 0 KHR."
                ),
                (
                    "Case 2: 5% Tax Bracket (1,800,000 KHR)",
                    new TaxCalculationRequest { Currency = "KHR", BasicSalary = 1800000m, AdditionalBenefits = 0m, ExchangeRate = 4034m },
                    "Salary of 1,800,000 KHR: 0 - 1.5M at 0% (0 KHR), 300,000 KHR at 5% = 15,000 KHR tax."
                ),
                (
                    "Case 3: 10% Bracket with USD Input ($1,000 / ~4,034,000 KHR)",
                    new TaxCalculationRequest { Currency = "USD", BasicSalary = 1000m, AdditionalBenefits = 0m, ExchangeRate = 4034m },
                    "USD 1,000 = 4,034,000 KHR: Tier 1 (0), Tier 2 (500k * 5% = 25,000), Tier 3 (2,034,000 * 10% = 203,400). Total tax = 228,400 KHR (~$56.62 USD)."
                ),
                (
                    "Case 4: 15% Bracket with Overtime ($2,500 + $200 benefits)",
                    new TaxCalculationRequest { Currency = "USD", BasicSalary = 2500m, AdditionalBenefits = 200m, ExchangeRate = 4034m },
                    "Gross USD 2,700 = 10,891,800 KHR: Progressive slices across 0%, 5%, 10%, and 15%."
                ),
                (
                    "Case 5: High Earner (20% Top Bracket) (15,000,000 KHR)",
                    new TaxCalculationRequest { Currency = "KHR", BasicSalary = 15000000m, AdditionalBenefits = 0m, ExchangeRate = 4034m },
                    "Tax applies progressively across all 5 tiers. Tax on amount above 12,500,000 KHR is taxed at 20%."
                ),
                (
                    "Case 6: Salary with 2 Dependents Relief ($1,000 with 2 children)",
                    new TaxCalculationRequest { Currency = "USD", BasicSalary = 1000m, AdditionalBenefits = 0m, ExchangeRate = 4034m, DependentsCount = 2 },
                    "Relief of 300,000 KHR (150,000 x 2) reduces taxable base from 4,034,000 KHR down to 3,734,000 KHR."
                )
            };

            var testResults = cases.Select(c => new
            {
                c.Name,
                c.Description,
                Request = c.Request,
                Result = _taxService.CalculateTax(c.Request)
            }).ToList();

            ViewBag.TestResults = testResults;
            return View();
        }

        [HttpGet]
        public IActionResult FivePercent()
        {
            var defaultRequest = new FivePercentCalculationRequest
            {
                Currency = "KHR",
                ExchangeRate = 4034m,
                Year = DateTime.Now.Year,
                DefaultMonthlyBasicSalary = 1638000m,
                DefaultMonthlyOvertime = 1644800m
            };

            var initialResult = _taxService.CalculateFivePercent(defaultRequest);
            ViewBag.InitialResult = initialResult;
            return View(defaultRequest);
        }

        [HttpPost]
        public IActionResult CalculateFivePercent([FromBody] FivePercentCalculationRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Invalid 5% calculation payload." });
            }

            try
            {
                var result = _taxService.CalculateFivePercent(request);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing 5% calculation.");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
