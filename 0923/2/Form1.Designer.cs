namespace _2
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
            btnCalculate = new Button();
            lblResult = new Label();
            listBoxNumbers = new ListBox();
            chkAllowLeadingZero = new CheckBox();
            lblTitle = new Label();
            lblRange = new Label();
            SuspendLayout();
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft JhengHei UI", 9.5F);
            btnCalculate.Location = new Point(19, 71);
            btnCalculate.Margin = new Padding(2, 2, 2, 2);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(124, 30);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "開始計算符合個數";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold);
            lblResult.ForeColor = Color.DarkBlue;
            lblResult.Location = new Point(156, 77);
            lblResult.Margin = new Padding(2, 0, 2, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(134, 18);
            lblResult.TabIndex = 3;
            lblResult.Text = "請點擊按鈕開始計算";
            // 
            // listBoxNumbers
            // 
            listBoxNumbers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxNumbers.Font = new Font("Consolas", 10F);
            listBoxNumbers.FormattingEnabled = true;
            listBoxNumbers.Location = new Point(19, 134);
            listBoxNumbers.Margin = new Padding(2, 2, 2, 2);
            listBoxNumbers.Name = "listBoxNumbers";
            listBoxNumbers.Size = new Size(417, 259);
            listBoxNumbers.TabIndex = 5;
            listBoxNumbers.SelectedIndexChanged += listBoxNumbers_SelectedIndexChanged;
            // 
            // chkAllowLeadingZero
            // 
            chkAllowLeadingZero.AutoSize = true;
            chkAllowLeadingZero.Checked = true;
            chkAllowLeadingZero.CheckState = CheckState.Checked;
            chkAllowLeadingZero.Location = new Point(19, 43);
            chkAllowLeadingZero.Margin = new Padding(2, 2, 2, 2);
            chkAllowLeadingZero.Name = "chkAllowLeadingZero";
            chkAllowLeadingZero.Size = new Size(165, 19);
            chkAllowLeadingZero.TabIndex = 1;
            chkAllowLeadingZero.Text = "允許開頭為 0 (例如: 0123)";
            chkAllowLeadingZero.UseVisualStyleBackColor = true;
            chkAllowLeadingZero.CheckedChanged += chkAllowLeadingZero_CheckedChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 12);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(254, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "猜AB數字遊戲 - 有效四位數計算器";
            // 
            // lblRange
            // 
            lblRange.AutoSize = true;
            lblRange.ForeColor = Color.DimGray;
            lblRange.Location = new Point(19, 109);
            lblRange.Margin = new Padding(2, 0, 2, 0);
            lblRange.Name = "lblRange";
            lblRange.Size = new Size(268, 15);
            lblRange.TabIndex = 4;
            lblRange.Text = "搜尋範圍: 100 ~ 9999 (格式化為四位數字串判斷)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 426);
            Controls.Add(lblTitle);
            Controls.Add(chkAllowLeadingZero);
            Controls.Add(btnCalculate);
            Controls.Add(lblResult);
            Controls.Add(lblRange);
            Controls.Add(listBoxNumbers);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "猜AB數字遊戲 - 有效四位數計算";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private CheckBox chkAllowLeadingZero;
        private Button btnCalculate;
        private Label lblResult;
        private Label lblRange;
        private ListBox listBoxNumbers;
    }
}
