using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingDB.Models;
using ShoppingDB.Util;
using ShoppingDB.Views.Popups;

namespace ShoppingDB.ViewModels
{
    class ShoppingListVM : ObservableObject, IQueryAttributable
    {
        private static readonly object SaveLock = new();
        private static readonly object SortLock = new();
        private static bool isSorting = false;

        private ShoppingListData _data;
        public ShoppingListData Data => _data;

        public ObservableCollection<CategoryVM> Categories { get; } = new();
        
        // this is only used in store view
        public ObservableCollection<ProductVM> UnpurchasedProducts { get; } = new(); 

        public ICommand AddProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }
        public ICommand ToggleStoreViewCommand { get; }
        public ICommand SetFiltersCommand { get; }

        public int Id
        {
            get => _data.Id;
            set
            {
                _data.Id = value;
                OnPropertyChanged(nameof(Id));
            }
        }
        public string Title
        {
            get => _data.Title;
            set
            {
                _data.Title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        private bool _isInStoreView = false;
        public bool IsInStoreView
        {
            get => _isInStoreView;
            set
            {
                _isInStoreView = value;
                OnPropertyChanged(nameof(IsInStoreView));
                OnPropertyChanged(nameof(IsInCategoryView));
            }
        }
        public bool IsInCategoryView => !IsInStoreView;

        public bool WasFullyLoaded = false;

        private Filter _filter = new();

        public ShoppingListVM() : this(new()) { }

        public ShoppingListVM(ShoppingListData list)
        {
            _data = list;
            AddProductCommand = new AsyncRelayCommand(AddProductPromptAsync);
            DeleteProductCommand = new Command(async (caller) => await DeleteProductAsync(caller));
            AddCategoryCommand = new AsyncRelayCommand(AddCategoryPromptAsync);
            DeleteCategoryCommand = new Command((caller) => DeleteCategoryVM((CategoryVM)caller));
            ToggleStoreViewCommand = new Command(() => 
            {
                IsInStoreView = !IsInStoreView;
                UpdateUnpurchasedProducts();
            });

            SetFiltersCommand = new AsyncRelayCommand(SetFiltersPromptAsync);
        }

        private IEnumerable<string> GetAllStoreNames()
        {
            var storeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var categoryVM in Categories)
                foreach (var productVM in categoryVM.Products)
                    if (!string.IsNullOrWhiteSpace(productVM.StoreName))
                        storeNames.Add(productVM.StoreName);
            return storeNames;
        }

        private async Task SetFiltersPromptAsync()
        {
            var page = Shell.Current.CurrentPage;
            var popup = new SetFiltersPopup(GetAllStoreNames());
            var result = await page.ShowPopupAsync(popup);
            if (result is not Filter newFilter) return;
            _filter = newFilter;

            foreach (var categoryVM in Categories)
            {
                categoryVM.SetFilter(_filter);
            }
            UpdateUnpurchasedProducts();
        }

        private async Task AddCategoryPromptAsync()
        {
            var page = Shell.Current.CurrentPage;
            var popup = new AddCategoryPopup();
            var result = await page.ShowPopupAsync(popup);

            if (result is string categoryName)
            {
                // duplicate name check
                if (Categories.Any(c => c.Category.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)))
                {
                    await page.DisplayAlert("Error", "Category with this name already exists", "OK");
                    return;
                }

                var category = new Category
                {
                    Id = Util.Id.GenerateId(),
                    Name = categoryName,
                    IsExpanded = true,
                    IsPredefined = false
                };

                Categories.Add(new CategoryVM(category, DeleteCategoryCommand));

                SaveData();
            }
        }

        private void DeleteCategoryVM(CategoryVM categoryVM)
        {
            Categories.Remove(categoryVM);
            SaveData();
        }

        private CategoryVM GetCategoryById(int categoryId)
        {
            return Categories.FirstOrDefault(c => c.Category.Id == categoryId);
        }

        private async Task DeleteProductAsync(object caller)
        {
            if (caller is not ProductVM productVM)
                return;
            var categoryVM = GetCategoryById(productVM.Product.CategoryId);
            if (categoryVM is null)
                return;
            categoryVM.DeleteProduct(productVM);
            UpdateUnpurchasedProducts();
            SaveData();
        }

