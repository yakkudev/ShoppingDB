using CommunityToolkit.Maui.Views;

namespace ShoppingDB.Views.Popups;

public partial class InputPopup : BasePopup
{

    public string Title { get; set; }
    public string Prompt { get; set; }
    public string Placeholder { get; set; }

    public InputPopup(string title, string prompt, string placeholder)
    {
        InitializeComponent();
        BindingContext = this;
        Title = title;
        Prompt = prompt;
        Placeholder = placeholder;

        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Prompt));
        OnPropertyChanged(nameof(Placeholder));
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    private void OnOkClicked(object sender, EventArgs e)
    {
        var entry = EntryField.Text?.Trim();

        if (string.IsNullOrEmpty(entry))
        {
            ErrorLabel.Text = "Name cannot be empty";
            ErrorLabel.IsVisible = true;
            return;
        }

        Close(entry);
    }
}