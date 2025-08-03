using System.ComponentModel.DataAnnotations;

namespace BurgerRestaurantSystem.Models
{
    public class SaleModel
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "إجمالي المبيعات")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "اسم الكاشير")]
        public string CashierName { get; set; }

        [Display(Name = "عدد الطلبات")]
        public int NumberOfOrders { get; set; }

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
        public decimal TotalPrice { get; internal set; }
    }
}
