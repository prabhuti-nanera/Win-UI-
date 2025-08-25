using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.ViewModels;

namespace PersonalFinanceManager.Views
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardViewModel ViewModel { get; set; }

        public DashboardPage()
        {
            this.InitializeComponent();
            ViewModel = new DashboardViewModel();
            this.DataContext = ViewModel;
        }
    }
}