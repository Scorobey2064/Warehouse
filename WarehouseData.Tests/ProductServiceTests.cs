using WarehouseData.Services;
using Xunit;

namespace WarehouseData.Tests;

public class ProductServiceTests
{
    [Fact]
    public void Add_ShouldCreateProductOnWarehouse()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new ProductService(store);
        var warehouse = store.Warehouses.First();

        var product = service.Add(new ProductRequest
        {
            Article = "TEST-001",
            Name = "Тестовый товар",
            Unit = "шт.",
            Price = 100,
            CategoryId = store.Categories.First().Id,
            ManufacturerId = store.Manufacturers.First().Id,
            SupplierId = store.Suppliers.First().Id,
            WarehouseId = warehouse.Id,
            DiscountPercent = 10,
            StockQuantity = 5
        });

        Assert.Contains(store.Products, x => x.Article == product.Article);
        Assert.Contains(warehouse.Products, x => x.Article == product.Article);
    }

    [Fact]
    public void Add_ShouldRejectNegativePrice()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new ProductService(store);
        var warehouse = store.Warehouses.First();

        Assert.Throws<ValidationException>(() => service.Add(new ProductRequest
        {
            Article = "TEST-002",
            Name = "Тестовый товар",
            Unit = "шт.",
            Price = -1,
            CategoryId = store.Categories.First().Id,
            ManufacturerId = store.Manufacturers.First().Id,
            SupplierId = store.Suppliers.First().Id,
            WarehouseId = warehouse.Id,
            DiscountPercent = 0,
            StockQuantity = 1
        }));
    }

    [Fact]
    public void Update_ShouldChangeProductFields()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new ProductService(store);
        var product = store.Products.First();

        service.Update(product.Article, new ProductRequest
        {
            Article = product.Article,
            Name = "Новое название",
            Unit = "шт.",
            Price = 500,
            CategoryId = store.Categories.Last().Id,
            ManufacturerId = store.Manufacturers.Last().Id,
            SupplierId = store.Suppliers.Last().Id,
            WarehouseId = product.WarehouseId,
            DiscountPercent = 15,
            StockQuantity = 25
        });

        Assert.Equal("Новое название", product.Name);
        Assert.Equal(25, product.StockQuantity);
        Assert.Equal(15, product.DiscountPercent);
    }

    [Fact]
    public void Delete_ShouldRemoveProduct()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new ProductService(store);
        var product = store.Products.First();

        service.Delete(product.Article);

        Assert.DoesNotContain(store.Products, x => x.Article == product.Article);
    }
}
