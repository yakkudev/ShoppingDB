using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ShoppingDB.Models;

namespace ShoppingDB.ViewModels
{
    public class ProductVM : ObservableObject
    {
        public Product Product { get; }
        public string Name
        {
            get => Product.Name;
            set
            {
                Product.Name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        public string Unit
        {
            get => Product.Unit;
            set
            {
                Product.Unit = value;
                OnPropertyChanged(nameof(Unit));
            }
        }
        public double Quantity
        {
            get => Product.Quantity;
            set
            {
                Product.Quantity = value;
                ShoppingListVM.SaveData();
                OnPropertyChanged(nameof(Quantity));
            }
        }
        public bool IsTicked
        {
            get => Product.IsTicked;
            set
            {
                Product.IsTicked = value;
                ShoppingListVM.SaveData();
                OnPropertyChanged(nameof(IsTicked));
            }
        }
        public bool IsOptional
        {
            get => Product.IsOptional;
            set
            {
                Product.IsOptional = value;
                OnPropertyChanged(nameof(IsOptional));
            }
        }

        public string StoreName
        {
            get => Product.StoreName;
            set
            {
                Product.StoreName = value;
                OnPropertyChanged(nameof(StoreName));
            }
        }

        public string FormattedStoreName { get {
                if (StoreName == "") return "";
                else return $"({StoreName})";
            }
        }
        public int CategoryId => Product.CategoryId;

        public ICommand IncrementCommand { get; }
        public ICommand DecrementCommand { get; }
        public ICommand ToggleTickedCommand { get; }
        public ICommand DeleteCommand { get; set; }

        public ProductVM(Product product, ICommand deleteCommand)
        {
            this.Product = product;

            IncrementCommand = new Command(() => { 
                Quantity += 1;
            }); 
            DecrementCommand = new Command(() => {
                Quantity -= 1; 
                if (Quantity < 0) Quantity = 0;
            });

            ToggleTickedCommand = new Command(() => { 
                IsTicked = !IsTicked;
            });
            DeleteCommand = new Command(() => {
                deleteCommand.Execute(this);
                ShoppingListVM.SaveData();
            });
        }

    }
}
