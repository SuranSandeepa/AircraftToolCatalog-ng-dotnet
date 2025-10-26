using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AeroTool_API.Entity
{
    public class AdminUser
    {
        // Primary Key
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } // Used for login

        // Security Field: Stores the HASHED password (never the plain text password!)
        // JsonIgnore prevents this sensitive data from being accidentally sent in API responses.
        [Required]
        [MaxLength(256)]
        [JsonIgnore]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(30)]
        public string Role { get; set; } = "StockController"; // Define roles for granular access

        // Optional: A display name for audit logs
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
}
