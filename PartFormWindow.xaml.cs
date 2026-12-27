using System.Windows;
using C968Project.Models;

namespace C968Project
{
    /*
     * 
     */

    public partial class PartFormWindow : Window
    {
        private bool _loaded;

        public PartFormWindow()
        {
            InitializeComponent();

            IdTextBox.Text = Inventory.PeekNextPartId().ToString();
            InHouseRadio.IsChecked = true;
            _loaded = true;
            NameTextBox.Focus();
        }

        private void SourceTypeChanged(object sender, RoutedEventArgs e)
        {
            SourceLabel.Content = (InHouseRadio.IsChecked == true) ? "Machine ID" : "Company Name";
            if (_loaded)
            {
                SourceTextBox.Clear();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var (isValid, error, data) = Validators.ReadFormData(NameTextBox.Text, InvTextBox.Text, PriceTextBox.Text,
                MaxTextBox.Text, MinTextBox.Text);

            if (!isValid)
            {
                Validators.Fail(this, error);
                return;
            }

            var (sourceOk, sourceError) = Validators.ReadPartSource(InHouseRadio.IsChecked == true, SourceTextBox.Text);

            if (!sourceOk)
            {
                Validators.Fail(this, sourceError);
                return;
            }

            Part part = (InHouseRadio.IsChecked == true)
                ? new InHouse { MachineID = int.Parse(SourceTextBox.Text.Trim()) }
                : new OutSourced { CompanyName = SourceTextBox.Text.Trim() };

            part.Name = data.Name;
            part.InStock = data.InStock;
            part.Price = data.Price;
            part.Min = data.Min;
            part.Max = data.Max;

            Inventory.AddPart(part);
            DialogResult = true;
        }
    }
}