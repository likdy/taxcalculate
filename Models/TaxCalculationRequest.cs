using System.ComponentModel.DataAnnotations;

namespace TaxCalculate.Models
{
    public class TaxCalculationRequest
    {
        [Display(Name = "Employee Name / ឈ្មោះបុគ្គលិក")]
        [StringLength(100, ErrorMessage = "Employee name cannot exceed 100 characters.")]
        public string? EmployeeName { get; set; }

        [Display(Name = "Currency / រូបិយប័ណ្ណ")]
        [Required(ErrorMessage = "Please select a currency.")]
        public string Currency { get; set; } = "KHR"; // "KHR" or "USD"

        [Display(Name = "Basic Monthly Salary / ប្រាក់បៀវត្សមូលដ្ឋាន")]
        [Required(ErrorMessage = "Basic monthly salary is required.")]
        [Range(0, 1000000000, ErrorMessage = "Salary must be greater than or equal to 0.")]
        public decimal BasicSalary { get; set; }

        [Display(Name = "Additional Benefits / Allowances / ប្រាក់បន្ថែម")]
        [Range(0, 1000000000, ErrorMessage = "Benefits must be greater than or equal to 0.")]
        public decimal AdditionalBenefits { get; set; } = 0;

        [Display(Name = "Exchange Rate (KHR/USD) / អត្រាប្តូរប្រាក់")]
        [Required(ErrorMessage = "Exchange rate is required.")]
        [Range(1, 100000, ErrorMessage = "Exchange rate must be a positive number.")]
        public decimal ExchangeRate { get; set; } = 4034m;

        [Display(Name = "Dependents Count / ចំនួនបន្ទុកក្នុងបន្ទុក (កូន/សហព័ទ្ធ)")]
        [Range(0, 20, ErrorMessage = "Dependents count must be between 0 and 20.")]
        public int DependentsCount { get; set; } = 0;

        [Display(Name = "Custom Tax Exemption / Deduction / ប្រាក់កាត់បន្ថយបន្ថែម")]
        [Range(0, 1000000000, ErrorMessage = "Deduction must be greater than or equal to 0.")]
        public decimal CustomDeduction { get; set; } = 0;

        [Display(Name = "Notes / កំណត់ចំណាំ")]
        [StringLength(250, ErrorMessage = "Notes cannot exceed 250 characters.")]
        public string? Notes { get; set; }
    }
}
