using WarehouseData.Services;
using Xunit;

namespace WarehouseData.Tests;

public class OrganizationServiceTests
{
    [Fact]
    public void Add_ShouldCreateOrganization()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new OrganizationService(store);

        var org = service.Add("Новая компания");

        Assert.Contains(store.Organizations, x => x.Id == org.Id && x.OrgName == "Новая компания");
    }

    [Fact]
    public void Add_ShouldRejectEmptyName()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new OrganizationService(store);

        Assert.Throws<ValidationException>(() => service.Add("   "));
    }

    [Fact]
    public void Delete_ShouldRequireExactConfirmationName()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new OrganizationService(store);
        var org = store.Organizations.First();

        Assert.Throws<ValidationException>(() => service.Delete(org.Id, "wrong"));
        Assert.Contains(store.Organizations, x => x.Id == org.Id);
    }

    [Fact]
    public void Delete_ShouldCascadeWarehouseAndProducts()
    {
        var store = ServiceTestFactory.CreateStore();
        var service = new OrganizationService(store);
        var org = store.Organizations.First();
        var warehouseIds = store.Warehouses.Where(x => x.OrganizationId == org.Id).Select(x => x.Id).ToHashSet();

        service.Delete(org.Id, org.OrgName);

        Assert.DoesNotContain(store.Organizations, x => x.Id == org.Id);
        Assert.DoesNotContain(store.Warehouses, x => warehouseIds.Contains(x.Id));
        Assert.DoesNotContain(store.Products, x => warehouseIds.Contains(x.WarehouseId));
    }
}
