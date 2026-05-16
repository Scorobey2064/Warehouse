using System.Globalization;
using WarehouseData.Models;

namespace WarehouseData.Services;

public class ProductService
{
    private readonly DataStore _store;

    public ProductService(DataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Product> GetByWarehouse(int warehouseId)
    {
        EnsureWarehouseExists(warehouseId);
        return _store.Products
            .Where(x => x.WarehouseId == warehouseId)
            .OrderBy(x => x.Name)
            .ToList();
    }

    public Product? GetByArticle(string article)
    {
        return _store.Products.FirstOrDefault(x => string.Equals(x.Article, article, StringComparison.OrdinalIgnoreCase));
    }

    public Product Add(ProductRequest request)
    {
        ValidateRequest(request, isNew: true);

        var product = new Product
        {
            Article = request.Article.Trim(),
            Name = request.Name.Trim(),
            Unit = request.Unit.Trim(),
            Price = request.Price,
            CategoryId = request.CategoryId,
            ManufacturerId = request.ManufacturerId,
            SupplierId = request.SupplierId,
            WarehouseId = request.WarehouseId,
            DiscountPercent = request.DiscountPercent,
            StockQuantity = request.StockQuantity,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            PhotoPath = string.IsNullOrWhiteSpace(request.PhotoPath) ? null : request.PhotoPath.Trim(),
            Category = _store.Categories.First(x => x.Id == request.CategoryId),
            Manufacturer = _store.Manufacturers.First(x => x.Id == request.ManufacturerId),
            Supplier = _store.Suppliers.First(x => x.Id == request.SupplierId)
        };

        _store.Products.Add(product);
        _store.Warehouses.First(x => x.Id == request.WarehouseId).Products.Add(product);
        return product;
    }

    public void Update(string article, ProductRequest request)
    {
        var product = GetByArticle(article) ?? throw new ValidationException("Товар не найден.");
        request.Article = article;
        request.WarehouseId = product.WarehouseId;
        ValidateRequest(request, isNew: false);

        product.Name = request.Name.Trim();
        product.Unit = request.Unit.Trim();
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        product.ManufacturerId = request.ManufacturerId;
        product.SupplierId = request.SupplierId;
        product.DiscountPercent = request.DiscountPercent;
        product.StockQuantity = request.StockQuantity;
        product.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        product.PhotoPath = string.IsNullOrWhiteSpace(request.PhotoPath) ? null : request.PhotoPath.Trim();
        product.Category = _store.Categories.First(x => x.Id == request.CategoryId);
        product.Manufacturer = _store.Manufacturers.First(x => x.Id == request.ManufacturerId);
        product.Supplier = _store.Suppliers.First(x => x.Id == request.SupplierId);
    }

    public void Delete(string article)
    {
        var product = GetByArticle(article) ?? throw new ValidationException("Товар не найден.");
        var warehouse = _store.Warehouses.FirstOrDefault(x => x.Id == product.WarehouseId);
        warehouse?.Products.Remove(product);
        _store.Products.Remove(product);
    }

    public int ImportFromCsv(int warehouseId, string path)
    {
        EnsureWarehouseExists(warehouseId);

        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            throw new ValidationException("CSV-файл не найден.");
        }

        var imported = 0;
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length < 9)
            {
                throw new ValidationException("Некорректный формат CSV. Ожидается минимум 9 колонок.");
            }

            var category = GetOrCreateCategory(parts[4]);
            var manufacturer = GetOrCreateManufacturer(parts[5]);
            var supplier = GetOrCreateSupplier(parts[6]);

            var request = new ProductRequest
            {
                Article = parts[0],
                Name = parts[1],
                Unit = parts[2],
                Price = ParseDecimal(parts[3], "Цена"),
                CategoryId = category.Id,
                ManufacturerId = manufacturer.Id,
                SupplierId = supplier.Id,
                DiscountPercent = ParseDecimal(parts[7], "Скидка"),
                StockQuantity = ParseInt(parts[8], "Остаток"),
                Description = parts.Length > 9 ? parts[9] : null,
                PhotoPath = parts.Length > 10 ? parts[10] : null,
                WarehouseId = warehouseId
            };

            Add(request);
            imported++;
        }

        return imported;
    }

    private void ValidateRequest(ProductRequest request, bool isNew)
    {
        request.Article = ServiceValidation.Required(request.Article, "Артикул");
        request.Name = ServiceValidation.Required(request.Name, "Наименование");
        request.Unit = ServiceValidation.Required(request.Unit, "Единица измерения");
        ServiceValidation.NonNegative(request.Price, "Цена");
        ServiceValidation.Range(request.DiscountPercent, 0, 100, "Скидка %");
        ServiceValidation.NonNegative(request.StockQuantity, "Остаток");
        EnsureWarehouseExists(request.WarehouseId);

        if (isNew && _store.Products.Any(x => string.Equals(x.Article, request.Article, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("Товар с таким артикулом уже существует.");
        }

        if (_store.Categories.All(x => x.Id != request.CategoryId))
        {
            throw new ValidationException("Категория не найдена.");
        }

        if (_store.Manufacturers.All(x => x.Id != request.ManufacturerId))
        {
            throw new ValidationException("Производитель не найден.");
        }

        if (_store.Suppliers.All(x => x.Id != request.SupplierId))
        {
            throw new ValidationException("Поставщик не найден.");
        }
    }

    private void EnsureWarehouseExists(int warehouseId)
    {
        if (_store.Warehouses.All(x => x.Id != warehouseId))
        {
            throw new ValidationException("Выбранный склад не найден.");
        }
    }

    private Category GetOrCreateCategory(string name)
    {
        var cleanName = ServiceValidation.Required(name, "Категория");
        var existing = _store.Categories.FirstOrDefault(x => string.Equals(x.Name, cleanName, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        var category = new Category(_store.Categories.Count == 0 ? 1 : _store.Categories.Max(x => x.Id) + 1, cleanName);
        _store.Categories.Add(category);
        return category;
    }

    private Manufacturer GetOrCreateManufacturer(string name)
    {
        var cleanName = ServiceValidation.Required(name, "Производитель");
        var existing = _store.Manufacturers.FirstOrDefault(x => string.Equals(x.Name, cleanName, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        var manufacturer = new Manufacturer(_store.Manufacturers.Count == 0 ? 1 : _store.Manufacturers.Max(x => x.Id) + 1, cleanName);
        _store.Manufacturers.Add(manufacturer);
        return manufacturer;
    }

    private Supplier GetOrCreateSupplier(string name)
    {
        var cleanName = ServiceValidation.Required(name, "Поставщик");
        var existing = _store.Suppliers.FirstOrDefault(x => string.Equals(x.Name, cleanName, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        var supplier = new Supplier(_store.Suppliers.Count == 0 ? 1 : _store.Suppliers.Max(x => x.Id) + 1, cleanName);
        _store.Suppliers.Add(supplier);
        return supplier;
    }

    private static decimal ParseDecimal(string value, string fieldName)
    {
        if (decimal.TryParse(value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }

        throw new ValidationException($"Поле '{fieldName}' должно быть числом.");
    }

    private static int ParseInt(string value, string fieldName)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }

        throw new ValidationException($"Поле '{fieldName}' должно быть целым числом.");
    }
}
