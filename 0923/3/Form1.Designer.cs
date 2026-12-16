namespace _3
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
            btnGenerate = new Button();
            lblCount = new Label();
            listBoxCandidates = new ListBox();
            grpAdd = new GroupBox();
            chkValidate = new CheckBox();
            btnAddValue = new Button();
            txtAddValue = new TextBox();
            lblAdd = new Label();
            grpRemove = new GroupBox();
            btnClear = new Button();
            btnRemoveSelected = new Button();
            btnRemoveValue = new Button();
            txtRemoveValue = new TextBox();
            lblInput = new Label();
            lblStatus = new Label();
            grpAdd.SuspendLayout();
            grpRemove.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 12);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(332, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "猜AB數字遊戲 - 候選數字管理 (List<string>)";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Bold);
            btnGenerate.Location = new Point(19, 41);
            btnGenerate.Margin = new Padding(2, 2, 2, 2);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(187, 30);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "產生所有有效數字 (放入 List)";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft JhengHei UI", 10.5F);
            lblCount.ForeColor = Color.DarkBlue;
            lblCount.Location = new Point(218, 47);
            lblCount.Margin = new Padding(2, 0, 2, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(155, 18);
            lblCount.TabIndex = 2;
            lblCount.Text = "目前 List 元素數量: 0 個";
            // 
            // listBoxCandidates
            // 
            listBoxCandidates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxCandidates.Font = new Font("Consolas", 10F);
            listBoxCandidates.FormattingEnabled = true;
            listBoxCandidates.Location = new Point(19, 83);
            listBoxCandidates.Margin = new Padding(2, 2, 2, 2);
            listBoxCandidates.Name = "listBoxCandidates";
            listBoxCandidates.Size = new Size(188, 349);
            listBoxCandidates.TabIndex = 3;
            // 
            // grpAdd
            // 
            grpAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpAdd.Controls.Add(chkValidate);
            grpAdd.Controls.Add(btnAddValue);
            grpAdd.Controls.Add(txtAddValue);
            grpAdd.Controls.Add(lblAdd);
            grpAdd.Font = new Font("Microsoft JhengHei UI", 9.5F);
            grpAdd.Location = new Point(218, 83);
            grpAdd.Margin = new Padding(2, 2, 2, 2);
            grpAdd.Name = "grpAdd";
            grpAdd.Padding = new Padding(2, 2, 2, 2);
            grpAdd.Size = new Size(288, 91);
            grpAdd.TabIndex = 4;
            grpAdd.TabStop = false;
            grpAdd.Text = "新增元素至 List (list.Add)";
            // 
            // chkValidate
            // 
            chkValidate.AutoSize = true;
            chkValidate.Checked = true;
            chkValidate.CheckState = CheckState.Checked;
            chkValidate.Font = new Font("Microsoft JhengHei UI", 8.5F);
            chkValidate.Location = new Point(12, 63);
            chkValidate.Margin = new Padding(2, 2, 2, 2);
            chkValidate.Name = "chkValidate";
            chkValidate.Size = new Size(188, 19);
            chkValidate.TabIndex = 3;
            chkValidate.Text = "驗證規則 (4位數且數字不重複)";
            chkValidate.UseVisualStyleBackColor = true;
            // 
            // btnAddValue
            // 
            btnAddValue.Location = new Point(124, 32);
            btnAddValue.Margin = new Padding(2, 2, 2, 2);
            btnAddValue.Name = "btnAddValue";
            btnAddValue.Size = new Size(148, 25);
            btnAddValue.TabIndex = 2;
            btnAddValue.Text = "新增 (list.Add)";
            btnAddValue.UseVisualStyleBackColor = true;
            btnAddValue.Click += btnAddValue_Click;
            // 
            // txtAddValue
            // 
            txtAddValue.Font = new Font("Consolas", 10.5F);
            txtAddValue.Location = new Point(12, 33);
            txtAddValue.Margin = new Padding(2, 2, 2, 2);
            txtAddValue.MaxLength = 4;
            txtAddValue.Name = "txtAddValue";
            txtAddValue.Size = new Size(102, 24);
            txtAddValue.TabIndex = 1;
            // 
            // lblAdd
            // 
            lblAdd.AutoSize = true;
            lblAdd.Location = new Point(12, 16);
            lblAdd.Margin = new Padding(2, 0, 2, 0);
            lblAdd.Name = "lblAdd";
            lblAdd.Size = new Size(102, 17);
            lblAdd.TabIndex = 0;
            lblAdd.Text = "輸入要新增的數:";
            // 
            // grpRemove
            // 
            grpRemove.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpRemove.Controls.Add(btnClear);
            grpRemove.Controls.Add(btnRemoveSelected);
            grpRemove.Controls.Add(btnRemoveValue);
            grpRemove.Controls.Add(txtRemoveValue);
            grpRemove.Controls.Add(lblInput);
            grpRemove.Font = new Font("Microsoft JhengHei UI", 9.5F);
            grpRemove.Location = new Point(218, 182);
            grpRemove.Margin = new Padding(2, 2, 2, 2);
            grpRemove.Name = "grpRemove";
            grpRemove.Padding = new Padding(2, 2, 2, 2);
            grpRemove.Size = new Size(288, 170);
            grpRemove.TabIndex = 5;
            grpRemove.TabStop = false;
            grpRemove.Text = "從 List 中動態移除數字";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(12, 130);
            btnClear.Margin = new Padding(2, 2, 2, 2);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(261, 28);
            btnClear.TabIndex = 4;
            btnClear.Text = "清空整個 List (list.Clear)";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Location = new Point(12, 95);
            btnRemoveSelected.Margin = new Padding(2, 2, 2, 2);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(261, 28);
            btnRemoveSelected.TabIndex = 3;
            btnRemoveSelected.Text = "移除清單中選取項目 (list.RemoveAt)";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // btnRemoveValue
            // 
            btnRemoveValue.Location = new Point(124, 54);
            btnRemoveValue.Margin = new Padding(2, 2, 2, 2);
            btnRemoveValue.Name = "btnRemoveValue";
            btnRemoveValue.Size = new Size(148, 25);
            btnRemoveValue.TabIndex = 2;
            btnRemoveValue.Text = "移除 (list.Remove)";
            btnRemoveValue.UseVisualStyleBackColor = true;
            btnRemoveValue.Click += btnRemoveValue_Click;
            // 
            // txtRemoveValue
            // 
            txtRemoveValue.Font = new Font("Consolas", 10.5F);
            txtRemoveValue.Location = new Point(12, 55);
            txtRemoveValue.Margin = new Padding(2, 2, 2, 2);
            txtRemoveValue.MaxLength = 4;
            txtRemoveValue.Name = "txtRemoveValue";
            txtRemoveValue.Size = new Size(102, 24);
            txtRemoveValue.TabIndex = 1;
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(12, 32);
            lblInput.Margin = new Padding(2, 0, 2, 0);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(128, 17);
            lblInput.TabIndex = 0;
            lblInput.Text = "輸入欲移除的四位數:";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Microsoft JhengHei UI", 9.5F);
            lblStatus.ForeColor = Color.Crimson;
            lblStatus.Location = new Point(218, 363);
            lblStatus.Margin = new Padding(2, 0, 2, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(288, 55);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "操作提示訊息";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(525, 450);
            Controls.Add(lblStatus);
            Controls.Add(grpAdd);
            Controls.Add(grpRemove);
            Controls.Add(listBoxCandidates);
            Controls.Add(lblCount);
            Controls.Add(btnGenerate);
            Controls.Add(lblTitle);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "猜AB數字遊戲 - List 操作範例 (Add / Remove / RemoveAt)";
            grpAdd.ResumeLayout(false);
            grpAdd.PerformLayout();
            grpRemove.ResumeLayout(false);
            grpRemove.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnGenerate;
        private Label lblCount;
        private ListBox listBoxCandidates;
        private GroupBox grpAdd;
        private Label lblAdd;
        private TextBox txtAddValue;
        private Button btnAddValue;
        private CheckBox chkValidate;
        private GroupBox grpRemove;
        private Label lblInput;
        private TextBox txtRemoveValue;
        private Button btnRemoveValue;
        private Button btnRemoveSelected;
        private Button btnClear;
        private Label lblStatus;
    }
}
