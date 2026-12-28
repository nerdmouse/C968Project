using System.Windows;
using C968Project.Models;

namespace C968Project
{
    public partial class ModifyPartFormWindow : Window
    {
        private readonly Part _original;
        private bool _loaded;

        public ModifyPartFormWindow(Part part)
        {
            InitializeComponent();
            _original = part;

            IdTextBox.Text = part.PartID.ToString();
            NameTextBox.Text = part.Name;
            InvTextBox.Text = part.InStock.ToString();
            PriceTextBox.Text = part.Price.ToString();
            MinTextBox.Text = part.Min.ToString();
            MaxTextBox.Text = part.Max.ToString();

            if (part is InHouse inHousePart)
            {
                InHouseRadio.IsChecked = true;
                SourceTextBox.Text = inHousePart.MachineID.ToString();
            }
            else if (part is OutSourced outPart)
            {
                OutsourcedRadio.IsChecked = true;
                SourceTextBox.Text = outPart.CompanyName;
            }

            SourceLabel.Content = (bool)(InHouseRadio.IsChecked == true) ? "Machine ID" : "Company Name";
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

            Part updated = (InHouseRadio.IsChecked == true)
                ? new InHouse { MachineID = int.Parse(SourceTextBox.Text.Trim()) }
                : new OutSourced { CompanyName = SourceTextBox.Text.Trim() };

            updated.Name = data.Name;
            updated.InStock = data.InStock;
            updated.Price = data.Price;
            updated.Min = data.Min;
            updated.Max = data.Max;

            Inventory.UpdatePart(_original.PartID, updated);
            DialogResult = true;
        }
    }
}