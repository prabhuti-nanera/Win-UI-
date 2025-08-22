using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager.ViewModels
{
    public class TransactionsViewModel : INotifyPropertyChanged
    {
        private readonly DataService _dataService;
        public ObservableCollection<Transaction> Transactions => _dataService.Transactions;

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
            _dataService = new DataService();
        }

        public void AddTransaction(Transaction transaction)
        {
            _dataService.Transactions.Add(transaction);
            OnPropertyChanged(nameof(Transactions));
        }

        public void DeleteTransaction(Transaction transaction)
        {
            _dataService.Transactions.Remove(transaction);
            OnPropertyChanged(nameof(Transactions));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

