using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MH1_HotelCore.Data;
using MH1_HotelCore.Models;

namespace fwpf_users.View
{
    public partial class FingerprintDevicesControl : UserControl
    {
        private HR_FingerprintDevices? editingDevice;   // ✅ حل CS8625

        public FingerprintDevicesControl()
        {
            InitializeComponent();
            LoadDevices();
            AddMode();
        }

        // ✅ تحميل الأجهزة من SQL
        private void LoadDevices()
        {
            try
            {
                using var db = new DatabaseContext();   // ✅ حل IDE0063

                var list = db.HR_FingerprintDevices
                             .OrderBy(d => d.DeviceID)
                             .ToList();

                DevicesGrid.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل الأجهزة:\n" + ex.Message);
            }
        }

        // ✅ وضع الإضافة
        private void AddMode()
        {
            editingDevice = null;

            FormTitle.Text = "إضافة جهاز بصمة جديد";
            TxtIP.Text = "";
            TxtPort.Text = "";
            TxtLocation.Text = "";
            ChkActive.IsChecked = true;
        }

        // ✅ وضع التعديل
        private void EditMode(HR_FingerprintDevices device)
        {
            editingDevice = device;

            FormTitle.Text = "تعديل جهاز بصمة";

            TxtIP.Text = device.DeviceIP;
            TxtPort.Text = device.Port.ToString();
            TxtLocation.Text = device.Location;
            ChkActive.IsChecked = device.IsActive;
        }

        private void AddMode_Click(object sender, RoutedEventArgs e)
        {
            AddMode();
        }

        private void EditMode_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is HR_FingerprintDevices device)
            {
                EditMode(device);
            }
            else
            {
                MessageBox.Show("من فضلك اختر جهازًا للتعديل");
            }
        }

        private void DeleteDevice_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is not HR_FingerprintDevices device)
            {
                MessageBox.Show("من فضلك اختر جهازًا للحذف");
                return;
            }

            if (MessageBox.Show("هل تريد حذف هذا الجهاز؟", "تأكيد", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                using var db = new DatabaseContext();

                db.HR_FingerprintDevices.Remove(device);
                db.SaveChanges();

                LoadDevices();
                AddMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message);
            }
        }

        private void SaveDevice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new DatabaseContext();

                if (editingDevice == null)
                {
                    var newDevice = new HR_FingerprintDevices
                    {
                        DeviceIP = TxtIP.Text,
                        Port = int.Parse(TxtPort.Text),
                        Location = TxtLocation.Text,
                        IsActive = ChkActive.IsChecked == true,
                        CreatedAt = DateTime.Now
                    };

                    db.HR_FingerprintDevices.Add(newDevice);
                }
                else
                {
                    var device = db.HR_FingerprintDevices
                                   .FirstOrDefault(d => d.DeviceID == editingDevice.DeviceID);

                    if (device != null)
                    {
                        device.DeviceIP = TxtIP.Text;
                        device.Port = int.Parse(TxtPort.Text);
                        device.Location = TxtLocation.Text;
                        device.IsActive = ChkActive.IsChecked == true;
                    }
                }

                db.SaveChanges();
                LoadDevices();
                AddMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحفظ:\n" + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            AddMode();
        }

        private void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            if (DevicesGrid.SelectedItem is not HR_FingerprintDevices device)
            {
                MessageBox.Show("من فضلك اختر جهازًا لاختبار الاتصال");
                return;
            }

            MessageBox.Show($"Testing connection to {device.DeviceIP}:{device.Port}");
        }
    }
}
