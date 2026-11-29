namespace BankingApp
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        TransferOut,
        TransferIn
    }

    public class Transaction
    {
        public string TransactionId { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
        public DateTime Date { get; set; } = DateTime.Now;
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Note { get; set; } = string.Empty;
    }

    public class BankAccount
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string HolderName { get; set; } = string.Empty;
        public string Pin { get; set; } = "1234";
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; } = new();
    }
}

