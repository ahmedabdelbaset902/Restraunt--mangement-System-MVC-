using System.ComponentModel.DataAnnotations;

namespace BurgerRestaurantSystem.Models
{
    public class LoginPage
    {
        [Key]
        public int LoginId { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
