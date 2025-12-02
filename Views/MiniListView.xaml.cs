using ShoppingDB.ViewModels;
using System.Diagnostics;
using System.Xml.Linq;

namespace ShoppingDB.Views;

public partial class MiniListView : ContentView
{
	public MiniListView()
	{
		InitializeComponent();
	}

    private void DeleteBtn_Clicked(object sender, EventArgs e)
    {
        var list = (ShoppingListVM)BindingContext;
		MainVM.DeleteList(list);
    }

	private async void OpenBtn_Clicked(object sender, EventArgs e) 
	{
		var list = (ShoppingListVM)BindingContext;
		Trace.WriteLine($"{nameof(Views.ShoppingListPage)}?load={list.Id}");
        await Shell.Current.GoToAsync($"{nameof(Views.ShoppingListPage)}?load={list.Id}");
    }


    private async void ExportBtn_Clicked(object sender, EventArgs e)
    {
        var list = (ShoppingListVM)BindingContext;
        list.LoadFromId(list.Id);
        var result = await list.Data.ExportToPickedLocation();
        if (result)
            await Shell.Current.DisplayAlert("Success", "The shopping list was exported successfully.", "OK");
        else
            await Shell.Current.DisplayAlert("Fail", "There was an error exporting the shopping list.", "OK");
    }

    private async void RenameBtn_Clicked(object sender, EventArgs e)
    {
        var list = (ShoppingListVM)BindingContext;
        await MainVM.RenameListPromptAsync(list);
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
    }
}