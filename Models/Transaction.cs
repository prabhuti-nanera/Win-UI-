using System;

namespace PersonalFinanceManager.Models
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";

        public string FormattedDate => Date.ToString("MM/dd/yyyy");
        public string AmountFormatted => Amount.ToString("C");
    }
}
