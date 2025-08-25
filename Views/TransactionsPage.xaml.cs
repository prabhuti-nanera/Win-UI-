using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.ViewModels;
using System;

namespace PersonalFinanceManager.Views
{
    public sealed partial class TransactionsPage : Page
    {
        public TransactionsViewModel ViewModel { get; set; }

        public TransactionsPage()
        {
            this.InitializeComponent();
            ViewModel = new TransactionsViewModel();
            this.DataContext = ViewModel;
        }

        private async void AddTransaction_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialog = new ContentDialog
            {
                Title = "Add Transaction",
                PrimaryButtonText = "Add",
                SecondaryButtonText = "Cancel"
            };

            StackPanel panel = new StackPanel { Spacing = 8 };

            TextBox descriptionBox = new TextBox { Header = "Description" };
            panel.Children.Add(descriptionBox);

            NumberBox amountBox = new NumberBox { Header = "Amount" };
            panel.Children.Add(amountBox);

            DatePicker datePicker = new DatePicker { Header = "Date", Date = DateTimeOffset.Now };
            panel.Children.Add(datePicker);

            TextBox categoryBox = new TextBox { Header = "Category" };
            panel.Children.Add(categoryBox);

            ToggleSwitch isIncomeSwitch = new ToggleSwitch { Header = "Is Income" };
            panel.Children.Add(isIncomeSwitch);

            dialog.Content = panel;

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                var newTransaction = new Transaction
                {
                    Id = ViewModel.Transactions.Count + 1,
                    Description = descriptionBox.Text,
                    Amount = (decimal)amountBox.Value,
                    Date = datePicker.Date.DateTime,
                    Category = categoryBox.Text,
                    IsIncome = isIncomeSwitch.IsOn
                };
                ViewModel.AddTransaction(newTransaction);
            }
        }

        private async void EditSelected_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedTransaction != null)
            {
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Edit Transaction",
                    PrimaryButtonText = "Save",
                    SecondaryButtonText = "Cancel"
                };

                StackPanel panel = new StackPanel { Spacing = 8 };

                TextBox descriptionBox = new TextBox { Header = "Description", Text = ViewModel.SelectedTransaction.Description };
                panel.Children.Add(descriptionBox);

                NumberBox amountBox = new NumberBox { Header = "Amount", Value = (double)ViewModel.SelectedTransaction.Amount };
                panel.Children.Add(amountBox);

                DatePicker datePicker = new DatePicker { Header = "Date", Date = ViewModel.SelectedTransaction.Date };
                panel.Children.Add(datePicker);

                TextBox categoryBox = new TextBox { Header = "Category", Text = ViewModel.SelectedTransaction.Category };
                panel.Children.Add(categoryBox);

                ToggleSwitch isIncomeSwitch = new ToggleSwitch { Header = "Is Income", IsOn = ViewModel.SelectedTransaction.IsIncome };
                panel.Children.Add(isIncomeSwitch);

                dialog.Content = panel;

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    var updated = new Transaction
                    {
                        Id = ViewModel.SelectedTransaction.Id,
                        Description = descriptionBox.Text,
                        Amount = (decimal)amountBox.Value,
                        Date = datePicker.Date.DateTime,
                        Category = categoryBox.Text,
                        IsIncome = isIncomeSwitch.IsOn
                    };
                    ViewModel.UpdateTransaction(updated);
                }
            }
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