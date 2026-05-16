using Microsoft.Win32;
using System.Windows;
using WarehouseApp.Dialogs;
using WarehouseApp.Models;
using WarehouseData.Models;

namespace WarehouseApp.Services;

public class DialogService : IDialogService
{
    public string? ShowOrganizationDialog(string title, string? currentName)
    {
        var dialog = new InputDialog(title, "Наименование компании", currentName)
        {
            Owner = Application.Current.MainWindow
        };

        return dialog.ShowDialog() == true ? dialog.Value : null;
    }

    public WarehouseEditModel? ShowWarehouseDialog(string title, WarehouseEditModel model)
    {
        var dialog = new WarehouseDialog(title, model)
        {
            Owner = Application.Current.MainWindow
        };

        return dialog.ShowDialog() == true ? dialog.Model : null;
    }

    public ProductEditModel? ShowProductDialog(
        string title,
        ProductEditModel model,
        IEnumerable<Category> categories,
        IEnumerable<Manufacturer> manufacturers,
        IEnumerable<Supplier> suppliers)
    {
        var dialog = new ProductDialog(title, model, categories, manufacturers, suppliers)
        {
            Owner = Application.Current.MainWindow
        };

        return dialog.ShowDialog() == true ? dialog.Model : null;
    }

    public string? ShowDeleteConfirmation(string objectName)
    {
        var dialog = new DeleteConfirmDialog(objectName)
        {
            Owner = Application.Current.MainWindow
        };

        return dialog.ShowDialog() == true ? dialog.ConfirmationText : null;
    }

    public MovementEditModel? ShowMovementDialog(string title, MovementEditModel model)
    {
        var dialog = new MovementDialog(title, model)
        {
            Owner = Application.Current.MainWindow
        };

        return dialog.ShowDialog() == true ? dialog.Model : null;
    }

    public string? OpenCsvFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Импорт товаров из CSV",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public bool Confirm(string title, string message)
    {
        return MessageBox.Show(Application.Current.MainWindow, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    public void ShowInfo(string message)
    {
        MessageBox.Show(Application.Current.MainWindow, message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ShowError(string message)
    {
        MessageBox.Show(Application.Current.MainWindow, message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
