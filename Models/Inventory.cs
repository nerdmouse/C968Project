using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace C968Project.Models
{
    public static class Inventory
    {
        private static readonly BindingList<Part> _allParts = new BindingList<Part>();
        private static readonly BindingList<Product> _products = new BindingList<Product>();

        private static int _nextPartId = 1;
        private static int _nextProductId = 1;

        public static BindingList<Part> AllParts => _allParts;
        public static BindingList<Product> Products => _products;

        public static int PeekNextPartId() => _nextPartId;
        public static int PeekNextProductId() => _nextProductId;

        public static void AddPart(Part part)
        {
            if (part == null)
            {
                throw new ArgumentNullException(nameof(part));
            }
            if (part.PartID <= 0)
            {
                part.PartID = _nextPartId++;
            }
            else if (part.PartID >= _nextPartId)
            {
                _nextPartId = part.PartID + 1;
            }

            _allParts.Add(part);
        }

        public static bool DeletePart(Part? part)
        {
            if (part == null)
            {
                return false;
            }
            return _allParts.Remove(part);
        }

        public static Part? LookupPart(int partId)
        {
            int i = IndexOfPart(partId);
            return i < 0 ? null : _allParts[i];
        }

        public static bool UpdatePart(int partId, Part replacement)
        {
            if (replacement == null)
            {
                return false;
            }

            int i = IndexOfPart(partId);
            if (i < 0)
            {
                return false;
            }

            Part old = _allParts[i];
            replacement.PartID = partId;
            _allParts[i] = replacement;

            foreach (Product product in _products)
            {
                int a = product.AssociatedParts.IndexOf(old);
                if (a >= 0)
                {
                    product.AssociatedParts[a] = replacement;
                }
            }
            return true;
        }

        private static int IndexOfPart(int partId)
        {
            for (int i = 0; i < _allParts.Count; i++)
            {
                if (_allParts[i].PartID == partId)
                {
                    return i;
                }
            }
            return -1;
        }

        public static void AddProduct(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }

            if (product.ProductID <= 0)
            {
                product.ProductID = _nextProductId++;
            }
            else if (product.ProductID >= _nextProductId) _nextProductId = product.ProductID + 1;

            _products.Add(product);
        }

        public static bool RemoveProduct(int productId)
        {
            int i = IndexOfProduct(productId);

            if (i < 0)
            {
                return false;
            }
            _products.RemoveAt(i);
            return true;
        }

        public static Product? LookupProduct(int productId)
        {
            int i = IndexOfProduct(productId);
            return i < 0 ? null : _products[i];
        }

        public static bool UpdateProduct(int productId, Product replacement)
        {
            if (replacement == null)
            {
                return false;
            }

            int i = IndexOfProduct(productId);

            if (i < 0)
            {
                return false;
            }

            replacement.ProductID = productId;
            _products[i] = replacement;
            return true;

        }

        private static int IndexOfProduct(int productId)
        {
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].ProductID == productId)
                {
                    return i;
                }
            }
            return -1;
        }

        public static List<Part> SearchParts(string? keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0)
            {
                return _allParts.ToList();
            }

            bool byId = int.TryParse(keyword, out int id);

            return _allParts.Where(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (byId && p.PartID == id)).ToList();
        }

        public static List<Product> SearchProducts(string? keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0)
            {
                return _products.ToList();
            }

            bool byId = int.TryParse(keyword, out int id);
            return _products.Where(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                                        || (byId && p.ProductID == id)).ToList();
        }

        public static bool IsPartAssociated(int partId) => Products.Any(p => p.LookupAssociatedPart(partId) != null);

        public static List<Product> ProductsUsingPart(int partId) => Products.Where(p => p.LookupAssociatedPart(partId) != null).ToList();

        public static void SeedData()
        {
            if (_allParts.Count > 0)
            {
                return;
            }

            AddPart(new InHouse { Name = "Widget", Price = 12.50m, InStock = 10, Min = 5, Max = 100, MachineID = 1001 });
            AddPart(new InHouse { Name = "Housing", Price = 8.00m, InStock = 25, Min = 5, Max = 150, MachineID = 1002});
            AddPart(new OutSourced { Name = "Battery", Price = 2.75m, InStock = 40, Min = 10, Max = 200, CompanyName = "DigiChem" });
            AddPart(new OutSourced { Name = "Display", Price = 64.99m, InStock = 8, Min = 2, Max = 50, CompanyName = "ScreenCo" });

            Product kit = new Product { Name = "Starter Kit", Price = 99.99m, InStock = 5, Min = 1, Max = 25 };
            kit.AddAssociatedPart(LookupPart(1)!);
            kit.AddAssociatedPart(LookupPart(2)!);
            AddProduct(kit);
        }
    }
}