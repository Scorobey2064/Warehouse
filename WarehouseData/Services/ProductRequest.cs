namespace WarehouseData.Services;

public class ProductRequest
{
    public string Article { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = "шт.";
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public int ManufacturerId { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public decimal DiscountPercent { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }
    public string? PhotoPath { get; set; }
}
