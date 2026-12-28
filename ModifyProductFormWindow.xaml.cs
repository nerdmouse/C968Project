using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using C968Project.Models;

namespace C968Project
{
    /*
     * 
     */
    public partial class ModifyProductFormWindow : Window
    {
        private readonly int _productId;
        private readonly BindingList<Part> _candidateParts = new BindingList<Part>();
        private readonly BindingList<Part> _searchResults = new BindingList<Part>();
        private readonly BindingList<Part> _associatedParts = new BindingList<Part>();

        public ModifyProductFormWindow(Product product)
        {
            InitializeComponent();
            _productId = product.ProductID;
            CandidateGrid.ItemsSource = _candidateParts;
            SearchResultList.ItemsSource = _searchResults;
            AssociatedGrid.ItemsSource = _associatedParts;

            IdTextBox.Text = product.ProductID.ToString();
            NameTextBox.Text = product.Name;
            InvTextBox.Text = product.InStock.ToString();
            PriceTextBox.Text = product.Price.ToString();
            MaxTextBox.Text = product.Max.ToString();
            MinTextBox.Text = product.Min.ToString();

            RefreshCandidateView();

            foreach(Part p in product.AssociatedParts)
            {
                _associatedParts.Add(p);
            }

            NameTextBox.Focus();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e) => RefreshSearchResults();
        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RefreshSearchResults();
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            RefreshSearchResults();
        }

        private void RefreshSearchResults()
        {
            _searchResults.RaiseListChangedEvents = false;
            _searchResults.Clear();
            foreach(Part p in Inventory.SearchParts(SearchTextBox.Text))
            {
                _searchResults.Add(p);
            }

            _searchResults.RaiseListChangedEvents = true;
            _searchResults.ResetBindings();
        }

        private void RefreshCandidateView()
        {
            _candidateParts.RaiseListChangedEvents = false;
            _candidateParts.Clear();
            foreach(Part p in Inventory.AllParts)
            {
                _candidateParts.Add(p);
            }

            _candidateParts.RaiseListChangedEvents = true;
            _candidateParts.ResetBindings();
        }

        private void AddPartButton_Click(object sender, RoutedEventArgs e)
        {
            Part? part = CandidateGrid.SelectedItem as Part ?? SearchResultList.SelectedItem as Part;
            if (part == null)
            {
                Validators.Info(this, "Select a part to add.");
                return;
            }

            foreach (Part existing in _associatedParts)
                if (existing.PartID == part.PartID)
                {
                    Validators.Info(this, $"Part {part.PartID} is already associated with this product.");
                    return;
                }

            _associatedParts.Add(part);
        }

        private void CandidateGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) =>
            AddPartButton_Click(sender, new RoutedEventArgs());

        private void SearchResult_MouseDoubleClick(object sender, MouseButtonEventArgs e) =>
            AddPartButton_Click(sender, new RoutedEventArgs());

        private void RemovePartButton_Click(object sender, RoutedEventArgs e)
        {
            Part? part = AssociatedGrid.SelectedItem as Part;
            if (part == null)
            {
                Validators.Info(this, "Select an associated part to remove.");
                return;
            }

            if (!Validators.Confirm(this, $"Disassociate part {part.PartID} ({part.Name}) from this product?"))
                return;
            _associatedParts.Remove(part);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var (isValid, error, data) = Validators.ReadFormData(NameTextBox.Text, InvTextBox.Text, PriceTextBox.Text,
                MaxTextBox.Text, MinTextBox.Text);
            
            if(!isValid)
            {
                Validators.Fail(this, error);
                return;
            }

            Product? product = Inventory.LookupProduct(_productId);
            if (product == null)
            {
                Validators.Fail(this, "That product no longer exists.");
                return;
            }

            product.Name = data.Name;
            product.Price = data.Price;
            product.InStock = data.InStock;
            product.Max = data.Max;
            product.Min = data.Min;

            while (product.AssociatedParts.Count > 0)
            {
                product.RemoveAssociatedPart(product.AssociatedParts[0].PartID);
            }
            foreach(Part p in _associatedParts)
            {
                product.AddAssociatedPart(p);
            }

            Inventory.UpdateProduct(_productId, product);
            DialogResult = true;
        }
    }
}