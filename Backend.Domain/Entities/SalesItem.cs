using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities
{
    public class SalesItem
    {
        [Key]
        public int ItemId { get; set; }
        public int InvoiceId { get; set; }
        [ForeignKey("InvoiceId")]
        public SalesInvoice? Invoice { get; set; }

        public int PartId { get; set; }
        [ForeignKey("PartId")]
        public Part? Part { get; set; }

        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPriceAtSale { get; set; }
    }
}
