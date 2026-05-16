using System.Globalization;
using System.Windows;
using WarehouseApp.Models;
using WarehouseData.Models;

namespace WarehouseApp.Dialogs;

public partial class ProductDialog : Window
{
    public ProductEditModel Model { get; }

    public ProductDialog(
        string title,
        ProductEditModel model,
        IEnumerable<Category> categories,
        IEnumerable<Manufacturer> manufacturers,
        IEnumerable<Supplier> suppliers)
    {
        InitializeComponent();
        Title = title;
        Model = model;

        CategoryBox.ItemsSource = categories.ToList();
        ManufacturerBox.ItemsSource = manufacturers.ToList();
        SupplierBox.ItemsSource = suppliers.ToList();

        ArticleBox.Text = model.Article;
        ArticleBox.IsEnabled = model.IsArticleEditable;
        NameBox.Text = model.Name;
        UnitBox.Text = model.Unit;
        PriceBox.Text = model.Price.ToString(CultureInfo.InvariantCulture);
        StockBox.Text = model.StockQuantity.ToString(CultureInfo.InvariantCulture);
        DiscountBox.Text = model.DiscountPercent.ToString(CultureInfo.InvariantCulture);
        PhotoPathBox.Text = model.PhotoPath ?? string.Empty;
        DescriptionBox.Text = model.Description ?? string.Empty;
        CategoryBox.SelectedValue = model.CategoryId;
        ManufacturerBox.SelectedValue = model.ManufacturerId;
        SupplierBox.SelectedValue = model.SupplierId;

        NameBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ArticleBox.Text))
        {
            ErrorText.Text = "Введите артикул.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ErrorText.Text = "Введите наименование товара.";
            return;
        }

        if (string.IsNullOrWhiteSpace(UnitBox.Text))
        {
            ErrorText.Text = "Введите единицу измерения.";
            return;
        }

        if (!decimal.TryParse(PriceBox.Text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            ErrorText.Text = "Цена должна быть неотрицательным числом.";
            return;
        }

        if (!int.TryParse(StockBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var stock) || stock < 0)
        {
            ErrorText.Text = "Остаток должен быть целым числом не меньше нуля.";
            return;
        }

        if (!decimal.TryParse(DiscountBox.Text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var discount) || discount < 0 || discount > 100)
        {
            ErrorText.Text = "Скидка должна быть числом от 0 до 100.";
            return;
        }

        if (CategoryBox.SelectedValue is null || ManufacturerBox.SelectedValue is null || SupplierBox.SelectedValue is null)
        {
            ErrorText.Text = "Выберите категорию, производителя и поставщика.";
            return;
        }

        Model.Article = ArticleBox.Text.Trim();
        Model.Name = NameBox.Text.Trim();
        Model.Unit = UnitBox.Text.Trim();
        Model.Price = price;
        Model.StockQuantity = stock;
        Model.DiscountPercent = discount;
        Model.CategoryId = (int)CategoryBox.SelectedValue;
        Model.ManufacturerId = (int)ManufacturerBox.SelectedValue;
        Model.SupplierId = (int)SupplierBox.SelectedValue;
        Model.PhotoPath = string.IsNullOrWhiteSpace(PhotoPathBox.Text) ? null : PhotoPathBox.Text.Trim();
        Model.Description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text.Trim();

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
