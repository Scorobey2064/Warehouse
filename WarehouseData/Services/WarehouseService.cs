using WarehouseData.Models;

namespace WarehouseData.Services;

public class WarehouseService
{
    private readonly DataStore _store;

    public WarehouseService(DataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Warehouse> GetByOrganization(int organizationId)
    {
        EnsureOrganizationExists(organizationId);
        return _store.Warehouses
            .Where(x => x.OrganizationId == organizationId)
            .OrderBy(x => x.WhName)
            .ToList();
    }

    public Warehouse? GetById(int id)
    {
        return _store.Warehouses.FirstOrDefault(x => x.Id == id);
    }

    public Warehouse Add(int organizationId, string name, string address)
    {
        EnsureOrganizationExists(organizationId);
        var cleanName = ServiceValidation.Required(name, "Наименование склада");
        var cleanAddress = address?.Trim() ?? string.Empty;

        if (_store.Warehouses.Any(x => x.OrganizationId == organizationId && string.Equals(x.WhName, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("У выбранной организации уже есть склад с таким названием.");
        }

        var warehouse = new Warehouse(NextId(), cleanName, cleanAddress, organizationId)
        {
            Organization = _store.Organizations.First(x => x.Id == organizationId)
        };

        _store.Warehouses.Add(warehouse);
        warehouse.Organization?.Warehouses.Add(warehouse);
        return warehouse;
    }

    public void Update(int id, string name, string address)
    {
        var warehouse = GetById(id) ?? throw new ValidationException("Склад не найден.");
        var cleanName = ServiceValidation.Required(name, "Наименование склада");
        var cleanAddress = address?.Trim() ?? string.Empty;

        if (_store.Warehouses.Any(x => x.Id != id && x.OrganizationId == warehouse.OrganizationId && string.Equals(x.WhName, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("У выбранной организации уже есть склад с таким названием.");
        }

        warehouse.WhName = cleanName;
        warehouse.WhAddress = cleanAddress;
    }

    public void Delete(int id)
    {
        var warehouse = GetById(id) ?? throw new ValidationException("Склад не найден.");

        foreach (var invoice in _store.Invoices.Where(x => x.WarehouseId == id).ToList())
        {
            _store.Invoices.Remove(invoice);
        }

        foreach (var product in _store.Products.Where(x => x.WarehouseId == id).ToList())
        {
            _store.Products.Remove(product);
        }

        warehouse.Organization?.Warehouses.Remove(warehouse);
        _store.Warehouses.Remove(warehouse);
    }

    private void EnsureOrganizationExists(int organizationId)
    {
        if (_store.Organizations.All(x => x.Id != organizationId))
        {
            throw new ValidationException("Выбранная организация не найдена.");
        }
    }

    private int NextId()
    {
        return _store.Warehouses.Count == 0 ? 1 : _store.Warehouses.Max(x => x.Id) + 1;
    }
}
