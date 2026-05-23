using System;
using System.Windows;

namespace SmakLivery
{
    public partial class ManufacturersWindow : Window
    {
        private readonly ManufacturersViewModel viewModel = new();

        public ManufacturersWindow()
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await viewModel.LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
