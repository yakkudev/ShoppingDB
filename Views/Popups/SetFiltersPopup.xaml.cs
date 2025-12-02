using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Maui.Views;
using ShoppingDB.Util;
using ShoppingDB.ViewModels;

namespace ShoppingDB.Views.Popups;

public partial class SetFiltersPopup : BasePopup
{
    public SetFiltersPopup(IEnumerable<string> storeNames)
    {
        InitializeComponent();
        StorePicker.ItemsSource = new ObservableCollection<string>(storeNames.Distinct().OrderBy(x => x));
        OrderByPicker.ItemsSource = Filter.OrderingOptionNames.Values.ToList();
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    private void OnOkClicked(object sender, EventArgs e)
    {
        var selectedStore = StorePicker.SelectedItem;
        var selectedOrderBy = Filter.OrderingOptionNames.FirstOrDefault(x => x.Value == (string)OrderByPicker.SelectedItem).Key;

        Close(new Filter
        {
            StoreSearchText = selectedStore?.ToString() ?? "",
            StoreOrdering = selectedOrderBy,
        });
    }
}