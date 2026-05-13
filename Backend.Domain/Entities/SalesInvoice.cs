using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class SalesInvoice
{
    [Key]
    public int InvoiceId { get; set; }

    // Customer is the non-Identity entity (person buying parts)
    public int CustomerId { get; set; }
    [ForeignKey("CustomerId")]
    public Customer? Customer { get; set; }

    // Staff is the Identity user who processed the sale
    public string StaffId { get; set; } = string.Empty;
    [ForeignKey("StaffId")]
    public User? Staff { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    // Paid, Pending, Overdue — needed for F9 pending credit reports
    public string PaymentStatus { get; set; } = "Paid";

    // Navigation property
    public ICollection<SalesItem> Items { get; set; } = new List<SalesItem>();
    public class SalesInvoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public required string CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public User? Customer { get; set; }

        public required string StaffId { get; set; }

        [ForeignKey("StaffId")]
        public User? Staff { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public DateTime DueDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string PaymentStatus { get; set; } = "Paid";
    }
}
