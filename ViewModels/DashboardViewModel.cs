using System.Collections.ObjectModel;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.ViewModels
{
    public class DashboardViewModel
    {
        public ObservableCollection<Transaction> Transactions => App.DataService.Transactions;

        public DashboardViewModel()
        {
        }
    }
}