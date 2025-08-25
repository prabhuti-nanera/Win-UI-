using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.ViewModels;

namespace PersonalFinanceManager.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsViewModel ViewModel { get; set; }

        public SettingsPage()
        {
            this.InitializeComponent();
            ViewModel = new SettingsViewModel();
            this.DataContext = ViewModel;
        }
    }
}