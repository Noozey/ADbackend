namespace Backend.Application.DTOs
{
    public class LowStockNotificationDto
    {
        public int PartID { get; set; }
        public required string Name { get; set; }
        public string? PartNumber { get; set; }
        public int StockQuantity { get; set; }
    }
}
