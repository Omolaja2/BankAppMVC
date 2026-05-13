using System.ComponentModel.DataAnnotations;

namespace BankMvcApp.Models
{
    public class BankAccount
    {
        public int Id { get; set; }

        [Required]
        public string AccountName { get; set; }

        public decimal Balance { get; set; }

        // 🔥 LINK USER
        public int UserId { get; set; }
    }
}