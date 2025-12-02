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
using ShoppingDB.Util;
using ShoppingDB.Views.Popups;

namespace ShoppingDB.ViewModels
{
    public class CategoryVM : ObservableObject
    {
        public Category Category { get; }
        public List<ProductVM> Products { get; } = new();
        public ObservableCollection<ProductVM> SortedProducts { get; } = new ();
        private Filter _filter = new();

        public string Name => Category.Name;

        public bool IsExpanded
        {
            get => Category.IsExpanded;
            set
            {
                Category.IsExpanded = value;
                OnPropertyChanged(nameof(IsExpanded));
            }
        }

        public bool ShouldDisplay => !Category.IsPredefined || Products.Count > 0;

        private object sortLock = new();
        private bool isSorting = false;

        public ICommand ToggleExpandCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand DeleteCategoryCommand { get; }

        public CategoryVM(Category category, ICommand deleteCommand)
        {
            this.Category = category;

            ToggleExpandCommand = new Command(() => { IsExpanded = !IsExpanded; });

            DeleteProductCommand  = new Command((caller) => DeleteProduct((ProductVM)caller));

            DeleteCategoryCommand = new Command(() => {
                if (!Category.IsPredefined) deleteCommand.Execute(this);
                else Products.Clear();

                OnPropertyChanged(nameof(ShouldDisplay));
            });

            _filter = new Filter();
        }

        public void SetFilter(Filter filter)
        {
            _filter = filter;
            SortProducts();
        }

        public void AddProduct(ProductVM product, bool notify = true)
        {
            Trace.WriteLine("adding new product to category " + Category.Name);

            Products.Add(product);

            // sort on change of isTicked
            product.PropertyChanged += (s, e) => {
                if (isSorting) return;
                bool quantitySortCheck = (
                    _filter.StoreOrdering == Filter.OrderingOption.ByQuantity &&
                    e.PropertyName == nameof(ProductVM.Quantity)
                );
                if (e.PropertyName == nameof(ProductVM.IsTicked) || quantitySortCheck)
                    SortProducts();
            };

            // expand
            IsExpanded = true;

            if (notify)
                Refresh();
        }

        public void Refresh()
        {
            SortProducts();
            OnPropertyChanged(nameof(ShouldDisplay));
            OnPropertyChanged(nameof(IsExpanded));
        }

        public void DeleteProduct(ProductVM product)
        {
            Trace.WriteLine("removing product: " + product.Name);
            Products.Remove(product);
            SortProducts();
        }

        public void SortProducts()
        {
            // all this stuff here because ui might be trying to access SortedProducts while its being cleared
            // and instead of waiting like a sane framework, maui just crashes with an access violation

            Application.Current?.Dispatcher.Dispatch(() =>
            {
                if (isSorting) return;

                lock (sortLock)
                {
                    isSorting = true;
                    var sorted = _filter.FilterList(Products);
                    SortedProducts.Clear();
                    foreach (var product in sorted)
                        SortedProducts.Add(product);
                }
                isSorting = false;
            });

        }
    }
}
