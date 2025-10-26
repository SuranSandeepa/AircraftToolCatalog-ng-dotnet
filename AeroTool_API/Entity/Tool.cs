using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AeroTool_API.Entity
{
    public class Tool
    {
        // Primary Key
        [Key]
        public int Id { get; set; }

        // Standard Identifier
        [Required]
        [MaxLength(50)]
        public string SKU { get; set; } // Stock Keeping Unit / Part Number

        // Technician View Fields
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        // Inventory & Pricing
        [Required]
        public int QuantityInStock { get; set; }

        // Use Column(TypeName="money") for better precision in SQL Server
        [Required]
        [Column(TypeName = "money")]
        public decimal UnitPrice { get; set; }

        // Admin Utility Fields (Metadata)
        [MaxLength(100)]
        public string? Location { get; set; } // Optional location like "Tool Crib A"

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string? LastUpdatedBy { get; set; }
    }
}
