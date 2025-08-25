using System.Collections.ObjectModel;
using System.Linq;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.ViewModels
{
    public class ReportsViewModel
    {
        public ObservableCollection<Transaction> Transactions => App.DataService.Transactions;

        public decimal TotalIncome => Transactions.Where(t => t.IsIncome).Sum(t => t.Amount);

        public decimal TotalExpense => Transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);

        public decimal Balance => TotalIncome + TotalExpense;

        public string TotalIncomeFormatted => $"Total Income: {TotalIncome:C}";

        public string TotalExpenseFormatted => $"Total Expense: {TotalExpense:C}";

        public string BalanceFormatted => $"Balance: {Balance:C}";

        public ReportsViewModel()
        {
        }
    }
}