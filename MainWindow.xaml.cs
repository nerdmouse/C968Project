using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using C968Project.Models;

namespace C968Project
{
    public partial class MainWindow : Window
    {
        /*
         * 
        */
        private readonly BindingList<Part> _partsInView = new BindingList<Part>();
        private readonly BindingList<Product> _productsInView = new BindingList<Product>();

        public MainWindow()
        {
            InitializeComponent();

            PartsGrid.ItemsSource = _partsInView;
            ProductsGrid.ItemsSource = _productsInView;

            Inventory.SeedData();

            RefreshPartsView();
            RefreshProductsView();
        }

        private void AddPartButton_Click(object sender, RoutedEventArgs e)
        {
            PartFormWindow form = new PartFormWindow { Owner = this };
            if (form.ShowDialog() == true)
            {
                RefreshPartsView();
            }
        }

        private void ModifyPartButton_Click(object sender, RoutedEventArgs e)
        {
            Part? selected = PartsGrid.SelectedItem as Part;
            if (selected == null)
            {
                Validators.Info(this, "Select a part to modify first.");
                return;
            }

            ModifyPartFormWindow form = new ModifyPartFormWindow(selected) { Owner = this };
            if (form.ShowDialog() == true)
            {
                RefreshPartsView();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductFormWindow form = new ProductFormWindow { Owner = this };
            if (form.ShowDialog() == true)
            {
                RefreshProductsView();
            }
        }

        private void ModifyProductButton_Click(object sender, RoutedEventArgs e)
        {
            Product? selected = ProductsGrid.SelectedItem as Product;
            if (selected == null)
            {
                Validators.Info(this, "Select a product to modify first.");
                return;
            }

            ModifyProductFormWindow form = new ModifyProductFormWindow(selected) { Owner = this };
            if (form.ShowDialog() == true)
            {
                RefreshProductsView();
            }
        }

        private void DeletePartButton_Click(object sender, RoutedEventArgs e)
        {
            Part? part = PartsGrid.SelectedItem as Part;
            if (part == null)
            {
                Validators.Info(this, "Select a part to delete first.");
                return;
            }

            if (Inventory.IsPartAssociated(part.PartID))
            {
                var owners = Inventory.ProductsUsingPart(part.PartID);
                string names = string.Join(", ", owners.ConvertAll(p => $"{p.ProductID} ({p.Name})"));
                Validators.Fail(this, $"Part {part.PartID} ({part.Name}) is associated with product(s): {names}.\n\n" +
                    "Remove it from those products before deleting the part.");
                return;
            }

            if (!Validators.Confirm(this, $"Delete part {part.PartID} ({part.Name})?\nThis cannot be undone.")) return;

            Inventory.DeletePart(part);
            RefreshPartsView();
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            Product? product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                Validators.Info(this, "Select a product to delete first.");
                return;
            }

            if (!Validators.Confirm(this, $"Delete product {product.ProductID} ({product.Name})?\n\n" +
                    "Its parts will stay in the parts list."))
                return;

            Inventory.RemoveProduct(product.ProductID);
            RefreshProductsView();
        }

        private void PartSearchButton_Click(object sender, RoutedEventArgs e) => RefreshPartsView();
        private void ProductSearchButton_Click(object sender, RoutedEventArgs e) => RefreshProductsView();

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
            {
                return;
            }
            if ((sender as System.Windows.Controls.TextBox)?.Tag as string == "part")
            {
                RefreshPartsView();
            }
            else
            {
                RefreshProductsView();
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as System.Windows.Controls.Button)?.Tag as string == "part")
            {
                PartSearchBox.Clear();
                RefreshPartsView();
            }
            else
            {
                ProductSearchBox.Clear();
                RefreshProductsView();
            }
        }

        private void RefreshPartsView()
        {
            _partsInView.RaiseListChangedEvents = false;
            _partsInView.Clear();
            foreach (Part p in Inventory.SearchParts(PartSearchBox.Text))
            {
                _partsInView.Add(p);
            }
            _partsInView.RaiseListChangedEvents = true;
            _partsInView.ResetBindings();
        }

        private void RefreshProductsView()
        {
            _productsInView.RaiseListChangedEvents = false;
            _productsInView.Clear();
            foreach (Product p in Inventory.SearchProducts(ProductSearchBox.Text)) _productsInView.Add(p);
            _productsInView.RaiseListChangedEvents = true;
            _productsInView.ResetBindings();
        }

        private void PartsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (PartsGrid.SelectedItem != null)
            {
                ModifyPartButton_Click(sender, new RoutedEventArgs());
            }
        }

        private void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductsGrid.SelectedItem != null)
            {
                ModifyProductButton_Click(sender, new RoutedEventArgs());
            }
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}