namespace BankingApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtHolderName = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            label2 = new Label();
            txtPin = new TextBox();
            btnCreateAccount = new Button();
            radioButton1 = new RadioButton();
            lblBalance = new Label();
            label3 = new Label();
            txtAmount = new TextBox();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 41);
            label1.Name = "label1";
            label1.Size = new Size(122, 25);
            label1.TabIndex = 0;
            label1.Text = "Holder Name:";
            // 
            // txtHolderName
            // 
            txtHolderName.Location = new Point(189, 41);
            txtHolderName.Name = "txtHolderName";
            txtHolderName.Size = new Size(150, 31);
            txtHolderName.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 112);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 3;
            label2.Text = "PIN:";
            label2.Click += label2_Click;
            // 
            // txtPin
            // 
            txtPin.Location = new Point(189, 109);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(150, 31);
            txtPin.TabIndex = 4;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.Location = new Point(52, 168);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(174, 34);
            btnCreateAccount.TabIndex = 5;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(774, 303);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(141, 29);
            radioButton1.TabIndex = 6;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(71, 244);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(114, 25);
            lblBalance.TabIndex = 7;
            lblBalance.Text = "Balance: 0.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(86, 303);
            label3.Name = "label3";
            label3.Size = new Size(81, 25);
            label3.TabIndex = 8;
            label3.Text = "Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(189, 297);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(150, 31);
            txtAmount.TabIndex = 9;
            // 
            // btnDeposit
            // 
            btnDeposit.Location = new Point(55, 378);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(112, 34);
            btnDeposit.TabIndex = 10;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = true;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.Location = new Point(59, 452);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(112, 34);
            btnWithdraw.TabIndex = 11;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 532);
            Controls.Add(btnWithdraw);
            Controls.Add(btnDeposit);
            Controls.Add(txtAmount);
            Controls.Add(label3);
            Controls.Add(lblBalance);
            Controls.Add(radioButton1);
            Controls.Add(btnCreateAccount);
            Controls.Add(txtPin);
            Controls.Add(label2);
            Controls.Add(txtHolderName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHolderName;
        private ContextMenuStrip contextMenuStrip1;
        private Label label2;
        private TextBox txtPin;
        private Button btnCreateAccount;
        private RadioButton radioButton1;
        private Label lblBalance;
        private Label label3;
        private TextBox txtAmount;
        private Button btnDeposit;
        private Button btnWithdraw;
    }
}
