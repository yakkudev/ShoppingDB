using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingDB.ViewModels;

namespace ShoppingDB.Util
{
    public class Filter
    {
        public string StoreSearchText { get; set; } = "";
        public enum OrderingOption
        {
            ByName,
            ByQuantity,
            ByStoreName,
        }

        public static readonly Dictionary<OrderingOption, string> OrderingOptionNames = new()
        {
            { OrderingOption.ByName, "Name" },
            { OrderingOption.ByQuantity, "Quantity" },
            { OrderingOption.ByStoreName, "Store Name" },
        };

        public OrderingOption StoreOrdering { get; set; } = OrderingOption.ByName;

        public IEnumerable<ProductVM> FilterList(IEnumerable<ProductVM> products)
        {
            // filter by store search text
            if (!string.IsNullOrWhiteSpace(StoreSearchText))
            {
                products = products.Where(p => p.StoreName != null && p.StoreName.Contains(StoreSearchText, StringComparison.OrdinalIgnoreCase));
            }
            // order 
            return StoreOrdering switch
            {
                OrderingOption.ByName => products.OrderBy(p => p.IsTicked).ThenBy(p => p.Name),
                OrderingOption.ByQuantity => products.OrderBy(p => p.IsTicked).ThenByDescending(p => p.Quantity).ThenBy(p => p.Name),
                OrderingOption.ByStoreName => products.OrderBy(p => p.IsTicked).ThenBy(p => p.StoreName).ThenBy(p => p.Name),
                _ => products,
            };
        }
    }
}
