namespace Backend.Application.DTOs;

public class PurchaseItemRequestDto
{
    public int PartId { get; set; }
    public int Quantity { get; set; }
}

public class CreatePurchaseInvoiceDto
{
    public int VendorId { get; set; }
    public string AdminId { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
    public List<PurchaseItemRequestDto> Items { get; set; } = new();
}

public class UpdatePurchaseInvoiceDto
{
    public int VendorId { get; set; }
    public string AdminId { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
    public List<PurchaseItemRequestDto> Items { get; set; } = new();
}

public class PurchaseItemDto
{
    public int ItemId { get; set; }
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class PurchaseInvoiceDto
{
    public int PurchaseId { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string AdminId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseItemDto> Items { get; set; } = new();
}