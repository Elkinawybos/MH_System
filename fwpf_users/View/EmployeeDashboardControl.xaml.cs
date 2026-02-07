using fwpf_users.ViewModels;
using System.Windows.Controls;

namespace fwpf_users.View
{
    public partial class EmployeeDashboardControl : UserControl
    {
        public EmployeeDashboardControl()
        {
            InitializeComponent();
            DataContext = new EmployeeDashboardViewModel();
        }
    }
}