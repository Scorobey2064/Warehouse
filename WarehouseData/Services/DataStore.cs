using System.Collections.ObjectModel;
using WarehouseData.Models;

namespace WarehouseData.Services;

public class DataStore
{
    public ObservableCollection<Organization> Organizations { get; } = new();
    public ObservableCollection<Warehouse> Warehouses { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Manufacturer> Manufacturers { get; } = new();
    public ObservableCollection<Supplier> Suppliers { get; } = new();
    public ObservableCollection<Invoice> Invoices { get; } = new();
}
