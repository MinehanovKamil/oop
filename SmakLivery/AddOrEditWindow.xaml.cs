using System;
using System.Windows;

namespace SmakLivery
{
    public partial class AddOrEditWindow : Window
    {
        private readonly AddEditViewModel viewModel;
        public bool ResultOk { get; private set; }

        public AddOrEditWindow(DeviceWithManufacturer device)
        {
            InitializeComponent();
            viewModel = new AddEditViewModel(device);
            DataContext = viewModel;
            Loaded += async (_, _) => await viewModel.LoadManufacturersAsync();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await viewModel.SaveAsync();
                ResultOk = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ResultOk = false;
            Close();
        }
    }
}
