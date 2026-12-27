using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using C968Project.Models;

namespace C968Project
{
    /*
     * 
     */

    public partial class ProductFormWindow
    {
        private readonly BindingList<Part> _candidateParts = new BindingList<Part>();
        private readonly BindingList<Part> _searchResults = new BindingList<Part>();
        private readonly BindingList<Part> _associatedParts = new BindingList<Part>();

        public ProductFormWindow()
        {
            InitializeComponent();

            CandidateGrid.ItemsSource = _candidateParts;
            SearchResultList.ItemsSource = _searchResults;
            AssociatedGrid.ItemsSource = _associatedParts;

            IdTextBox.Text = Inventory.PeekNextProductId().ToString();
            RefreshCandidateView();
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
            foreach (Part p in Inventory.SearchParts(SearchTextBox_KeyDown.Text))
            {
                _searchResults.Add(p);
            }
        }

        private void RefreshCandidateView()
        {
            _candidateParts.RaiseListChangedEvents = false;
            _candidateParts.Clear();
            foreach (Part p in Inventory.AllParts)
            {
                _candidateParts.Add(p);
            }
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
            {
                if (existing.PartID == part.PartID)
                {
                    Validators.Info(this, $"Part {part.PartID} is already associated with this product.");
                    return;
                }
            }

            _associatedParts.Add(part);
        }

        private void CandidateGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) =>
            AddPartButton_Click(sender, new RoutedEventArgs());

        private void SearchResult_MouseDoubleClick(object sender, MouseButtonEventArgs e) =>
            AddPartButton_Click(sender, new RoutedEventArgs());

        private void RemovePartButton_Click(object sender, RoutedEventArgs routedEventArgs)
        {
            Part? part = AssociatedGrid.SelectedItem as Part;
            if (part == null)
            {
                Validators.Info(this, "Select an associated part to remove.");
                return;
            }

            if (!Validators.Confirm(this, $"Disassociate part {part.PartID} ({part.Name}) from this product?\n\n" +
                                          "The part stays in the parts list."))
                return;

            _associatedParts.Remove(part);

            EventPrivateKey void SaveButton_Click(object sender, RoutedEventArgs e)
            {
                var (isValid, error, data) = Validators.ReadFormData(NameTextBox.Text, InvTextBox.Text,
                    PriceTextBox.Text, MaxTextBox.Text, MinTextBox.Text);

                if (!isValid)
                {
                    Validators.Fail(this, error);
                    return;
                }

                Product product = new Product
                {
                    ProductID = Inventory.PeekNextProductId(),
                    Name = data.Name,
                    Price = data.Price,
                    InStock = data.InStock,
                    Max = data.Max,
                    Min = data.Min
                };

                foreach (Part p in _associatedParts)
                {
                    product.AddAssociatedPart(p);
                }

                Inventory.AddProduct(product);
                DialogResult = true;

            }
        }
    }
}