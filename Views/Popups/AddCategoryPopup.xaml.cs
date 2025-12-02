using CommunityToolkit.Maui.Views;

namespace ShoppingDB.Views.Popups;

public partial class AddCategoryPopup : BasePopup
{
    public AddCategoryPopup()
    {
        InitializeComponent();
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        var name = CategoryNameEntry.Text?.Trim();

        if (string.IsNullOrEmpty(name))
        {
            ErrorLabel.Text = "Name cannot be empty";
            ErrorLabel.IsVisible = true;
            return;
        }

        Close(name);
    }
}