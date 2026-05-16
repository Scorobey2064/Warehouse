using WarehouseData.Common;

namespace WarehouseData.Models;

public class InvoiceItem : NotifyObject
{
    private string _productArticle = string.Empty;
    private string _productName = string.Empty;
    private int _quantity;
    private decimal _price;

    public string ProductArticle
    {
        get => _productArticle;
        set => SetProperty(ref _productArticle, value);
    }

    public string ProductName
    {
        get => _productName;
        set => SetProperty(ref _productName, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }
}
