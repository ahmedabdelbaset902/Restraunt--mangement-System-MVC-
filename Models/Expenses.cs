using System.ComponentModel.DataAnnotations;

namespace BurgerRestaurantSystem.Models
{
    public class Expenses
    {
        [Key]
        public int ExpenseId { get; set; }

        [Required(ErrorMessage = "اسم المصروف مطلوب")]
        public string ExpenseName { get; set; } = "";

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(1, double.MaxValue, ErrorMessage = "يجب أن يكون المبلغ أكبر من 0")]
        public decimal Amount { get; set; }  // ✅ من int? إلى decimal

        [Required(ErrorMessage = "التاريخ مطلوب")]
        public DateTime Date { get; set; }

        public string? Notes { get; set; }
    }
}
