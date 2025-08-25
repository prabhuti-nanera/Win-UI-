using PersonalFinanceManager.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PersonalFinanceManager.ViewModels
{
    public class TransactionsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Transaction> Transactions => App.DataService.Transactions;

        private Transaction? _selectedTransaction;
        public Transaction? SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                if (_selectedTransaction != value)
                {
                    _selectedTransaction = value;
                    OnPropertyChanged();
                }
            }
        }

        public TransactionsViewModel()
        {
        }

        public async void AddTransaction(Transaction transaction)
        {
            App.DataService.Transactions.Add(transaction);
            OnPropertyChanged(nameof(Transactions));
            await App.DataService.SaveAsync();
        }

        public async void DeleteTransaction(Transaction transaction)
        {
            App.DataService.Transactions.Remove(transaction);
            OnPropertyChanged(nameof(Transactions));
            await App.DataService.SaveAsync();
        }

        public async void UpdateTransaction(Transaction updatedTransaction)
        {
            var existing = Transactions.FirstOrDefault(t => t.Id == updatedTransaction.Id);
            if (existing != null)
            {
                existing.Description = updatedTransaction.Description;
                existing.Amount = updatedTransaction.Amount;
                existing.Date = updatedTransaction.Date;
                existing.Category = updatedTransaction.Category;
                existing.IsIncome = updatedTransaction.IsIncome;
                OnPropertyChanged(nameof(Transactions));
                await App.DataService.SaveAsync();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}