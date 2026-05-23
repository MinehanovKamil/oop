using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace SmakLivery
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DeviceWithManufacturer> Devices { get; } = new();
        public ObservableCollection<int> PageSizes { get; } = new() { 10, 20, 50 };
        public ObservableCollection<SortOption> SortOptions { get; } = new()
        {
            new SortOption { Title = "ID по возрастанию", Sql = "d.id ASC" },
            new SortOption { Title = "ID по убыванию", Sql = "d.id DESC" },
            new SortOption { Title = "Модель А-Я", Sql = "d.model ASC" },
            new SortOption { Title = "Модель Я-А", Sql = "d.model DESC" },
            new SortOption { Title = "Цена по возрастанию", Sql = "d.price ASC" },
            new SortOption { Title = "Цена по убыванию", Sql = "d.price DESC" },
            new SortOption { Title = "Страна А-Я", Sql = "m.country ASC" },
            new SortOption { Title = "Страна Я-А", Sql = "m.country DESC" }
        };

        private DeviceWithManufacturer? selectedDevice;
        public DeviceWithManufacturer? SelectedDevice
        {
            get => selectedDevice;
            set { selectedDevice = value; OnPropertyChanged(); }
        }

        private string searchText = string.Empty;
        public string SearchText
        {
            get => searchText;
            set { searchText = value; OnPropertyChanged(); }
        }

        private int page = 1;
        public int Page
        {
            get => page;
            set { page = Math.Max(1, value); OnPropertyChanged(); OnPropertyChanged(nameof(PageInfo)); }
        }

        private int pageSize = 10;
        public int PageSize
        {
            get => pageSize;
            set { pageSize = value; Page = 1; OnPropertyChanged(); }
        }

        private int totalCount;
        public int TotalCount
        {
            get => totalCount;
            set { totalCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPages)); OnPropertyChanged(nameof(PageInfo)); }
        }

        private SortOption selectedSort;
        public SortOption SelectedSort
        {
            get => selectedSort;
            set { selectedSort = value; OnPropertyChanged(); }
        }

        public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
        public string PageInfo => $"Страница {Page} из {TotalPages}. Всего записей: {TotalCount}";

        public RelayCommand SearchCommand { get; }
        public RelayCommand ClearSearchCommand { get; }
        public RelayCommand AddDeviceCommand { get; }
        public RelayCommand EditDeviceCommand { get; }
        public RelayCommand DeleteDeviceCommand { get; }
        public RelayCommand NextPageCommand { get; }
        public RelayCommand PrevPageCommand { get; }
        public RelayCommand RefreshCommand { get; }
        public RelayCommand ManufacturersCommand { get; }

        public MainViewModel()
        {
            selectedSort = SortOptions[0];
            SearchCommand = new RelayCommand(async _ => { Page = 1; await LoadDevicesAsync(); });
            ClearSearchCommand = new RelayCommand(async _ => { SearchText = string.Empty; Page = 1; await LoadDevicesAsync(); });
            RefreshCommand = new RelayCommand(async _ => await LoadDevicesAsync());
            NextPageCommand = new RelayCommand(async _ => { if (Page < TotalPages) { Page++; await LoadDevicesAsync(); } });
            PrevPageCommand = new RelayCommand(async _ => { if (Page > 1) { Page--; await LoadDevicesAsync(); } });

            AddDeviceCommand = new RelayCommand(async _ =>
            {
                var wnd = new AddOrEditWindow(new DeviceWithManufacturer { Country = "", Site = "" });
                wnd.Owner = Application.Current.MainWindow;
                wnd.ShowDialog();
                if (wnd.ResultOk) await LoadDevicesAsync();
            });

            EditDeviceCommand = new RelayCommand(async _ =>
            {
                if (SelectedDevice == null) return;
                var wnd = new AddOrEditWindow(SelectedDevice);
                wnd.Owner = Application.Current.MainWindow;
                wnd.ShowDialog();
                if (wnd.ResultOk) await LoadDevicesAsync();
            }, _ => SelectedDevice != null);

            DeleteDeviceCommand = new RelayCommand(async _ =>
            {
                if (SelectedDevice == null) return;
                if (MessageBox.Show("Удалить выбранное устройство?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    await DbHelper.DeleteDeviceByIdAsync(SelectedDevice.Id);
                    await LoadDevicesAsync();
                }
            }, _ => SelectedDevice != null);

            ManufacturersCommand = new RelayCommand(_ =>
            {
                var wnd = new ManufacturersWindow();
                wnd.Owner = Application.Current.MainWindow;
                wnd.ShowDialog();
            });
        }

        public async Task LoadDevicesAsync()
        {
            try
            {
                TotalCount = await DbHelper.GetDevicesCountAsync(SearchText);
                if (Page > TotalPages) Page = TotalPages;
                Devices.Clear();
                foreach (var item in await DbHelper.GetDevicesAsync(SearchText, SelectedSort.Sql, Page, PageSize))
                    Devices.Add(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
