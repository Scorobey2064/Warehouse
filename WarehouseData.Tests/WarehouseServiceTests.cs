using WarehouseData.Services;
using Xunit;

namespace WarehouseData.Tests;

public class WarehouseServiceTests
{
    [Fact]
    public void Add_ShouldAttachWarehouseToOrganization()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new WarehouseService(store);
        var org = store.Organizations.First();

        var warehouse = service.Add(org.Id, "Новый склад", "Москва");

        Assert.Contains(store.Warehouses, x => x.Id == warehouse.Id);
        Assert.Contains(org.Warehouses, x => x.Id == warehouse.Id);
    }

    [Fact]
    public void Add_ShouldRejectDuplicateWarehouseNameInsideOneOrganization()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new WarehouseService(store);
        var warehouse = store.Warehouses.First();

        Assert.Throws<ValidationException>(() => service.Add(warehouse.OrganizationId, warehouse.WhName, "Адрес"));
    }

    [Fact]
    public void Delete_ShouldRemoveWarehouseProducts()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new WarehouseService(store);
        var warehouse = store.Warehouses.First();

        service.Delete(warehouse.Id);

        Assert.DoesNotContain(store.Warehouses, x => x.Id == warehouse.Id);
        Assert.DoesNotContain(store.Products, x => x.WarehouseId == warehouse.Id);
    }
}
