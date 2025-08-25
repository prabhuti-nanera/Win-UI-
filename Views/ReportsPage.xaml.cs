using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.ViewModels;

namespace PersonalFinanceManager.Views
{
    public sealed partial class ReportsPage : Page
    {
        public ReportsViewModel ViewModel { get; set; }

        public ReportsPage()
        {
            this.InitializeComponent();
            ViewModel = new ReportsViewModel();
            this.DataContext = ViewModel;
        }
    }
}