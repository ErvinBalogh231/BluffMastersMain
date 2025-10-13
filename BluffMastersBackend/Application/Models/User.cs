using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace BluffMasters.Application.Models
{
    public class User
    {
        [Key]
        public string Username { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [Required]
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }
        public int AccountBalance { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
