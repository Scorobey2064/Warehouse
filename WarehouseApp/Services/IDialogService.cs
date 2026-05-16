using WarehouseApp.Models;
using WarehouseData.Models;

namespace WarehouseApp.Services;

public interface IDialogService
{
    string? ShowOrganizationDialog(string title, string? currentName);
    WarehouseEditModel? ShowWarehouseDialog(string title, WarehouseEditModel model);
    ProductEditModel? ShowProductDialog(
        string title,
        ProductEditModel model,
        IEnumerable<Category> categories,
        IEnumerable<Manufacturer> manufacturers,
        IEnumerable<Supplier> suppliers);
    string? ShowDeleteConfirmation(string objectName);
    MovementEditModel? ShowMovementDialog(string title, MovementEditModel model);
    string? OpenCsvFile();
    bool Confirm(string title, string message);
    void ShowInfo(string message);
    void ShowError(string message);
}
