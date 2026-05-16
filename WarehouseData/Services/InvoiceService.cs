using WarehouseData.Models;

namespace WarehouseData.Services;

public class InvoiceService
{
    private readonly DataStore _store;

    public InvoiceService(DataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Invoice> GetByWarehouse(int warehouseId)
    {
        return _store.Invoices
            .Where(x => x.WarehouseId == warehouseId)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
    }

    public Invoice Create(int organizationId, int warehouseId, InvoiceType type, string? number = null)
    {
        if (_store.Organizations.All(x => x.Id != organizationId))
        {
            throw new ValidationException("Организация не найдена.");
        }

        if (_store.Warehouses.All(x => x.Id != warehouseId || x.OrganizationId != organizationId))
        {
            throw new ValidationException("Склад не найден или не относится к выбранной организации.");
        }

        var invoice = new Invoice
        {
            Id = NextId(),
            Number = string.IsNullOrWhiteSpace(number) ? BuildNumber(type) : number.Trim(),
            Type = type,
            OrganizationId = organizationId,
            WarehouseId = warehouseId,
            CreatedAt = DateTime.Now
        };

        _store.Invoices.Add(invoice);
        return invoice;
    }

    public void AddItem(int invoiceId, string productArticle, int quantity)
    {
        ServiceValidation.Positive(quantity, "Количество");
        var invoice = Find(invoiceId);

        if (invoice.IsConfirmed)
        {
            throw new ValidationException("Нельзя изменить уже подтвержденную накладную.");
        }

        var product = _store.Products.FirstOrDefault(x => string.Equals(x.Article, productArticle, StringComparison.OrdinalIgnoreCase) && x.WarehouseId == invoice.WarehouseId)
            ?? throw new ValidationException("Товар не найден на выбранном складе.");

        var existing = invoice.Items.FirstOrDefault(x => string.Equals(x.ProductArticle, productArticle, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            existing.Quantity += quantity;
            return;
        }

        invoice.Items.Add(new InvoiceItem
        {
            ProductArticle = product.Article,
            ProductName = product.Name,
            Quantity = quantity,
            Price = product.Price
        });
    }

    public void Confirm(int invoiceId)
    {
        var invoice = Find(invoiceId);

        if (invoice.IsConfirmed)
        {
            return;
        }

        if (invoice.Items.Count == 0)
        {
            throw new ValidationException("В накладной нет товаров.");
        }

        foreach (var item in invoice.Items)
        {
            var product = _store.Products.FirstOrDefault(x => string.Equals(x.Article, item.ProductArticle, StringComparison.OrdinalIgnoreCase) && x.WarehouseId == invoice.WarehouseId)
                ?? throw new ValidationException($"Товар '{item.ProductName}' не найден на складе.");

            if (invoice.Type == InvoiceType.Incoming)
            {
                product.StockQuantity += item.Quantity;
            }
            else
            {
                if (product.StockQuantity < item.Quantity)
                {
                    throw new ValidationException($"Недостаточно товара '{product.Name}' на складе. Остаток: {product.StockQuantity}.");
                }

                product.StockQuantity -= item.Quantity;
            }
        }

        invoice.IsConfirmed = true;
    }

    public void Delete(int invoiceId)
    {
        var invoice = Find(invoiceId);
        if (invoice.IsConfirmed)
        {
            throw new ValidationException("Нельзя удалить подтвержденную накладную.");
        }

        _store.Invoices.Remove(invoice);
    }

    private Invoice Find(int invoiceId)
    {
        return _store.Invoices.FirstOrDefault(x => x.Id == invoiceId)
            ?? throw new ValidationException("Накладная не найдена.");
    }

    private int NextId()
    {
        return _store.Invoices.Count == 0 ? 1 : _store.Invoices.Max(x => x.Id) + 1;
    }

    private string BuildNumber(InvoiceType type)
    {
        var prefix = type == InvoiceType.Incoming ? "IN" : "OUT";
        return $"{prefix}-{DateTime.Now:yyyyMMdd}-{NextId():000}";
    }
}
