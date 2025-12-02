using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Maui.Views;
using ShoppingDB.ViewModels;

namespace ShoppingDB.Views.Popups;

public partial class AddProductPopup : BasePopup
{
    public AddProductPopup(List<CategoryVM> categories)
    {
        InitializeComponent();
        CategoryPicker.ItemsSource = categories;
        CategoryPicker.SelectedIndex = 0;
        UnitPicker.SelectedIndex = 0;
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        var name = ProductNameEntry.Text?.Trim();
        var quantity = QuantityEntry.Text?.Trim();
        var unit = UnitPicker.SelectedItem;
        var store = StoreEntry.Text?.Trim() ?? "";
        var selectedCategory = CategoryPicker.SelectedItem as CategoryVM;

        if (string.IsNullOrEmpty(name) || selectedCategory is null)
        {
            ErrorLabel.Text = "Please fill out the required fields";
            ErrorLabel.IsVisible = true;
            return;
        }

        Close(new Models.Product() {
            Name = name,
            CategoryId = selectedCategory.Category.Id,
            Id = Util.Id.GenerateId(),
            IsOptional = IsOptionalCheckBox.IsChecked,
            StoreName = store,
            IsTicked = false,
            Quantity = quantity == "" ? 1 : double.Parse(quantity ?? "1"),
            Unit = unit.ToString() ?? "",
        });
    }
}