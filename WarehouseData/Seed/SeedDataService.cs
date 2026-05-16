using WarehouseData.Models;
using WarehouseData.Services;

namespace WarehouseData.Seed;

public static class SeedDataService
{
    public static void Fill(DataStore store)
    {
        if (store.Organizations.Count > 0)
        {
            return;
        }

        var categories = new[]
        {
            new Category(1, "Электроника"),
            new Category(2, "Канцелярия"),
            new Category(3, "Хозяйственные товары")
        };

        foreach (var category in categories)
        {
            store.Categories.Add(category);
        }

        var manufacturers = new[]
        {
            new Manufacturer(1, "Samsung"),
            new Manufacturer(2, "Xiaomi"),
            new Manufacturer(3, "Комус")
        };

        foreach (var manufacturer in manufacturers)
        {
            store.Manufacturers.Add(manufacturer);
        }

        var suppliers = new[]
        {
            new Supplier(1, "ООО ТехПоставка"),
            new Supplier(2, "ООО Офис-Снаб"),
            new Supplier(3, "ИП Орлов")
        };

        foreach (var supplier in suppliers)
        {
            store.Suppliers.Add(supplier);
        }

        var org1 = new Organization(1, "Рога и копыта, ООО");
        var org2 = new Organization(2, "Пупкин и сыновья, ООО");
        store.Organizations.Add(org1);
        store.Organizations.Add(org2);

        var wh1 = new Warehouse(1, "Склад Рогов и Копыт №1", "Москва, Складочная ул., 1", org1.Id) { Organization = org1 };
        var wh2 = new Warehouse(2, "Склад Рогов и Копыт №2", "Москва, Складочная ул., 2", org1.Id) { Organization = org1 };
        var wh3 = new Warehouse(3, "Основной склад", "Санкт-Петербург, Невский пр., 10", org2.Id) { Organization = org2 };
        store.Warehouses.Add(wh1);
        store.Warehouses.Add(wh2);
        store.Warehouses.Add(wh3);
        org1.Warehouses.Add(wh1);
        org1.Warehouses.Add(wh2);
        org2.Warehouses.Add(wh3);

        AddProduct(store, wh1.Id, "EL-001", "Монитор 24 дюйма", "шт.", 12990m, 1, 1, 1, 5m, 14);
        AddProduct(store, wh1.Id, "EL-002", "Беспроводная мышь", "шт.", 890m, 1, 2, 1, 0m, 80);
        AddProduct(store, wh2.Id, "OF-001", "Бумага А4", "уп.", 420m, 2, 3, 2, 3m, 210);
        AddProduct(store, wh3.Id, "HZ-001", "Перчатки рабочие", "пара", 95m, 3, 3, 3, 0m, 320);
    }

    private static void AddProduct(
        DataStore store,
        int warehouseId,
        string article,
        string name,
        string unit,
        decimal price,
        int categoryId,
        int manufacturerId,
        int supplierId,
        decimal discount,
        int stock)
    {
        var product = new Product
        {
            Article = article,
            Name = name,
            Unit = unit,
            Price = price,
            CategoryId = categoryId,
            ManufacturerId = manufacturerId,
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            DiscountPercent = discount,
            StockQuantity = stock,
            Category = store.Categories.First(x => x.Id == categoryId),
            Manufacturer = store.Manufacturers.First(x => x.Id == manufacturerId),
            Supplier = store.Suppliers.First(x => x.Id == supplierId)
        };

        store.Products.Add(product);
        store.Warehouses.First(x => x.Id == warehouseId).Products.Add(product);
    }
}
