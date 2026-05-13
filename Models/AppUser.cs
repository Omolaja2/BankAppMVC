using System.ComponentModel.DataAnnotations;

namespace BankMvcApp.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}