namespace Backend.Application.DTOs;

public class CreateSaleInvoiceDto
{
    public string CustomerId { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = "Paid";
    public DateTime? DueDate { get; set; }
    public List<CreateSaleInvoiceItemDto> Items { get; set; } = new();
}

public class CreateCustomerSaleInvoiceDto
{
    public string PaymentStatus { get; set; } = "Paid";
    public DateTime? DueDate { get; set; }
    public List<CreateSaleInvoiceItemDto> Items { get; set; } = new();
}

public class CreateSaleInvoiceItemDto
{
    public int PartId { get; set; }
    public int Quantity { get; set; }
}

public class SaleInvoiceResponseDto
{
    public int InvoiceId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public List<SaleInvoiceItemResponseDto> Items { get; set; } = new();
}

public class PagedSaleInvoiceResponseDto
{
    public List<SaleInvoiceResponseDto> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class UpdateSaleInvoicePaymentStatusDto
{
    public string PaymentStatus { get; set; } = string.Empty;
}

public class SaleInvoiceItemResponseDto
{
    public int ItemId { get; set; }
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPriceAtSale { get; set; }
    public decimal LineTotal => Quantity * UnitPriceAtSale;
}
