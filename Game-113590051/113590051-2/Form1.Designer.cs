namespace _113590051_2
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
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewGame = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuProtrusionMines = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMines1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMines2 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMines3 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMines4 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMines5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuCheat = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuGame});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(510, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuGame
            // 
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNewGame,
            this.toolStripSeparator1,
            this.menuProtrusionMines,
            this.toolStripSeparator2,
            this.menuCheat,
            this.toolStripSeparator3,
            this.menuExit});
            this.menuGame.Name = "menuGame";
            this.menuGame.Size = new System.Drawing.Size(61, 20);
            this.menuGame.Text = "遊戲 (&G)";
            // 
            // menuNewGame
            // 
            this.menuNewGame.Name = "menuNewGame";
            this.menuNewGame.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.menuNewGame.Size = new System.Drawing.Size(201, 22);
            this.menuNewGame.Text = "開新局 (&N)";
            this.menuNewGame.Click += new System.EventHandler(this.MenuNewGame_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(198, 6);
            // 
            // menuProtrusionMines
            // 
            this.menuProtrusionMines.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuMines1,
            this.menuMines2,
            this.menuMines3,
            this.menuMines4,
            this.menuMines5});
            this.menuProtrusionMines.Name = "menuProtrusionMines";
            this.menuProtrusionMines.Size = new System.Drawing.Size(201, 22);
            this.menuProtrusionMines.Text = "突出部分地雷數設定";
            // 
            // menuMines1
            // 
            this.menuMines1.Name = "menuMines1";
            this.menuMines1.Size = new System.Drawing.Size(180, 22);
            this.menuMines1.Text = "1 個地雷";
            this.menuMines1.Click += new System.EventHandler(this.MenuMinesOption_Click);
            // 
            // menuMines2
            // 
            this.menuMines2.Name = "menuMines2";
            this.menuMines2.Size = new System.Drawing.Size(180, 22);
            this.menuMines2.Text = "2 個地雷";
            this.menuMines2.Click += new System.EventHandler(this.MenuMinesOption_Click);
            // 
            // menuMines3
            // 
            this.menuMines3.Checked = true;
            this.menuMines3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuMines3.Name = "menuMines3";
            this.menuMines3.Size = new System.Drawing.Size(180, 22);
            this.menuMines3.Text = "3 個地雷 (預設)";
            this.menuMines3.Click += new System.EventHandler(this.MenuMinesOption_Click);
            // 
            // menuMines4
            // 
            this.menuMines4.Name = "menuMines4";
            this.menuMines4.Size = new System.Drawing.Size(180, 22);
            this.menuMines4.Text = "4 個地雷";
            this.menuMines4.Click += new System.EventHandler(this.MenuMinesOption_Click);
            // 
            // menuMines5
            // 
            this.menuMines5.Name = "menuMines5";
            this.menuMines5.Size = new System.Drawing.Size(180, 22);
            this.menuMines5.Text = "5 個地雷";
            this.menuMines5.Click += new System.EventHandler(this.MenuMinesOption_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(198, 6);
            // 
            // menuCheat
            // 
            this.menuCheat.CheckOnClick = true;
            this.menuCheat.Name = "menuCheat";
            this.menuCheat.Size = new System.Drawing.Size(201, 22);
            this.menuCheat.Text = "作弊模式 (顯示地雷)";
            this.menuCheat.Click += new System.EventHandler(this.MenuCheat_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(198, 6);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(201, 22);
            this.menuExit.Text = "結束 (&X)";
            this.menuExit.Click += new System.EventHandler(this.MenuExit_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 528);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(510, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(271, 17);
            this.lblStatus.Text = "左鍵點擊翻開，右鍵插旗，點擊笑臉或按 F2 重新開始";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 550);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "踩地雷 (Minesweeper) - 9x9 地圖與突出區域";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuNewGame;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuProtrusionMines;
        private System.Windows.Forms.ToolStripMenuItem menuMines1;
        private System.Windows.Forms.ToolStripMenuItem menuMines2;
        private System.Windows.Forms.ToolStripMenuItem menuMines3;
        private System.Windows.Forms.ToolStripMenuItem menuMines4;
        private System.Windows.Forms.ToolStripMenuItem menuMines5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuCheat;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
