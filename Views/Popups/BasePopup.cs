using CommunityToolkit.Maui.Views;

namespace ShoppingDB.Views.Popups
{
    public abstract class BasePopup : Popup
    {
        public BasePopup()
        {
            CanBeDismissedByTappingOutsideOfPopup = false;
            Color = Application.Current?.Resources["Gray950"] as Color ?? Colors.Black;
        }
    }
}