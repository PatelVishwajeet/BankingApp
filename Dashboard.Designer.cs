namespace BankingApp
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnNewAccount = new Button();
            btnTransaction = new Button();
            btnViewAccounts = new Button();
            Exit = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnNewAccount
            // 
            btnNewAccount.Location = new Point(100, 30);
            btnNewAccount.Name = "btnNewAccount";
            btnNewAccount.Size = new Size(112, 34);
            btnNewAccount.TabIndex = 0;
            btnNewAccount.Text = "Create Account";
            btnNewAccount.UseVisualStyleBackColor = true;
            // 
            // btnTransaction
            // 
            btnTransaction.Location = new Point(100, 98);
            btnTransaction.Name = "btnTransaction";
            btnTransaction.Size = new Size(112, 34);
            btnTransaction.TabIndex = 1;
            btnTransaction.Text = "Deposit";
            btnTransaction.UseVisualStyleBackColor = true;
            // 
            // btnViewAccounts
            // 
            btnViewAccounts.Location = new Point(100, 164);
            btnViewAccounts.Name = "btnViewAccounts";
            btnViewAccounts.Size = new Size(112, 34);
            btnViewAccounts.TabIndex = 2;
            btnViewAccounts.Text = " View All Accounts";
            btnViewAccounts.UseVisualStyleBackColor = true;
            // 
            // Exit
            // 
            Exit.Location = new Point(100, 228);
            Exit.Name = "Exit";
            Exit.Size = new Size(112, 34);
            Exit.TabIndex = 3;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Exit);
            Controls.Add(btnViewAccounts);
            Controls.Add(btnTransaction);
            Controls.Add(btnNewAccount);
            Name = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnNewAccount;
        private Button btnTransaction;
        private Button btnViewAccounts;
        private Button Exit;
        private ErrorProvider errorProvider1;
    }
}