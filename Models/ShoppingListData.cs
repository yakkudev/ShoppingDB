using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CommunityToolkit.Maui.Storage;

namespace ShoppingDB.Models
{
    public class ShoppingListData
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();

        private static string GetAppdataPath(int id)
        {
            var fileName = $"ShoppingList_{id}.xml";
            return Path.Combine(FileSystem.AppDataDirectory, fileName);
        }

        public static ShoppingListData CreateNew(string title, bool addPredefines = true)
        {
            var newList = new ShoppingListData();
            newList.Id = Util.Id.GenerateId();
            newList.Title = title;
            if (addPredefines)
            {
                newList.Categories = [
                    new Category { Id = Util.Id.GenerateId(), Name = "Vegetables", IsPredefined = true },
                    new Category { Id = Util.Id.GenerateId(), Name = "Fruits", IsPredefined = true },
                    new Category { Id = Util.Id.GenerateId(), Name = "Dairy", IsPredefined = true },
                ];
            }
            return newList;
        }

        public static ShoppingListData LoadById(int id)
        {
            var fullPath = GetAppdataPath(id);
            if (!File.Exists(fullPath))
            {
                Trace.WriteLine($"shopping list file not found: {fullPath}");
                return null;
            }
            var xmlString = File.ReadAllText(fullPath);
            var shoppingList = FromXmlString(xmlString);

            Trace.WriteLine($"shopping list loaded from {fullPath}");
            return shoppingList;
        }

        public static void DeleteById(int id)
        {
            var fullPath = GetAppdataPath(id);
            try
            {
                File.Delete(fullPath);
                Trace.WriteLine($"shopping list file deleted {fullPath}");
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"error deleting shopping list file {fullPath}: {ex.Message}");
            }
        }

        public static List<int> ReadShoppingListIds()
        {
            var shoppingListIds = new List<int>();
            var appDataDir = FileSystem.AppDataDirectory;
            var files = Directory.GetFiles(appDataDir, "ShoppingList_*.xml");
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var idPart = fileName.Replace("ShoppingList_", "");
                if (int.TryParse(idPart, out int id))
                {
                    shoppingListIds.Add(id);
                }
            }
            return shoppingListIds;
        }

        public static ShoppingListData FromXmlString(string xmlString)
        {
            XElement shoppingListXML;
            try
            {
                shoppingListXML = XElement.Parse(xmlString);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"error parsing shopping list xml : {ex.Message}");
                return null;
            }

            var shoppingList = new ShoppingListData
            {
                Id = (int)shoppingListXML.Attribute("Id"),
                Title = (string)shoppingListXML.Attribute("Title"),
                Categories = (from categoryXML in shoppingListXML.Element("Categories").Elements("Category")
                              select new Category
                              {
                                  Id = (int)categoryXML.Attribute("Id"),
                                  Name = (string)categoryXML.Attribute("Name"),
                                  IsPredefined = (bool)categoryXML.Attribute("IsPredefined"),
                                  IsExpanded = (bool)categoryXML.Attribute("IsExpanded")
                              }).ToList(),
                Products = (from productXML in shoppingListXML.Element("Products").Elements("Product")
                            select new Product
                            {
                                Id = (int)productXML.Attribute("Id"),
                                Name = (string)productXML.Attribute("Name"),
                                Unit = (string)productXML.Attribute("Unit"),
                                Quantity = (double)productXML.Attribute("Quantity"),
                                IsTicked = (bool)productXML.Attribute("IsTicked"),
                                IsOptional = (bool)productXML.Attribute("IsOptional"),
                                CategoryId = (int)productXML.Attribute("CategoryId"),
                                StoreName = (string)productXML.Attribute("StoreName")
                            }).ToList()
            };

            return shoppingList;
        }


        public string ToXmlString()
        {
            XElement shoppingListXML = new XElement("ShoppingList",
                new XAttribute("Id", Id),
                new XAttribute("Title", Title),
                new XElement("Categories",
                    from category in Categories
                    select new XElement("Category",
                        new XAttribute("Id", category.Id),
                        new XAttribute("Name", category.Name),
                        new XAttribute("IsPredefined", category.IsPredefined),
                        new XAttribute("IsExpanded", category.IsExpanded)
                    )
                ),
                new XElement("Products",
                    from product in Products
                    select new XElement("Product",
                        new XAttribute("Id", product.Id),
                        new XAttribute("Name", product.Name),
                        new XAttribute("Unit", product.Unit),
                        new XAttribute("Quantity", product.Quantity),
                        new XAttribute("IsTicked", product.IsTicked),
                        new XAttribute("IsOptional", product.IsOptional),
                        new XAttribute("CategoryId", product.CategoryId),
                        new XAttribute("StoreName", product.StoreName)
                    )
                )
            );
            return shoppingListXML.ToString();
        }

        public void SaveToAppdata()
        {
            var fullPath = GetAppdataPath(Id);
            File.WriteAllText(fullPath, ToXmlString());
        }

        public void ShuffleIds()
        {
            var newCategoryIds = new Dictionary<int, int>();
            foreach (var category in Categories)
            {
                var oldId = category.Id;
                var newId = Util.Id.GenerateId();
                category.Id = newId;
                newCategoryIds[oldId] = newId;
            }
            foreach (var product in Products)
            {
                if (newCategoryIds.ContainsKey(product.CategoryId))
                {
                    product.CategoryId = newCategoryIds[product.CategoryId];
                }
            }

            Id = Util.Id.GenerateId();
        }

        public static async Task<ShoppingListData> LoadFromPickedLocation()
        {
            try
            {
                var pickedFile = await FilePicker.Default.PickAsync();
                if (pickedFile is null)
                {
                    Trace.WriteLine("no file picked for importing shopping list");
                    return null;
                }
                var xmlString = await File.ReadAllTextAsync(pickedFile.FullPath);
                var shoppingList = FromXmlString(xmlString);
                Trace.WriteLine("imported shopping list from picked location");
                return shoppingList;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"error importing shopping list: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ExportToPickedLocation()
        {
            try
            {
                var title = Title.Replace(" ", "_");
                var suggestedFileName = $"{title}_ShoppingExport.xml";
                using var xmlStream = new MemoryStream(Encoding.UTF8.GetBytes(ToXmlString()));
                var pickedFile = await FileSaver.SaveAsync(suggestedFileName, xmlStream);
                Trace.WriteLine("exported shopping list");
                return pickedFile != null;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"error exporting shopping list: {ex.Message}");
                return false;
            }
        }
    }
}
