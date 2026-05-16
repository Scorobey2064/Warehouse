using WarehouseData.Models;
using WarehouseData.Services;
using Xunit;

namespace WarehouseData.Tests;

public class InvoiceServiceTests
{
    [Fact]
    public void ConfirmIncomingInvoice_ShouldIncreaseStock()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new InvoiceService(store);
        var product = store.Products.First();
        var warehouse = store.Warehouses.First(x => x.Id == product.WarehouseId);
        var oldStock = product.StockQuantity;

        var invoice = service.Create(warehouse.OrganizationId, warehouse.Id, InvoiceType.Incoming);
        service.AddItem(invoice.Id, product.Article, 7);
        service.Confirm(invoice.Id);

        Assert.Equal(oldStock + 7, product.StockQuantity);
        Assert.True(invoice.IsConfirmed);
    }

    [Fact]
    public void ConfirmOutgoingInvoice_ShouldDecreaseStock()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new InvoiceService(store);
        var product = store.Products.First(x => x.StockQuantity >= 3);
        var warehouse = store.Warehouses.First(x => x.Id == product.WarehouseId);
        var oldStock = product.StockQuantity;

        var invoice = service.Create(warehouse.OrganizationId, warehouse.Id, InvoiceType.Outgoing);
        service.AddItem(invoice.Id, product.Article, 3);
        service.Confirm(invoice.Id);

        Assert.Equal(oldStock - 3, product.StockQuantity);
    }

    [Fact]
    public void ConfirmOutgoingInvoice_ShouldRejectInsufficientStock()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new InvoiceService(store);
        var product = store.Products.First();
        var warehouse = store.Warehouses.First(x => x.Id == product.WarehouseId);

        var invoice = service.Create(warehouse.OrganizationId, warehouse.Id, InvoiceType.Outgoing);
        service.AddItem(invoice.Id, product.Article, product.StockQuantity + 1000);

        Assert.Throws<ValidationException>(() => service.Confirm(invoice.Id));
    }
}
