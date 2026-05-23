using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace SmakLivery
{
    public class ManufacturersViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Manufacturer> Manufacturers { get; } = new();

        private Manufacturer? selectedManufacturer;
        public Manufacturer? SelectedManufacturer
        {
            get => selectedManufacturer;
            set
            {
                selectedManufacturer = value;
                if (value != null)
                {
                    Country = value.Country;
                    Site = value.Site;
                }
                OnPropertyChanged();
            }
        }

        private string country = string.Empty;
        public string Country
        {
            get => country;
            set { country = value; OnPropertyChanged(); }
        }

        private string site = string.Empty;
        public string Site
        {
            get => site;
            set { site = value; OnPropertyChanged(); }
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ClearCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public ManufacturersViewModel()
        {
            AddCommand = new RelayCommand(async _ =>
            {
                Validate();
                await DbHelper.AddManufacturerAsync(new Manufacturer { Country = Country, Site = Site });
                ClearForm();
                await LoadAsync();
            });

            EditCommand = new RelayCommand(async _ =>
            {
                if (SelectedManufacturer == null) return;
                Validate();
                SelectedManufacturer.Country = Country;
                SelectedManufacturer.Site = Site;
                await DbHelper.EditManufacturerAsync(SelectedManufacturer);
                await LoadAsync();
            }, _ => SelectedManufacturer != null);

            DeleteCommand = new RelayCommand(async _ =>
            {
                if (SelectedManufacturer == null) return;
                try
                {
                    if (MessageBox.Show("Удалить производителя? Если к нему привязаны устройства, удаление будет запрещено.", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        await DbHelper.DeleteManufacturerByIdAsync(SelectedManufacturer.Id);
                        ClearForm();
                        await LoadAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Производитель не удалён", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }, _ => SelectedManufacturer != null);

            ClearCommand = new RelayCommand(_ => ClearForm());
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        }

        public async Task LoadAsync()
        {
            Manufacturers.Clear();
            foreach (var item in await DbHelper.GetManufacturersAsync())
                Manufacturers.Add(item);
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Country)) throw new InvalidOperationException("Введите страну.");
            if (string.IsNullOrWhiteSpace(Site)) throw new InvalidOperationException("Введите сайт.");
        }

        private void ClearForm()
        {
            SelectedManufacturer = null;
            Country = string.Empty;
            Site = string.Empty;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
