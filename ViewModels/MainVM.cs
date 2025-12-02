using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingDB.Models;
using ShoppingDB.Views.Popups;

namespace ShoppingDB.ViewModels
{
    class MainVM : ObservableObject
    {
        public ObservableCollection<ShoppingListVM> Lists { get; } = new();

        public ICommand AddListCommand { get; }
        public ICommand ImportListCommand { get; }

        public MainVM()
        {
            AddListCommand = new AsyncRelayCommand(AddListAsync);
            ImportListCommand = new AsyncRelayCommand(ImportListAsync);

            LoadLists();
        }

        private void LoadLists()
        {
            Lists.Clear();
            ShoppingListData.ReadShoppingListIds().ForEach(id =>
            {
                Trace.WriteLine($"reading list with id {id}");
                var listData = ShoppingListData.LoadById(id);
                if (listData != null)
                    Lists.Add(new ShoppingListVM(listData));
            });
        }

        public static void DeleteList(ShoppingListVM list)
        {
            var vm = (MainVM)Shell.Current.CurrentPage.BindingContext;
            if (vm is null) return;

            var listToDelete = vm.Lists.FirstOrDefault(l => l.Id == list.Id);
            if (listToDelete != null)
            {
                vm.Lists.Remove(listToDelete);
                ShoppingListData.DeleteById(list.Id);
            }
        }

        public static async Task RenameListPromptAsync(ShoppingListVM list)
        {
            var page = Shell.Current.CurrentPage;
            var popup = new InputPopup("Rename List", list.Title, "List name...");
            string? newName = (string?)await page.ShowPopupAsync(popup);

            if (newName is null || string.IsNullOrWhiteSpace(newName))
                return;

            list.Title = newName;
            ShoppingListVM.RenameAndSaveData(list, newName);
            var vm = (MainVM)Shell.Current.CurrentPage.BindingContext;
            if (vm is null) return;
            vm.LoadLists();
        }

        private async Task AddListAsync()
        {
            var page = Shell.Current.CurrentPage;
            var popup = new InputPopup("New List", "", "List name...");
            string? listName = (string?)await page.ShowPopupAsync(popup);
            if (listName is null) return;

            var newListData = ShoppingListData.CreateNew(listName);
            newListData.SaveToAppdata();
            var newListVM = new ShoppingListVM(newListData);
            Lists.Add(newListVM);
        }

        private async Task ImportListAsync()
        {
            ShoppingListData? importedData = await ShoppingListData.LoadFromPickedLocation();
            if (importedData is null)
            {
                await Shell.Current.DisplayAlert("Error", "Failed to import list", "OK");
                return;
            }
            importedData.ShuffleIds();
            importedData.SaveToAppdata();

            LoadLists();
        }
    }
}
