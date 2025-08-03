using System.ComponentModel.DataAnnotations;

namespace BurgerRestaurantSystem.Models
{
    public class RegisterPage
    {
        [Key]
        public int RegisterId { get; set; }




        [Required]
        public string UserName { get; set; }


        [Required]

        public string Email { get; set; }

        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Invalid phone number format.")]
        public string? Phone { get; set; }

        [Required]
        public string Password { get; set; }

        public string? Country { get; set; }


        public string? Gender { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? ProfilePicture { get; set; }

        public string? Message { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;
    }
}
