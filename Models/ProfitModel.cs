using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BurgerRestaurantSystem.Models
{
    public class ProfitModel
    {
        [Key]
        public int ProfitId { get; set; }

        [Required]
        public string? PeriodType { get; set; } // "شهري" - "ربع سنوي" - "سنوي"


        public string PeriodName { get; set; } = "";

        [Required]
        public DateTime PeriodDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSales { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalExpenses { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSalaries { get; set; }  // 🆕 المرتبات

        [NotMapped]
        public decimal NetProfit => TotalSales - (TotalExpenses + TotalSalaries); // 🧠 الصافي بعد طرح كل شيء
    }
}
