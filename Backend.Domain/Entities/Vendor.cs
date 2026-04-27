using System.ComponentModel.DataAnnotations;

namespace Backend.Domain.Entities
{
    public class Vendor
    {
        [Key]
        public int VendorId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? ContactEmail { get; set; }
    }
}
