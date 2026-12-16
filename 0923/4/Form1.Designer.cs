namespace _4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpSecret = new GroupBox();
            btnStartGame = new Button();
            btnRandomSecret = new Button();
            txtSecret = new TextBox();
            lblSecretTip = new Label();
            grpGame = new GroupBox();
            lblStatus = new Label();
            btnAuto = new Button();
            btnStep = new Button();
            lblRemaining = new Label();
            lblCurrentGuess = new Label();
            lstHistory = new ListBox();
            lstCandidates = new ListBox();
            lblHistory = new Label();
            lblCandidates = new Label();
            grpSecret.SuspendLayout();
            grpGame.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 12);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(357, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bulls & Cows 電腦應戰演示 (ComputerGuessAB)";
            // 
            // grpSecret
            // 
            grpSecret.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSecret.Controls.Add(btnStartGame);
            grpSecret.Controls.Add(btnRandomSecret);
            grpSecret.Controls.Add(txtSecret);
            grpSecret.Controls.Add(lblSecretTip);
            grpSecret.Font = new Font("Microsoft JhengHei UI", 9.5F);
            grpSecret.Location = new Point(16, 39);
            grpSecret.Margin = new Padding(2, 2, 2, 2);
            grpSecret.Name = "grpSecret";
            grpSecret.Padding = new Padding(2, 2, 2, 2);
            grpSecret.Size = new Size(576, 59);
            grpSecret.TabIndex = 1;
            grpSecret.TabStop = false;
            grpSecret.Text = "1. 設定題目謎底";
            // 
            // btnStartGame
            // 
            btnStartGame.BackColor = Color.LightSteelBlue;
            btnStartGame.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            btnStartGame.Location = new Point(373, 21);
            btnStartGame.Margin = new Padding(2, 2, 2, 2);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(124, 27);
            btnStartGame.TabIndex = 3;
            btnStartGame.Text = "開始 / 重置遊戲";
            btnStartGame.UseVisualStyleBackColor = false;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // btnRandomSecret
            // 
            btnRandomSecret.Location = new Point(241, 21);
            btnRandomSecret.Margin = new Padding(2, 2, 2, 2);
            btnRandomSecret.Name = "btnRandomSecret";
            btnRandomSecret.Size = new Size(117, 27);
            btnRandomSecret.TabIndex = 2;
            btnRandomSecret.Text = "隨機設定謎底";
            btnRandomSecret.UseVisualStyleBackColor = true;
            btnRandomSecret.Click += btnRandomSecret_Click;
            // 
            // txtSecret
            // 
            txtSecret.Font = new Font("Consolas", 11F, FontStyle.Bold);
            txtSecret.Location = new Point(136, 23);
            txtSecret.Margin = new Padding(2, 2, 2, 2);
            txtSecret.MaxLength = 4;
            txtSecret.Name = "txtSecret";
            txtSecret.Size = new Size(90, 25);
            txtSecret.TabIndex = 1;
            txtSecret.Text = "3840";
            // 
            // lblSecretTip
            // 
            lblSecretTip.AutoSize = true;
            lblSecretTip.Location = new Point(12, 26);
            lblSecretTip.Margin = new Padding(2, 0, 2, 0);
            lblSecretTip.Name = "lblSecretTip";
            lblSecretTip.Size = new Size(128, 17);
            lblSecretTip.TabIndex = 0;
            lblSecretTip.Text = "請輸入目標四位數字:";
            // 
            // grpGame
            // 
            grpGame.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpGame.Controls.Add(lblStatus);
            grpGame.Controls.Add(btnAuto);
            grpGame.Controls.Add(btnStep);
            grpGame.Controls.Add(lblRemaining);
            grpGame.Controls.Add(lblCurrentGuess);
            grpGame.Font = new Font("Microsoft JhengHei UI", 9.5F);
            grpGame.Location = new Point(16, 107);
            grpGame.Margin = new Padding(2, 2, 2, 2);
            grpGame.Name = "grpGame";
            grpGame.Padding = new Padding(2, 2, 2, 2);
            grpGame.Size = new Size(576, 87);
            grpGame.TabIndex = 2;
            grpGame.TabStop = false;
            grpGame.Text = "2. 電腦應戰控制";
            grpGame.Enter += grpGame_Enter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Location = new Point(296, 54);
            lblStatus.Margin = new Padding(2, 0, 2, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(170, 18);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "狀態: 請點擊「開始遊戲」";
            // 
            // btnAuto
            // 
            btnAuto.Enabled = false;
            btnAuto.Location = new Point(140, 49);
            btnAuto.Margin = new Padding(2, 2, 2, 2);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(132, 28);
            btnAuto.TabIndex = 3;
            btnAuto.Text = "自動猜到猜中 (Auto)";
            btnAuto.UseVisualStyleBackColor = true;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnStep
            // 
            btnStep.Enabled = false;
            btnStep.Location = new Point(12, 49);
            btnStep.Margin = new Padding(2, 2, 2, 2);
            btnStep.Name = "btnStep";
            btnStep.Size = new Size(117, 28);
            btnStep.TabIndex = 2;
            btnStep.Text = "電腦猜下一步 (Step)";
            btnStep.UseVisualStyleBackColor = true;
            btnStep.Click += btnStep_Click;
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Microsoft JhengHei UI", 10F);
            lblRemaining.ForeColor = Color.DarkBlue;
            lblRemaining.Location = new Point(296, 22);
            lblRemaining.Margin = new Padding(2, 0, 2, 0);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(135, 18);
            lblRemaining.TabIndex = 1;
            lblRemaining.Text = "候選池剩餘: 5040 個";
            // 
            // lblCurrentGuess
            // 
            lblCurrentGuess.AutoSize = true;
            lblCurrentGuess.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            lblCurrentGuess.Location = new Point(12, 22);
            lblCurrentGuess.Margin = new Padding(2, 0, 2, 0);
            lblCurrentGuess.Name = "lblCurrentGuess";
            lblCurrentGuess.Size = new Size(183, 18);
            lblCurrentGuess.TabIndex = 0;
            lblCurrentGuess.Text = "本次猜測: ----  |  結果: -A-B";
            // 
            // lstHistory
            // 
            lstHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstHistory.Font = new Font("Consolas", 10F);
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(16, 221);
            lstHistory.Margin = new Padding(2, 2, 2, 2);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(359, 214);
            lstHistory.TabIndex = 3;
            // 
            // lstCandidates
            // 
            lstCandidates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstCandidates.Font = new Font("Consolas", 10F);
            lstCandidates.FormattingEnabled = true;
            lstCandidates.Location = new Point(385, 221);
            lstCandidates.Margin = new Padding(2, 2, 2, 2);
            lstCandidates.Name = "lstCandidates";
            lstCandidates.Size = new Size(207, 214);
            lstCandidates.TabIndex = 4;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lblHistory.Location = new Point(16, 201);
            lblHistory.Margin = new Padding(2, 0, 2, 0);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(89, 17);
            lblHistory.TabIndex = 5;
            lblHistory.Text = "歷次猜測過程:";
            // 
            // lblCandidates
            // 
            lblCandidates.AutoSize = true;
            lblCandidates.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Bold);
            lblCandidates.Location = new Point(385, 201);
            lblCandidates.Margin = new Padding(2, 0, 2, 0);
            lblCandidates.Name = "lblCandidates";
            lblCandidates.Size = new Size(89, 17);
            lblCandidates.TabIndex = 6;
            lblCandidates.Text = "剩餘候選清單:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 458);
            Controls.Add(lblCandidates);
            Controls.Add(lblHistory);
            Controls.Add(lstCandidates);
            Controls.Add(lstHistory);
            Controls.Add(grpGame);
            Controls.Add(grpSecret);
            Controls.Add(lblTitle);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bulls & Cows 電腦應戰 (ComputerGuessAB)";
            grpSecret.ResumeLayout(false);
            grpSecret.PerformLayout();
            grpGame.ResumeLayout(false);
            grpGame.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpSecret;
        private TextBox txtSecret;
        private Label lblSecretTip;
        private Button btnStartGame;
        private Button btnRandomSecret;
        private GroupBox grpGame;
        private Label lblCurrentGuess;
        private Button btnAuto;
        private Button btnStep;
        private Label lblRemaining;
        private Label lblStatus;
        private ListBox lstHistory;
        private ListBox lstCandidates;
        private Label lblHistory;
        private Label lblCandidates;
    }
}
