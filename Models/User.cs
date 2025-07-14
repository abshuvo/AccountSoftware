using System.ComponentModel.DataAnnotations;

namespace AccountSoftware.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "Admin" or "SalesPerson"
        public string? FullName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
