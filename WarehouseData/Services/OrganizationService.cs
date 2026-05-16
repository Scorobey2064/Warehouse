using WarehouseData.Models;

namespace WarehouseData.Services;

public class OrganizationService
{
    private readonly DataStore _store;

    public OrganizationService(DataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Organization> GetAll()
    {
        return _store.Organizations.OrderBy(x => x.OrgName).ToList();
    }

    public Organization? GetById(int id)
    {
        return _store.Organizations.FirstOrDefault(x => x.Id == id);
    }

    public Organization Add(string name)
    {
        var cleanName = ServiceValidation.Required(name, "Наименование компании");

        if (_store.Organizations.Any(x => string.Equals(x.OrgName, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("Организация с таким названием уже существует.");
        }

        var org = new Organization(NextId(), cleanName);
        _store.Organizations.Add(org);
        return org;
    }

    public void Update(int id, string name)
    {
        var cleanName = ServiceValidation.Required(name, "Наименование компании");
        var org = GetById(id) ?? throw new ValidationException("Организация не найдена.");

        if (_store.Organizations.Any(x => x.Id != id && string.Equals(x.OrgName, cleanName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException("Организация с таким названием уже существует.");
        }

        org.OrgName = cleanName;
    }

    public void Delete(int id, string confirmationName)
    {
        var org = GetById(id) ?? throw new ValidationException("Организация не найдена.");

        if (!string.Equals(org.OrgName, confirmationName?.Trim(), StringComparison.Ordinal))
        {
            throw new ValidationException("Название организации введено неверно. Удаление отменено.");
        }

        var warehouseIds = _store.Warehouses
            .Where(x => x.OrganizationId == id)
            .Select(x => x.Id)
            .ToHashSet();

        foreach (var invoice in _store.Invoices.Where(x => x.OrganizationId == id).ToList())
        {
            _store.Invoices.Remove(invoice);
        }

        foreach (var product in _store.Products.Where(x => warehouseIds.Contains(x.WarehouseId)).ToList())
        {
            _store.Products.Remove(product);
        }

        foreach (var warehouse in _store.Warehouses.Where(x => x.OrganizationId == id).ToList())
        {
            _store.Warehouses.Remove(warehouse);
        }

        _store.Organizations.Remove(org);
    }

    private int NextId()
    {
        return _store.Organizations.Count == 0 ? 1 : _store.Organizations.Max(x => x.Id) + 1;
    }
}
