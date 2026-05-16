using System.Collections.ObjectModel;
using WarehouseApp.Infrastructure;
using WarehouseApp.Models;
using WarehouseApp.Services;
using WarehouseData.Models;
using WarehouseData.Seed;
using WarehouseData.Services;

namespace WarehouseApp.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly DataStore _store;
    private readonly OrganizationService _organizationService;
    private readonly WarehouseService _warehouseService;
    private readonly ProductService _productService;
    private readonly InvoiceService _invoiceService;
    private readonly IDialogService _dialogService;

    private ObservableCollection<Warehouse> _warehouses = new();
    private ObservableCollection<Product> _products = new();
    private Organization? _selectedOrganization;
    private Warehouse? _selectedWarehouse;
    private Product? _selectedProduct;

    public MainViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
        _store = new DataStore();
        SeedDataService.Fill(_store);

        _organizationService = new OrganizationService(_store);
        _warehouseService = new WarehouseService(_store);
        _productService = new ProductService(_store);
        _invoiceService = new InvoiceService(_store);

        AddOrganizationCommand = new RelayCommand(_ => AddOrganization());
        EditOrganizationCommand = new RelayCommand(_ => EditOrganization(), _ => SelectedOrganization is not null);
        DeleteOrganizationCommand = new RelayCommand(_ => DeleteOrganization(), _ => SelectedOrganization is not null);

        AddWarehouseCommand = new RelayCommand(_ => AddWarehouse(), _ => SelectedOrganization is not null);
        EditWarehouseCommand = new RelayCommand(_ => EditWarehouse(), _ => SelectedWarehouse is not null);
        DeleteWarehouseCommand = new RelayCommand(_ => DeleteWarehouse(), _ => SelectedWarehouse is not null);

        AddProductCommand = new RelayCommand(_ => AddProduct(), _ => SelectedWarehouse is not null);
        EditProductCommand = new RelayCommand(_ => EditProduct(), _ => SelectedProduct is not null);
        DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct is not null);
        ImportProductsCommand = new RelayCommand(_ => ImportProducts(), _ => SelectedWarehouse is not null);
        MoveProductCommand = new RelayCommand(_ => MoveProduct(), _ => SelectedProduct is not null && SelectedWarehouse is not null && SelectedOrganization is not null);

        SelectedOrganization = Organizations.FirstOrDefault();
    }

    public ObservableCollection<Organization> Organizations => _store.Organizations;
    public ObservableCollection<Category> Categories => _store.Categories;
    public ObservableCollection<Manufacturer> Manufacturers => _store.Manufacturers;
    public ObservableCollection<Supplier> Suppliers => _store.Suppliers;

    public ObservableCollection<Warehouse> Warehouses
    {
        get => _warehouses;
        private set => SetProperty(ref _warehouses, value);
    }

    public ObservableCollection<Product> Products
    {
        get => _products;
        private set => SetProperty(ref _products, value);
    }

    public Organization? SelectedOrganization
    {
        get => _selectedOrganization;
        set
        {
            if (SetProperty(ref _selectedOrganization, value))
            {
                RefreshWarehouses();
                OnPropertyChanged(nameof(CurrentContext));
                RaiseCommandStates();
            }
        }
    }

    public Warehouse? SelectedWarehouse
    {
        get => _selectedWarehouse;
        set
        {
            if (SetProperty(ref _selectedWarehouse, value))
            {
                RefreshProducts();
                OnPropertyChanged(nameof(CurrentContext));
                RaiseCommandStates();
            }
        }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public string CurrentContext
    {
        get
        {
            var org = SelectedOrganization?.OrgName ?? "организация не выбрана";
            var wh = SelectedWarehouse?.WhName ?? "склад не выбран";
            return $"Текущий контекст: {org} -> {wh}";
        }
    }

    public RelayCommand AddOrganizationCommand { get; }
    public RelayCommand EditOrganizationCommand { get; }
    public RelayCommand DeleteOrganizationCommand { get; }
    public RelayCommand AddWarehouseCommand { get; }
    public RelayCommand EditWarehouseCommand { get; }
    public RelayCommand DeleteWarehouseCommand { get; }
    public RelayCommand AddProductCommand { get; }
    public RelayCommand EditProductCommand { get; }
    public RelayCommand DeleteProductCommand { get; }
    public RelayCommand ImportProductsCommand { get; }
    public RelayCommand MoveProductCommand { get; }

    private void AddOrganization()
    {
        ExecuteSafe(() =>
        {
            var name = _dialogService.ShowOrganizationDialog("Новая организация", null);
            if (name is null)
            {
                return;
            }

            var org = _organizationService.Add(name);
            SelectedOrganization = org;
        });
    }

    private void EditOrganization()
    {
        if (SelectedOrganization is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var name = _dialogService.ShowOrganizationDialog("Изменить организацию", SelectedOrganization.OrgName);
            if (name is null)
            {
                return;
            }

            _organizationService.Update(SelectedOrganization.Id, name);
            OnPropertyChanged(nameof(CurrentContext));
        });
    }

    private void DeleteOrganization()
    {
        if (SelectedOrganization is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var selected = SelectedOrganization;
            var confirmation = _dialogService.ShowDeleteConfirmation(selected.OrgName);
            if (confirmation is null)
            {
                return;
            }

            _organizationService.Delete(selected.Id, confirmation);
            SelectedOrganization = Organizations.FirstOrDefault();
        });
    }

    private void AddWarehouse()
    {
        if (SelectedOrganization is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var model = _dialogService.ShowWarehouseDialog("Новый склад", new WarehouseEditModel());
            if (model is null)
            {
                return;
            }

            var warehouse = _warehouseService.Add(SelectedOrganization.Id, model.Name, model.Address);
            RefreshWarehouses();
            SelectedWarehouse = Warehouses.FirstOrDefault(x => x.Id == warehouse.Id);
        });
    }

    private void EditWarehouse()
    {
        if (SelectedWarehouse is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var model = new WarehouseEditModel
            {
                Name = SelectedWarehouse.WhName,
                Address = SelectedWarehouse.WhAddress
            };

            var result = _dialogService.ShowWarehouseDialog("Изменить склад", model);
            if (result is null)
            {
                return;
            }

            _warehouseService.Update(SelectedWarehouse.Id, result.Name, result.Address);
            RefreshWarehouses(SelectedWarehouse.Id);
            OnPropertyChanged(nameof(CurrentContext));
        });
    }

    private void DeleteWarehouse()
    {
        if (SelectedWarehouse is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var warehouse = SelectedWarehouse;
            if (!_dialogService.Confirm("Удаление склада", $"Удалить склад '{warehouse.WhName}' и все его товары?"))
            {
                return;
            }

            _warehouseService.Delete(warehouse.Id);
            RefreshWarehouses();
        });
    }

    private void AddProduct()
    {
        if (SelectedWarehouse is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var model = new ProductEditModel
            {
                IsArticleEditable = true,
                CategoryId = Categories.FirstOrDefault()?.Id ?? 0,
                ManufacturerId = Manufacturers.FirstOrDefault()?.Id ?? 0,
                SupplierId = Suppliers.FirstOrDefault()?.Id ?? 0
            };

            var result = _dialogService.ShowProductDialog("Новый товар", model, Categories, Manufacturers, Suppliers);
            if (result is null)
            {
                return;
            }

            var product = _productService.Add(ToRequest(result, SelectedWarehouse.Id));
            RefreshProducts();
            SelectedProduct = Products.FirstOrDefault(x => x.Article == product.Article);
        });
    }

    private void EditProduct()
    {
        if (SelectedProduct is null || SelectedWarehouse is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var model = new ProductEditModel
            {
                IsArticleEditable = false,
                Article = SelectedProduct.Article,
                Name = SelectedProduct.Name,
                Unit = SelectedProduct.Unit,
                Price = SelectedProduct.Price,
                CategoryId = SelectedProduct.CategoryId,
                ManufacturerId = SelectedProduct.ManufacturerId,
                SupplierId = SelectedProduct.SupplierId,
                DiscountPercent = SelectedProduct.DiscountPercent,
                StockQuantity = SelectedProduct.StockQuantity,
                Description = SelectedProduct.Description,
                PhotoPath = SelectedProduct.PhotoPath
            };

            var result = _dialogService.ShowProductDialog("Изменить товар", model, Categories, Manufacturers, Suppliers);
            if (result is null)
            {
                return;
            }

            _productService.Update(SelectedProduct.Article, ToRequest(result, SelectedWarehouse.Id));
            RefreshProducts(SelectedProduct.Article);
        });
    }

    private void DeleteProduct()
    {
        if (SelectedProduct is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var product = SelectedProduct;
            if (!_dialogService.Confirm("Удаление товара", $"Удалить товар '{product.Name}'?"))
            {
                return;
            }

            _productService.Delete(product.Article);
            RefreshProducts();
        });
    }

    private void ImportProducts()
    {
        if (SelectedWarehouse is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var path = _dialogService.OpenCsvFile();
            if (path is null)
            {
                return;
            }

            var count = _productService.ImportFromCsv(SelectedWarehouse.Id, path);
            RefreshProducts();
            _dialogService.ShowInfo($"Импортировано товаров: {count}.");
        });
    }

    private void MoveProduct()
    {
        if (SelectedProduct is null || SelectedWarehouse is null || SelectedOrganization is null)
        {
            return;
        }

        ExecuteSafe(() =>
        {
            var model = _dialogService.ShowMovementDialog("Накладная движения товара", new MovementEditModel());
            if (model is null)
            {
                return;
            }

            var invoice = _invoiceService.Create(SelectedOrganization.Id, SelectedWarehouse.Id, model.Type);
            _invoiceService.AddItem(invoice.Id, SelectedProduct.Article, model.Quantity);
            _invoiceService.Confirm(invoice.Id);
            RefreshProducts(SelectedProduct.Article);
        });
    }

    private ProductRequest ToRequest(ProductEditModel model, int warehouseId)
    {
        return new ProductRequest
        {
            Article = model.Article,
            Name = model.Name,
            Unit = model.Unit,
            Price = model.Price,
            CategoryId = model.CategoryId,
            ManufacturerId = model.ManufacturerId,
            SupplierId = model.SupplierId,
            WarehouseId = warehouseId,
            DiscountPercent = model.DiscountPercent,
            StockQuantity = model.StockQuantity,
            Description = model.Description,
            PhotoPath = model.PhotoPath
        };
    }

    private void RefreshWarehouses(int? preferredWarehouseId = null)
    {
        if (SelectedOrganization is null)
        {
            Warehouses = new ObservableCollection<Warehouse>();
            SelectedWarehouse = null;
            return;
        }

        Warehouses = new ObservableCollection<Warehouse>(_warehouseService.GetByOrganization(SelectedOrganization.Id));
        SelectedWarehouse = preferredWarehouseId.HasValue
            ? Warehouses.FirstOrDefault(x => x.Id == preferredWarehouseId.Value) ?? Warehouses.FirstOrDefault()
            : Warehouses.FirstOrDefault();
    }

    private void RefreshProducts(string? preferredArticle = null)
    {
        if (SelectedWarehouse is null)
        {
            Products = new ObservableCollection<Product>();
            SelectedProduct = null;
            return;
        }

        Products = new ObservableCollection<Product>(_productService.GetByWarehouse(SelectedWarehouse.Id));
        SelectedProduct = !string.IsNullOrWhiteSpace(preferredArticle)
            ? Products.FirstOrDefault(x => x.Article == preferredArticle) ?? Products.FirstOrDefault()
            : Products.FirstOrDefault();
    }

    private void ExecuteSafe(Action action)
    {
        try
        {
            action();
        }
        catch (WarehouseData.Services.ValidationException ex)
        {
            _dialogService.ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Непредвиденная ошибка: {ex.Message}");
        }
    }

    private void RaiseCommandStates()
    {
        EditOrganizationCommand.RaiseCanExecuteChanged();
        DeleteOrganizationCommand.RaiseCanExecuteChanged();
        AddWarehouseCommand.RaiseCanExecuteChanged();
        EditWarehouseCommand.RaiseCanExecuteChanged();
        DeleteWarehouseCommand.RaiseCanExecuteChanged();
        AddProductCommand.RaiseCanExecuteChanged();
        EditProductCommand.RaiseCanExecuteChanged();
        DeleteProductCommand.RaiseCanExecuteChanged();
        ImportProductsCommand.RaiseCanExecuteChanged();
        MoveProductCommand.RaiseCanExecuteChanged();
    }
}
