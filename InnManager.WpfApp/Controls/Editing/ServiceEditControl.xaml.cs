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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InnManager.WpfApp.Controls.Editing
{
    /// <summary>
    /// Interaction logic for ServiceEditControl.xaml
    /// </summary>
    public partial class ServiceEditControl : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? SaveRequested;


        private string _serviceName = "";
        private string _desc = "";
        private decimal _price = 0m;
        private bool _isAvail = false;
        private Enums.ServiceCategory _category = Enums.ServiceCategory.Miscellaneous;



        public ServiceEditControl()
        {
            InitializeComponent();
            IsAvailableInput.ItemsSource = new string[] { "Yes", "No" };
        }

        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            if (NameInput.Text.IsWhiteSpace())
            {
                OpenDataInvalidWindow("Name is Invalid");
                return;
            }
            if (DescriptionInput.Text.IsWhiteSpace())
            {
                OpenDataInvalidWindow("Description is Invalid");
                return;
            }
            if (decimal.TryParse(PriceInput.Text, out decimal price) && price > 0)
            {




                if (DataContext is Services.Service service)
                {
                    if (IsAvailableInput.SelectedItem.ToString() == "Yes")
                    {
                        service.IsAvailable = true;
                    }
                    else { service.IsAvailable = false; }

                    service.Price = price;
                    SaveRequested?.Invoke(this, EventArgs.Empty);
                }
            }
            else { OpenDataInvalidWindow("Price is Invalid"); }
        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {
            ReassignValues();

            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        public void HandleOpenEditRequested(object? sender, EventArgs e)
        {
            InitializeValues();
            if (_isAvail)
            {
                IsAvailableInput.SelectedItem = "Yes";
            }
            else { IsAvailableInput.SelectedItem = "No"; }
        }

        public void InitializeValues()
        {
            if (DataContext is Services.Service serv)
            {
                _serviceName = serv.ServiceName;
                _price = serv.Price;
                _isAvail = serv.IsAvailable;
                _desc = serv.Description;
                _category = serv.Category;
            }
        }

        public void ReassignValues()
        {
            if (DataContext is Services.Service s)
            {
                s.ServiceName = _serviceName;
                s.Description = _desc;
                s.Price = _price;
                s.IsAvailable = _isAvail;
                s.Category = _category;
            }
        }

        private void OpenDataInvalidWindow(string text)
        {
            var diw = new Windows.DataInvalidWindow();
            diw.DescriptionBlock.Text = text;
            diw.ShowDialog();
        }
    }
}
