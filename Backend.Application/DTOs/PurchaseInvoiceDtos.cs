namespace Backend.Application.DTOs;

public class CreatePurchaseInvoiceDto
{
    public int VendorId { get; set; }
    public List<PurchaseItemInputDto> Items { get; set; } = new();
}

public class PurchaseItemInputDto
{
    public int PartId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PurchaseInvoiceResultDto
{
    public int PurchaseInvoiceId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseInvoiceItemResultDto> Items { get; set; } = new();
}

public class PurchaseInvoiceItemResultDto
{
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}