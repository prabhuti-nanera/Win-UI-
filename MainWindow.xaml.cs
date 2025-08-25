using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.Views;
using Microsoft.UI.Windowing;

namespace PersonalFinanceManager
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
            ContentFrame.Navigate(typeof(DashboardPage)); // Default page

            // Set minimum window size
            var appWindow = AppWindow;
            appWindow.SetPresenter(AppWindowPresenterKind.Default);
            appWindow.Resize(new Windows.Graphics.SizeInt32(800, 600));
            // Note: WinUI 3 does not natively support MinHeight/MinWidth; this is a workaround
        }

        private void MainNav_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
            }
            else
            {
                var item = args.InvokedItemContainer as NavigationViewItem;
                switch (item?.Content?.ToString())
                {
                    case "Dashboard":
                        ContentFrame.Navigate(typeof(DashboardPage));
                        break;
                    case "Transactions":
                        ContentFrame.Navigate(typeof(TransactionsPage));
                        break;
                    case "Reports":
                        ContentFrame.Navigate(typeof(ReportsPage));
                        break;
                    case "Settings":
                        ContentFrame.Navigate(typeof(SettingsPage));
                        break;
                }
            }
        }
    }
}