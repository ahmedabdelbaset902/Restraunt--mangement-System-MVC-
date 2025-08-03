using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace BurgerRestaurantSystem.Models
{
    public class EmployeeModel
    {
        [ValidateNever]
        public int Id { get; set; }

        [Required(ErrorMessage = "please enter employee name")]
        [StringLength(100, ErrorMessage = "name must be less than 100")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "please enter title")]
        [StringLength(80, ErrorMessage = "title must be less than 80")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Please enter salary")]
        [Range(1, int.MaxValue, ErrorMessage = "Salary must be greater than 0")]
        public int? Salary { get; set; }

        [Required(ErrorMessage = "Please enter salary date")]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter phone number")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "Phone number must be valid")]
        public string? PhoneNumber { get; set; }
    }
}
