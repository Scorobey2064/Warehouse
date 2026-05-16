using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Models;
using WarehouseData.Models;

namespace WarehouseApp.Dialogs;

public partial class MovementDialog : Window
{
    public MovementEditModel Model { get; }

    public MovementDialog(string title, MovementEditModel model)
    {
        InitializeComponent();
        Title = title;
        Model = model;
        TypeBox.SelectedIndex = model.Type == InvoiceType.Incoming ? 0 : 1;
        QuantityBox.Text = model.Quantity.ToString();
        QuantityBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(QuantityBox.Text.Trim(), out var quantity) || quantity <= 0)
        {
            ErrorText.Text = "Количество должно быть целым числом больше нуля.";
            return;
        }

        var selected = TypeBox.SelectedItem as ComboBoxItem;
        Model.Type = selected?.Tag?.ToString() == "Outgoing" ? InvoiceType.Outgoing : InvoiceType.Incoming;
        Model.Quantity = quantity;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
