namespace BankingApp
{
    public class BankService
    {
        private readonly Dictionary<string, BankAccount> _accounts = new(StringComparer.OrdinalIgnoreCase);

        public BankAccount CreateAccount(string holderName, string pin, decimal initialDeposit)
        {
            if (string.IsNullOrWhiteSpace(holderName))
                throw new ArgumentException("Please enter the account holder name.");
            if (pin.Length < 4 || !pin.All(char.IsDigit))
                throw new ArgumentException("PIN must be at least 4 digits.");
            if (initialDeposit < 0)
                throw new ArgumentException("Initial deposit cannot be negative.");

            string accNumber;
            do
            {
                accNumber = $"AC{Random.Shared.Next(100000, 999999)}";
            } while (_accounts.ContainsKey(accNumber));

            var account = new BankAccount
            {
                AccountNumber = accNumber,
                HolderName = holderName.Trim(),
                Pin = pin,
                Balance = initialDeposit
            };

            if (initialDeposit > 0)
            {
                account.Transactions.Add(new Transaction
                {
                    Type = TransactionType.Deposit,
                    Amount = initialDeposit,
                    BalanceAfter = account.Balance,
                    Note = "Initial deposit"
                });
            }

            _accounts[accNumber] = account;
            return account;
        }

        public BankAccount? GetAccount(string accountNumber) =>
            _accounts.TryGetValue(accountNumber.Trim(), out var acc) ? acc : null;

        public void Deposit(string accountNumber, decimal amount, string note = "")
        {
            var acc = RequireAccount(accountNumber);
            ValidateAmount(amount);

            acc.Balance += amount;
            acc.Transactions.Add(new Transaction
            {
                Type = TransactionType.Deposit,
                Amount = amount,
                BalanceAfter = acc.Balance,
                Note = string.IsNullOrWhiteSpace(note) ? "Deposit" : note.Trim()
            });
        }

        public void Withdraw(string accountNumber, string pin, decimal amount, string note = "")
        {
            var acc = RequireAccount(accountNumber);
            VerifyPin(acc, pin);
            ValidateAmount(amount);

            if (acc.Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            acc.Balance -= amount;
            acc.Transactions.Add(new Transaction
            {
                Type = TransactionType.Withdrawal,
                Amount = amount,
                BalanceAfter = acc.Balance,
                Note = string.IsNullOrWhiteSpace(note) ? "Withdrawal" : note.Trim()
            });
        }

        public void Transfer(string fromAccNo, string pin, string toAccNo, decimal amount)
        {
            if (string.Equals(fromAccNo.Trim(), toAccNo.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Cannot transfer to the same account.");

            var sender = RequireAccount(fromAccNo);
            var receiver = RequireAccount(toAccNo);
            VerifyPin(sender, pin);
            ValidateAmount(amount);

            if (sender.Balance < amount)
                throw new InvalidOperationException("Insufficient balance.");

            sender.Balance -= amount;
            receiver.Balance += amount;

            sender.Transactions.Add(new Transaction
            {
                Type = TransactionType.TransferOut,
                Amount = amount,
                BalanceAfter = sender.Balance,
                Note = $"Sent to {receiver.AccountNumber}"
            });

            receiver.Transactions.Add(new Transaction
            {
                Type = TransactionType.TransferIn,
                Amount = amount,
                BalanceAfter = receiver.Balance,
                Note = $"Received from {sender.AccountNumber}"
            });
        }

        private BankAccount RequireAccount(string accountNumber) =>
            GetAccount(accountNumber) ?? throw new KeyNotFoundException("Account not found.");

        private static void VerifyPin(BankAccount acc, string pin)
        {
            if (acc.Pin != pin)
                throw new UnauthorizedAccessException("Incorrect PIN.");
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");
        }
    }
}