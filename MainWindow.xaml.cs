using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace PersonalFinanceManager
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
            ContentFrame.Navigate(typeof(Views.DashboardPage));
        }

        private void MainNav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem selectedItem)
            {
                switch (selectedItem.Content)
                {
                    case "Dashboard":
                        ContentFrame.Navigate(typeof(Views.DashboardPage));
                        break;
                    case "Transactions":
                        ContentFrame.Navigate(typeof(Views.TransactionsPage));
                        break;
                    case "Reports":
                        ContentFrame.Navigate(typeof(Views.ReportsPage));
                        break;
                    case "Settings":
                        ContentFrame.Navigate(typeof(Views.SettingsPage));
                        break;
                }
            }
        }
    }
}
