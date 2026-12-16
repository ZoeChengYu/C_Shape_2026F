namespace _2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label lblMineMap;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnShow = new Button();
            lblMineMap = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.Font = new Font("Microsoft JhengHei UI", 12F);
            btnShow.Location = new Point(12, 12);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(100, 36);
            btnShow.TabIndex = 0;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // lblMineMap
            // 
            lblMineMap.AutoSize = true;
            lblMineMap.Font = new Font("Microsoft JhengHei UI", 14F);
            lblMineMap.Location = new Point(12, 58);
            lblMineMap.Name = "lblMineMap";
            lblMineMap.Size = new Size(101, 24);
            lblMineMap.TabIndex = 1;
            lblMineMap.Text = "Mine Map";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(12, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(360, 360);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 480);
            Controls.Add(pictureBox1);
            Controls.Add(lblMineMap);
            Controls.Add(btnShow);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MineSweeper";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
