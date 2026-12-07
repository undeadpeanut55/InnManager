using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace InnManager.WpfApp.Windows
{
    /// <summary>
    /// Interaction logic for AddServiceWindow.xaml
    /// </summary>
    public partial class AddServiceWindow : Window
    {
        public AddServiceWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddServiceClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is InnManager.Hotels.Hotel hotel)
            {
                decimal price;

                if (!decimal.TryParse(PriceInput.Text, out price) || price <= 0m)
                {
                    OpenInvalidDataWindow("Invalid Price.");
                    return;
                }

                if (NameInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid Service Name.");
                    return;
                }

                var service = new InnManager.Services.Service()
                {
                    ServiceName = NameInput.Text,
                    Price = price,
                    Description = DescriptionInput.Text,
                    IsAvailable = AvailableInput.IsChecked ?? false,
                    Category = (InnManager.Enums.ServiceCategory)CategoryInput.SelectedItem
                };

                hotel.Services.Add(service);

            }
            else
            {
                OpenInvalidDataWindow("No Hotel Assigned.");
            }
            Close();
        }

        public void OpenInvalidDataWindow(string descriptionText)
        {
            var invalidDataWin = new DataInvalidWindow();
            invalidDataWin.DescriptionBlock.Text = descriptionText;
            invalidDataWin.ShowDialog();
        }

        public void HandleIncrementClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(PriceInput.Text, out decimal price) && price > 0m)
            {
                if (price < decimal.MaxValue)
                {
                    price++;
                }
                string priceString = price.ToString();
                if (priceString.Contains('.'))
                {
                    PriceInput.Text = priceString.Substring(0, priceString.IndexOf('.') + 1) + priceString.Substring(priceString.IndexOf('.') + 1, 2);
                }
                else
                {

                    PriceInput.Text = price.ToString();
                }
            }
            else
            {
                PriceInput.Text = "1.00";
            }
        }

        public void HandleDecrementClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(PriceInput.Text, out decimal price) && price > 1m)
            {
                price--;
                string priceString = price.ToString();
                if (priceString.Contains('.'))
                {
                    PriceInput.Text = priceString.Substring(0, priceString.IndexOf('.') + 1) + priceString.Substring(priceString.IndexOf('.') + 1, 2);
                }
                else
                {

                    PriceInput.Text = price.ToString();
                }
            }
            else
            {
                PriceInput.Text = "1.00";
            }
        }

    }
}
