using System.Collections.ObjectModel;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.ViewModels
{
    public class ReportsViewModel
    {
        public ObservableCollection<Transaction> Transactions { get; }

        public ReportsViewModel()
        {
            // For demo, reuse existing data service transactions
            var dataService = new Services.DataService();
            Transactions = dataService.Transactions;
        }
    }
}
