using System.Windows;
using fwpf_users.ViewModels;

namespace fwpf_users.View
{
    public partial class QualityWindow : Window
    {
        public QualityWindow()
        {
            InitializeComponent();
            DataContext = new QualityViewModel();
        }
    }
}
