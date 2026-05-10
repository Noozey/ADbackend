using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities
{
    public class PurchaseInvoice
    {
        [Key]
        public int PurchaseId { get; set; }
        public int VendorId { get; set; }
        [ForeignKey("VendorId")]
        public Vendor? Vendor { get; set; }

        public string AdminId { get; set; } = string.Empty;
        [ForeignKey("AdminId")]
        public User? Admin { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
    }
}
