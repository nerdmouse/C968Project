using System.Globalization;
using System.Windows;

namespace C968Project
{
    /*
    */
    public static class Validators
    {
        public static (bool IsValid, string Error, FormData Data) ReadFormData(
                string name, string inStockText, string priceText, string maxText, string minText)
        {
            FormData data = new FormData();
            data.Name = (name ?? string.Empty).Trim();

            if (data.Name.Length == 0)
            {
                return (false, "Name cannot be blank.", data);
            }

            if (!int.TryParse((inStockText ?? string.Empty).Trim(), out int inStock) || inStock < 0)
            {
                return (false, "Inventory must be a whole number of 0 or greater.", data);
            }

            if (!int.TryParse((maxText ?? string.Empty).Trim(), out int max) || max < 0)
            {
                return (false, "Max must be a whole number of 0 or greater.", data);
            }

            if (!int.TryParse((minText ?? string.Empty).Trim(), out int min) || min < 0)
            {
                return (false, "Min must be a whole number of 0 or greater.", data);
            }

            if (!decimal.TryParse((priceText ?? string.Empty).Trim(), NumberStyles.Currency,
                              CultureInfo.CurrentCulture, out decimal price) || price < 0)
            {
                return (false, "Price must be a valid amount (numbers only, no letters).", data);
            }

            if (min > max)
            {
                return (false, $"Min ({min}) cannot be greater than Max ({max}).", data);
            }

            if (inStock < min || inStock > max)
            {
                return (false, $"Inventory ({inStock}) must be between Min ({min}) and Max ({max}).", data);
            }
            data.InStock = inStock;
            data.Price = price;
            data.Max = max;
            data.Min = min;
            return (true, string.Empty, data);
        }

        public static (bool IsValid, string Error) ReadPartSource(bool inHouseSelected, string sourceText)
        {
            string text = (sourceText ?? string.Empty).Trim();

            if (inHouseSelected && !int.TryParse(text, out _))
            {
                return (false, "Machine ID must be a whole number.");
            }

            if (!inHouseSelected && text.Length == 0)
            {
                return (false, "Company Name cannot be blank.");
            }

            return (true, string.Empty);
        }

        public static void Fail(Window owner, string message) => MessageBox.Show(owner, message, "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);

        public static bool Confirm(Window owner, string message, string title = "Please Confirm") => MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;

        public static void Info(Window owner, string message) => MessageBox.Show(owner, message, "Notice", MessageBoxButton.OK, MessageBoxImage.Information);
    }
    

}