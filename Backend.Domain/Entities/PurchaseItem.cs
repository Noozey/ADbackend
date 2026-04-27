using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities
{
    public class PurchaseItem
    {
        [Key]
        public int ItemId { get; set; }
        public int PurchaseId { get; set; }
        [ForeignKey("PurchaseId")]
        public PurchaseInvoice? PurchaseInvoice { get; set; }

        public int PartId { get; set; }
        [ForeignKey("PartId")]
        public Part? Part { get; set; }

        public int Quantity { get; set; }
    }
}
