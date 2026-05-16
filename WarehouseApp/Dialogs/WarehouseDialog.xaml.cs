using System.Windows;
using WarehouseApp.Models;

namespace WarehouseApp.Dialogs;

public partial class WarehouseDialog : Window
{
    public WarehouseEditModel Model { get; }

    public WarehouseDialog(string title, WarehouseEditModel model)
    {
        InitializeComponent();
        Title = title;
        Model = model;
        NameBox.Text = model.Name;
        AddressBox.Text = model.Address;
        NameBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ErrorText.Text = "Введите наименование склада.";
            return;
        }

        Model.Name = NameBox.Text.Trim();
        Model.Address = AddressBox.Text.Trim();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
