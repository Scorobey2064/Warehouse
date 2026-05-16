using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseData.Common;

namespace WarehouseData.Models;

[Table("products")]
public class Product : NotifyObject
{
    private string _article = string.Empty;
    private string _name = string.Empty;
    private string _unit = "шт.";
    private decimal _price;
    private int _categoryId;
    private int _manufacturerId;
    private int _supplierId;
    private int _warehouseId;
    private decimal _discountPercent;
    private int _stockQuantity;
    private string? _description;
    private string? _photoPath;
    private Category? _category;
    private Manufacturer? _manufacturer;
    private Supplier? _supplier;

    [Key]
    [Column("article")]
    public string Article
    {
        get => _article;
        set => SetProperty(ref _article, value);
    }

    [Required]
    [Column("name")]
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    [Required]
    [Column("unit")]
    public string Unit
    {
        get => _unit;
        set => SetProperty(ref _unit, value);
    }

    [Column("price")]
    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    [Column("category_id")]
    public int CategoryId
    {
        get => _categoryId;
        set => SetProperty(ref _categoryId, value);
    }

    [Column("manufacturer_id")]
    public int ManufacturerId
    {
        get => _manufacturerId;
        set => SetProperty(ref _manufacturerId, value);
    }

    [Column("supplier_id")]
    public int SupplierId
    {
        get => _supplierId;
        set => SetProperty(ref _supplierId, value);
    }

    [Column("warehouse_id")]
    public int WarehouseId
    {
        get => _warehouseId;
        set => SetProperty(ref _warehouseId, value);
    }

    [Column("discount_percent")]
    public decimal DiscountPercent
    {
        get => _discountPercent;
        set => SetProperty(ref _discountPercent, value);
    }

    [Column("stock_quantity")]
    public int StockQuantity
    {
        get => _stockQuantity;
        set => SetProperty(ref _stockQuantity, value);
    }

    [Column("description")]
    public string? Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    [Column("photo_path")]
    public string? PhotoPath
    {
        get => _photoPath;
        set => SetProperty(ref _photoPath, value);
    }

    public Category? Category
    {
        get => _category;
        set
        {
            if (SetProperty(ref _category, value))
            {
                OnPropertyChanged(nameof(CategoryName));
            }
        }
    }

    public Manufacturer? Manufacturer
    {
        get => _manufacturer;
        set
        {
            if (SetProperty(ref _manufacturer, value))
            {
                OnPropertyChanged(nameof(ManufacturerName));
            }
        }
    }

    public Supplier? Supplier
    {
        get => _supplier;
        set
        {
            if (SetProperty(ref _supplier, value))
            {
                OnPropertyChanged(nameof(SupplierName));
            }
        }
    }

    public string CategoryName => Category?.Name ?? string.Empty;
    public string ManufacturerName => Manufacturer?.Name ?? string.Empty;
    public string SupplierName => Supplier?.Name ?? string.Empty;

    public decimal PriceWithDiscount => Price * (100 - DiscountPercent) / 100;
}
