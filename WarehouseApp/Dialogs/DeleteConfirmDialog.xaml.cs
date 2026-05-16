using System.Windows;

namespace WarehouseApp.Dialogs;

public partial class DeleteConfirmDialog : Window
{
    private readonly string _objectName;
    public string ConfirmationText => ValueBox.Text.Trim();

    public DeleteConfirmDialog(string objectName)
    {
        InitializeComponent();
        _objectName = objectName;
        ObjectNameText.Text = objectName;
        ValueBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (ValueBox.Text.Trim() != _objectName)
        {
            ErrorText.Text = "Название введено неверно.";
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
