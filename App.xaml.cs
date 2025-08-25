using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.Services;
using System.Threading.Tasks;

namespace PersonalFinanceManager
{
    public sealed partial class App : Application
    {
        public static DataService DataService { get; } = new DataService();

        public App()
        {
            this.InitializeComponent();
        }

        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            await DataService.LoadAsync();
            Window window = new MainWindow();
            window.Activate();
        }
    }
}