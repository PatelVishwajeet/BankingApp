namespace BankingApp
{
    public partial class Form1 : Form
    {
        private readonly BankService _bankService = new();
        private string _currentAccountNumber = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                var account = _bankService.CreateAccount(
                    txtHolderName.Text,
                    txtPin.Text,
                    0m);

                _currentAccountNumber = account.AccountNumber;
                RefreshBalanceLabel();

                MessageBox.Show(
                    $"Account Created!\nAccount Number: {account.AccountNumber}\nHolder: {account.HolderName}\nBalance: {account.Balance:N2}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentAccountNumber))
                    throw new InvalidOperationException("Create an account first.");

                _bankService.Deposit(_currentAccountNumber, ReadAmount());
                RefreshBalanceLabel();
                txtAmount.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_currentAccountNumber))
                    throw new InvalidOperationException("Create an account first.");

                _bankService.Withdraw(_currentAccountNumber, txtPin.Text, ReadAmount());
                RefreshBalanceLabel();
                txtAmount.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private decimal ReadAmount()
        {
            if (!decimal.TryParse(txtAmount.Text.Trim(), out var amount))
                throw new ArgumentException("Please enter a valid numeric amount.");
            return amount;
        }

        private void RefreshBalanceLabel()
        {
            if (string.IsNullOrWhiteSpace(_currentAccountNumber))
                return;

            var acc = _bankService.GetAccount(_currentAccountNumber);
            if (acc != null)
                lblBalance.Text = $"Balance: {acc.Balance:N2}";
        }
    }
}