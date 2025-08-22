using System.Collections.ObjectModel;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.ViewModels
{
    public class DashboardViewModel
    {
        public ObservableCollection<Transaction> Transactions { get; } = new ObservableCollection<Transaction>();

        public DashboardViewModel()
        {
            Transactions.Add(new Transaction
            {
                Date = System.DateTime.Now,
                Description = "Salary",
                Amount = 5000.0m,
                Category = "Income"
            });
            Transactions.Add(new Transaction
            {
                Date = System.DateTime.Now.AddDays(-1),
                Description = "Groceries",
                Amount = -150.0m,
                Category = "Expense"
            });
        }
    }
}