        private async Task AddProductPromptAsync()
        {
            var page = Shell.Current.CurrentPage;
            var popup = new AddProductPopup(Categories.ToList());
            Product product = (Product)await page.ShowPopupAsync(popup);
            if (product is null)
                return;

            AddProductVM(product);
        }

        private void AddProductVM(Product product, bool notify = true) {
            var productVM = new ProductVM(product, DeleteProductCommand);

            // listen for changes to update unpurchased list
            productVM.PropertyChanged += (s, e) => {
                if (isSorting) return;
                // only update if IsTicked or quantity sort is active and quantity changed
                bool quantitySortCheck = (
                    _filter.StoreOrdering == Filter.OrderingOption.ByQuantity &&
                    e.PropertyName == nameof(ProductVM.Quantity)
                );
                if (e.PropertyName == nameof(ProductVM.IsTicked) || quantitySortCheck)
                    UpdateUnpurchasedProducts();
            };

            var categoryVM = GetCategoryById(product.CategoryId);
            if (categoryVM is null)
            {
                Debug.WriteLine($"adding product {product.Name} to category {product.CategoryId} but it doesn't exist");
                return;
            }

            categoryVM.AddProduct(productVM, notify);
            UpdateUnpurchasedProducts();
            SaveData();
        }


        public static bool SaveData(ShoppingListVM list = null)
        {
            // use provided list or get from current page
            var vm = list;
            if (vm is null)
            {
                if (Shell.Current.CurrentPage.BindingContext is not ShoppingListVM shellVM)
                    return false;
                vm = shellVM;
            }

            // weird id check
            if (vm.Id == 0)
                return false;
            
            lock (SaveLock)
            {
                if (!vm.WasFullyLoaded)
                    vm.LoadFromId(vm.Id);

                // rebuild products list
                vm._data.Products.Clear();
                vm._data.Categories.Clear();
                vm._data.Title = vm.Title;
                vm._data.Id = vm.Id;
                foreach (var categoryVM in vm.Categories)
                {
                    vm._data.Categories.Add(categoryVM.Category);
                    foreach (var productVM in categoryVM.Products)
                        vm._data.Products.Add(productVM.Product);
                }

                // finally save
                vm._data.SaveToAppdata();
            }

            return true;
        }

        public static void RenameAndSaveData(ShoppingListVM vm, string newName)
        {
            if (!vm.WasFullyLoaded)
                vm.LoadFromId(vm.Id);
            
            vm.Title = newName;
            SaveData(vm);
        }

        private void UpdateUnpurchasedProducts()
        {
            if (!IsInStoreView) return;

            Application.Current?.Dispatcher.Dispatch(() =>
            {
                if (isSorting) return;

                lock (SortLock)
                {
                    isSorting = true;

                    var unpurchased = Categories
                        .OrderBy(c => c.Name)
                        .SelectMany(c => c.Products)
                        .Where(p => !p.IsTicked);

                    unpurchased = _filter.FilterList(unpurchased);
                    UnpurchasedProducts.Clear();
                    foreach (var product in unpurchased)
                        UnpurchasedProducts.Add(product);
                    
                    isSorting = false;
                }
            });
        }

        public void LoadFromId(int id)
        {
            _data = ShoppingListData.LoadById(id);

            // categories extract from _list 
            Categories.Clear();
            foreach (var category in _data.Categories)
            {
                Categories.Add(new CategoryVM(category, DeleteCategoryCommand));
            }

            // load products into categories
            foreach (var product in _data.Products)
                AddProductVM(product, false);

            WasFullyLoaded = true;
        }


        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("load"))
            {
                var id = int.Parse(query["load"].ToString());
                LoadFromId(id);

                // refresh ui
                foreach (var categoryVM in Categories)
                    categoryVM.Refresh();

                Debug.WriteLine("finished loading shopping list");
                RefreshProperties();
            }
        }

        private void RefreshProperties()
        {
            OnPropertyChanged(nameof(Id));
            OnPropertyChanged(nameof(Title));
        }
    }
}
