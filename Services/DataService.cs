using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using PersonalFinanceManager.Models;

namespace PersonalFinanceManager.Services
{
    public class DataService
    {
        public ObservableCollection<Transaction> Transactions { get; } = new ObservableCollection<Transaction>();

        public DataService()
        {
            // Sample demo data
            Transactions.Add(new Transaction
            {
                Id = 1,
                Date = DateTime.Now.AddDays(-3),
                Description = "Salary",
                Amount = 5000,
                Category = "Income",
                IsIncome = true
            });
            Transactions.Add(new Transaction
            {
                Id = 2,
                Date = DateTime.Now.AddDays(-1),
                Description = "Groceries",
                Amount = 150,
                Category = "Expense",
                IsIncome = false
            });
        }
    }
}