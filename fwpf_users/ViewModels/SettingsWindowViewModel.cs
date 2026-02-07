using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using MH1_HotelCore;
using MH1_HotelCore.Data;
using MH1_HotelCore.Services;

namespace fwpf_users.ViewModels
{
    public class SettingsWindowViewModel
    {
        private readonly DeviceService _deviceService;

        public SettingsWindowViewModel()
        {
            var db = new DatabaseContext();
            _deviceService = new DeviceService(db);

            UsersCount = 350;
            OnlineCount = 72;
            ErrorsCount = 3;
            ResponseTime = "120 ms";

            SystemLogs = new ObservableCollection<SystemLogItem>
            {
                new() { CreatedAt = DateTime.Now.AddMinutes(-10), ActionType="System", ActionDetails="Start", Remarks="بدء تشغيل النظام", UserID=1 },
                new() { CreatedAt = DateTime.Now.AddMinutes(-5), ActionType="DB", ActionDetails="Warning", Remarks="بطء في استجابة قاعدة البيانات", UserID=1 },
                new() { CreatedAt = DateTime.Now, ActionType="Mail", ActionDetails="Error", Remarks="فشل في الاتصال بخدمة البريد", UserID=1 }
            };

            Devices = new ObservableCollection<DeviceItem>();

            LoadDevicesCommand = new RelayCommand(_ => LoadDevices());
            SaveDeviceCommand = new RelayCommand(_ => SaveSelectedDevice());

            LoadDevices();
        }

        public int UsersCount { get; set; }
        public int OnlineCount { get; set; }
        public int ErrorsCount { get; set; }
        public string ResponseTime { get; set; }

        public ObservableCollection<SystemLogItem> SystemLogs { get; set; }
        public ObservableCollection<DeviceItem> Devices { get; set; }

        public DeviceItem? SelectedDevice { get; set; }

        public ICommand LoadDevicesCommand { get; }
        public ICommand SaveDeviceCommand { get; }

        private void LoadDevices()
        {
            try
            {
                Devices.Clear();

                // ✅ مؤقتًا لحد ما تبعتلي DeviceService.cs
                Devices.Add(new DeviceItem { DeviceID = 1, DeviceIP = "192.168.1.10", Port = 4370, Location = "الاستقبال", IsActive = true });
                Devices.Add(new DeviceItem { DeviceID = 2, DeviceIP = "192.168.1.11", Port = 4370, Location = "المكتب الخلفي", IsActive = false });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء تحميل الأجهزة: {ex.Message}");
            }
        }

        private void SaveSelectedDevice()
        {
            if (SelectedDevice == null)
            {
                MessageBox.Show("من فضلك اختر جهاز للتعديل.");
                return;
            }

            try
            {
                // ✅ مؤقتًا لحد ما تبعتلي DeviceService.cs
                MessageBox.Show("تم حفظ التعديلات (محاكاة).");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء حفظ التعديلات: {ex.Message}");
            }
        }
    }

    public class SystemLogItem
    {
        public DateTime CreatedAt { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string ActionDetails { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public int UserID { get; set; }
    }

    public class DeviceItem
    {
        public int DeviceID { get; set; }
        public string DeviceIP { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;

        public RelayCommand(Action<object?> execute)
        {
            _execute = execute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => _execute(parameter);
    }
}
