using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.ViewModels;

namespace PersonalFinanceManager.Views
{
    public sealed partial class TransactionsPage : Page
    {
        private TransactionsViewModel ViewModel => (TransactionsViewModel)DataContext;

        public TransactionsPage()
        {
            this.InitializeComponent();
        }

        private void AddTransaction_Click(object sender, RoutedEventArgs e)
        {
            var newTransaction = new Transaction
            {
                Id = ViewModel.Transactions.Count + 1,
                Date = System.DateTime.Now,
                Description = "New Transaction",
                Amount = 100m,
                Category = "Misc",
                IsIncome = false
            };
            ViewModel.AddTransaction(newTransaction);
        }

        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedTransaction != null)
            {
                ViewModel.DeleteTransaction(ViewModel.SelectedTransaction);
            }
        }
    }
}
