using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class PurchaseInvoiceItem
{
    [Key]
    public int PurchaseInvoiceItemId { get; set; }
    public int PurchaseInvoiceId { get; set; }
    [ForeignKey("PurchaseInvoiceId")]
    public PurchaseInvoice? PurchaseInvoice { get; set; }
    public int PartId { get; set; }
    [ForeignKey("PartId")]
    public Part? Part { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}