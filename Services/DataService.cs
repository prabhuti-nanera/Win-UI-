using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading.Tasks;
using PersonalFinanceManager.Models;
using Windows.Storage;

namespace PersonalFinanceManager.Services
{
    public class DataService
    {
        public ObservableCollection<Transaction> Transactions { get; } = new ObservableCollection<Transaction>();

        private const string FileName = "transactions.json";

        public async Task LoadAsync()
        {
            try
            {
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile file = await localFolder.TryGetItemAsync(FileName) as StorageFile;
                if (file != null)
                {
                    string json = await FileIO.ReadTextAsync(file);
                    var loadedTransactions = JsonSerializer.Deserialize<ObservableCollection<Transaction>>(json);
                    if (loadedTransactions != null)
                    {
                        Transactions.Clear();
                        foreach (var t in loadedTransactions)
                        {
                            Transactions.Add(t);
                        }
                    }
                }
                else
                {
                    // Add initial data if no file exists
                    Transactions.Add(new Transaction
                    {
                        Id = 1,
                        IsIncome = true,
                        Description = "Salary",
                        Amount = 5000m,
                        Date = DateTime.Now,
                        Category = "Income"
                    });
                    Transactions.Add(new Transaction
                    {
                        Id = 2,
                        IsIncome = false,
                        Description = "Groceries",
                        Amount = -150m,
                        Date = DateTime.Now.AddDays(-1),
                        Category = "Expense"
                    });
                    await SaveAsync();
                }
            }
            catch (Exception)
            {
                // Handle load error (e.g., log or ignore)
            }
        }

        public async Task SaveAsync()
        {
            try
            {
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile file = await localFolder.CreateFileAsync(FileName, CreationCollisionOption.ReplaceExisting);
                string json = JsonSerializer.Serialize(Transactions);
                await FileIO.WriteTextAsync(file, json);
            }
            catch (Exception)
            {
                // Handle save error
            }
        }
    }
}