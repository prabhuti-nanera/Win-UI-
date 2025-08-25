using System;

namespace PersonalFinanceManager.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public bool IsIncome { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;

        public string FormattedDate => Date.ToString("MM/dd/yyyy");
        public string AmountFormatted => Amount.ToString("C");
    }
}