using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace SmakLivery
{
    public class AddEditViewModel : INotifyPropertyChanged
    {
        public Device Device { get; init; }
        public ObservableCollection<Manufacturer> Manufacturers { get; } = new();
        public string SaveButtonText => Device.Id == 0 ? "Добавить устройство" : "Сохранить изменения";

        private Manufacturer? selectedManufacturer;
        public Manufacturer? SelectedManufacturer
        {
            get => selectedManufacturer;
            set
            {
                selectedManufacturer = value;
                if (value != null)
                {
                    ManufacturerCountry = value.Country;
                    ManufacturerSite = value.Site;
                    Device.ManufacturerId = value.Id;
                }
                OnPropertyChanged();
            }
        }

        private string manufacturerCountry = string.Empty;
        public string ManufacturerCountry
        {
            get => manufacturerCountry;
            set { manufacturerCountry = value; OnPropertyChanged(); }
        }

        private string manufacturerSite = string.Empty;
        public string ManufacturerSite
        {
            get => manufacturerSite;
            set { manufacturerSite = value; OnPropertyChanged(); }
        }

        public AddEditViewModel(DeviceWithManufacturer source)
        {
            Device = source.ToDevice();
            ManufacturerCountry = source.Country;
            ManufacturerSite = source.Site;

        }

        public async Task SaveAsync()
        {
            Validate();
            if (Device.Id == 0)
                await DbHelper.AddDeviceAsync(Device, ManufacturerCountry, ManufacturerSite);
            else
                await DbHelper.EditDeviceAsync(Device, ManufacturerCountry, ManufacturerSite);
        }

        public async Task LoadManufacturersAsync()
        {
            Manufacturers.Clear();
            foreach (var item in await DbHelper.GetManufacturersAsync())
            {
                Manufacturers.Add(item);
                if (item.Id == Device.ManufacturerId)
                    SelectedManufacturer = item;
            }
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Device.Model))
                throw new InvalidOperationException("Введите модель устройства.");
            if (Device.Price < 0)
                throw new InvalidOperationException("Цена не может быть отрицательной.");
            if (string.IsNullOrWhiteSpace(ManufacturerCountry))
                throw new InvalidOperationException("Введите страну производителя.");
            if (string.IsNullOrWhiteSpace(ManufacturerSite))
                throw new InvalidOperationException("Введите сайт производителя.");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
