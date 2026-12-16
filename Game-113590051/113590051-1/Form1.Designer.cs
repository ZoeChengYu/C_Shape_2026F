namespace _113590051_1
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
            btnRestart = new Button();
            SuspendLayout();
            // 
            // btnRestart
            // 
            btnRestart.Font = new Font("Microsoft JhengHei", 10.5F, FontStyle.Bold);
            btnRestart.Location = new Point(350, 435);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(120, 36);
            btnRestart.TabIndex = 0;
            btnRestart.Text = "重新開始";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(820, 520);
            Controls.Add(btnRestart);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bingo 對戰遊戲 - 113590051";
            Load += Form1_Load;
            MouseDown += Form1_MouseDown;
            ResumeLayout(false);
        }

        #endregion

        private Button btnRestart;
    }
}
