using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxCalculate.Models
{
    [Table("CalculationHistories")]
    public class CalculationHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? EmployeeName { get; set; }

        [Required]
        [StringLength(10)]
        public string InputCurrency { get; set; } = "KHR";

        [Column(TypeName = "decimal(18,2)")]
        public decimal InputBasicSalary { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InputAdditionalBenefits { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExchangeRate { get; set; }

        public int DependentsCount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossSalaryKHR { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxableSalaryKHR { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlyTaxKHR { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlyTaxUSD { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetSalaryKHR { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetSalaryUSD { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal EffectiveTaxRate { get; set; }

        public DateTime CalculationDate { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? Notes { get; set; }
    }
}
