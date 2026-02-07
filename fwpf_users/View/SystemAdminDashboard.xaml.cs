using System.Windows.Controls;
using fwpf_users.ViewModels;

namespace fwpf_users.View
{
    public partial class SystemAdminDashboard : UserControl
    {
        public SystemAdminDashboard()
        {
            InitializeComponent();
            DataContext = new SystemAdminDashboardViewModel();
        }
    }
}
