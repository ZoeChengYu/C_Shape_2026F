using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bingo7x7
{
    public partial class Form1 : Form
    {
        private const int GridSize = 7;
        private int[,] bingoMatrix = new int[GridSize, GridSize];
        private Button[,] cellButtons = new Button[GridSize, GridSize];

        // 目前模式：true = 固定測試模式 (題目螺線圖形), false = 隨機遊玩模式 (每次位置不同)
        private bool isFixedTestMode = false;

        private Label lblTitle = null!;
        private Label lblStatus = null!;
        private TableLayoutPanel gridPanel = null!;

        private Button btnRandomPlay = null!;
        private Button btnFixedTest = null!;
        private Button btnReset = null!;

        private bool autoCapture;

        public Form1(bool autoCapture = false, bool startWithFixed = false)
        {
            this.autoCapture = autoCapture;
            this.isFixedTestMode = startWithFixed;

            InitializeComponent();

            if (isFixedTestMode)
            {
                LoadFixedTestGrid();
            }
            else
            {
                LoadRandomPlayGrid();
            }

            if (autoCapture)
            {
                this.Shown += (s, args) => RunAutoSimulationAndCapture();
            }
        }

        private void InitializeComponent()
        {
            this.Text = "7x7 Bingo 遊戲 (支援隨機遊玩與固定測試)";
            this.Size = new Size(680, 780);
            this.MinimumSize = new Size(600, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            // 頂部標題與說明
            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 5)
            };

            lblTitle = new Label
            {
                Text = "7x7 Bingo 數字排序遊戲",
                Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 35
            };

            lblStatus = new Label
            {
                Text = "載入中...",
                Font = new Font("Microsoft JhengHei UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            topPanel.Controls.Add(lblStatus);
            topPanel.Controls.Add(lblTitle);

            // 底部控制列（三顆功能按鈕）
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            FlowLayoutPanel buttonContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = false
            };

            btnRandomPlay = new Button
            {
                Text = "隨機遊玩 (每次不同)",
                Size = new Size(185, 42),
                Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point),
                BackColor = Color.FromArgb(16, 185, 129), // 綠色
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 2, 8, 2)
            };
            btnRandomPlay.FlatAppearance.BorderSize = 0;
            btnRandomPlay.Click += (s, e) => LoadRandomPlayGrid();

            btnFixedTest = new Button
            {
                Text = "固定測試 (題目圖形)",
                Size = new Size(185, 42),
                Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point),
                BackColor = Color.FromArgb(99, 102, 241), // 靛紫色
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 2, 8, 2)
            };
            btnFixedTest.FlatAppearance.BorderSize = 0;
            btnFixedTest.Click += (s, e) => LoadFixedTestGrid();

            btnReset = new Button
            {
                Text = "重設標記",
                Size = new Size(130, 42),
                Font = new Font("Microsoft JhengHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point),
                BackColor = Color.FromArgb(100, 116, 139), // 灰色
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 2, 8, 2)
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += (s, e) => ResetMarksOnCurrentGrid();

            buttonContainer.Controls.Add(btnRandomPlay);
            buttonContainer.Controls.Add(btnFixedTest);
            buttonContainer.Controls.Add(btnReset);

            bottomPanel.Resize += (s, e) =>
            {
                int totalBtnWidth = btnRandomPlay.Width + btnFixedTest.Width + btnReset.Width + 48;
                buttonContainer.Padding = new Padding(Math.Max(0, (bottomPanel.ClientSize.Width - totalBtnWidth) / 2), 0, 0, 0);
            };

            bottomPanel.Controls.Add(buttonContainer);

            // 中央 7x7 表格容器
            gridPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = GridSize,
                ColumnCount = GridSize,
                Padding = new Padding(15),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            for (int i = 0; i < GridSize; i++)
            {
                gridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / GridSize));
                gridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / GridSize));
            }

            this.Controls.Add(gridPanel);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);
        }

        /// <summary>
        /// 模式一：隨機遊玩（每次遊玩都有不同位置）
        /// </summary>
        public void LoadRandomPlayGrid()
        {
            isFixedTestMode = false;
            // 透過 Fisher-Yates 動態洗牌產生 1 ~ 49 的隨機盤面
            bingoMatrix = BingoGenerator.GenerateRandomMatrix(GridSize);
            RenderGrid();
            UpdateStatus();
        }

        /// <summary>
        /// 模式二：測試模式（固定題目 7x7 逆時針螺線排列）
        /// </summary>
        public void LoadFixedTestGrid()
        {
            isFixedTestMode = true;
            // 透過演算法依序建構 7x7 逆時針螺線二維陣列 (非直接寫死、非讀檔)
            bingoMatrix = BingoGenerator.GenerateSpiralMatrix(GridSize);
            RenderGrid();
            UpdateStatus();
        }

        /// <summary>
        /// 繪製表格與填入數字按鈕
        /// </summary>
        private void RenderGrid()
        {
            gridPanel.SuspendLayout();
            gridPanel.Controls.Clear();

            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    int number = bingoMatrix[r, c];

                    Button btnCell = new Button
                    {
                        Text = number.ToString(),
                        Tag = number,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(3),
                        Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point),
                        BackColor = Color.White,
                        ForeColor = Color.FromArgb(30, 41, 59),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };

                    btnCell.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                    btnCell.FlatAppearance.BorderSize = 1;

                    // 綁定點擊事件
                    btnCell.Click += CellButton_Click;

                    cellButtons[r, c] = btnCell;
                    gridPanel.Controls.Add(btnCell, c, r);
                }
            }

            gridPanel.ResumeLayout();
        }

        /// <summary>
        /// 點擊任一儲存格時，將其上的數字改以 '#' 來呈現，再次點擊還原
        /// </summary>
        private void CellButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (btn.Text == "#")
                {
                    if (btn.Tag is int originalNumber)
                    {
                        btn.Text = originalNumber.ToString();
                        btn.BackColor = Color.White;
                        btn.ForeColor = Color.FromArgb(30, 41, 59);
                    }
                }
                else
                {
                    btn.Text = "#";
                    btn.BackColor = Color.FromArgb(254, 243, 199); // 柔和金黃色
                    btn.ForeColor = Color.FromArgb(180, 83, 9);    // 醒目橘褐色
                }

                UpdateStatus();
            }
        }

        /// <summary>
        /// 重設目前盤面標記（保留數字位置，將所有 '#' 還原回數字）
        /// </summary>
        private void ResetMarksOnCurrentGrid()
        {
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    Button btn = cellButtons[r, c];
                    btn.Text = bingoMatrix[r, c].ToString();
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(30, 41, 59);
                }
            }
            UpdateStatus();
        }

        /// <summary>
        /// 更新狀態列（模式、標記數、連線數）
        /// </summary>
        private void UpdateStatus()
        {
            int markedCount = 0;
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    if (cellButtons[r, c].Text == "#")
                    {
                        markedCount++;
                    }
                }
            }

            int linesCount = CheckCompletedLines();
            string modeDesc = isFixedTestMode ? "【測試模式】題目固定螺線" : "【遊玩模式】隨機不同位置";

            lblStatus.Text = $"模式: {modeDesc} | 已標記: {markedCount} / {GridSize * GridSize} | 達成連線: {linesCount} 條";
        }

        /// <summary>
        /// 計算 7x7 盤面的連線數（橫、豎、主對角線、副對角線）
        /// </summary>
        private int CheckCompletedLines()
        {
            int lines = 0;

            // 橫列
            for (int r = 0; r < GridSize; r++)
            {
                bool rowFull = true;
                for (int c = 0; c < GridSize; c++)
                {
                    if (cellButtons[r, c].Text != "#")
                    {
                        rowFull = false;
                        break;
                    }
                }
                if (rowFull) lines++;
            }

            // 直欄
            for (int c = 0; c < GridSize; c++)
            {
                bool colFull = true;
                for (int r = 0; r < GridSize; r++)
                {
                    if (cellButtons[r, c].Text != "#")
                    {
                        colFull = false;
                        break;
                    }
                }
                if (colFull) lines++;
            }

            // 主對角線 (左上到右下)
            bool diag1 = true;
            for (int i = 0; i < GridSize; i++)
            {
                if (cellButtons[i, i].Text != "#")
                {
                    diag1 = false;
                    break;
                }
            }
            if (diag1) lines++;

            // 副對角線 (右上到左下)
            bool diag2 = true;
            for (int i = 0; i < GridSize; i++)
            {
                if (cellButtons[i, GridSize - 1 - i].Text != "#")
                {
                    diag2 = false;
                    break;
                }
            }
            if (diag2) lines++;

            return lines;
        }

        /// <summary>
        /// 自動化測試與截圖
        /// </summary>
        private void RunAutoSimulationAndCapture()
        {
            // 1. 先測試固定測試模式
            LoadFixedTestGrid();
            Console.WriteLine("=== 測試固定位置 (題目 7x7 螺線) ===");
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    Console.Write($"{bingoMatrix[r, c],3} ");
                }
                Console.WriteLine();
            }

            // 模擬點擊中央 49 及四個角落
            cellButtons[3, 3].PerformClick();
            cellButtons[0, 6].PerformClick();
            cellButtons[0, 0].PerformClick();
            cellButtons[6, 0].PerformClick();
            cellButtons[6, 6].PerformClick();

            Application.DoEvents();
            SaveWindowScreenshot("bingo_fixed_test.png");

            // 2. 測試隨機遊玩模式 (每次不同位置)
            LoadRandomPlayGrid();
            Console.WriteLine("=== 測試隨機遊玩模式 (新局位置不同) ===");
            for (int r = 0; r < GridSize; r++)
            {
                for (int c = 0; c < GridSize; c++)
                {
                    Console.Write($"{bingoMatrix[r, c],3} ");
                }
                Console.WriteLine();
            }

            cellButtons[0, 0].PerformClick();
            cellButtons[1, 1].PerformClick();
            cellButtons[2, 2].PerformClick();

            Application.DoEvents();
            SaveWindowScreenshot("bingo_random_play.png");

            Application.Exit();
        }

        private void SaveWindowScreenshot(string fileName)
        {
            try
            {
                Bitmap bmp = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));

                string localPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                string projectPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\", fileName));

                bmp.Save(localPath, System.Drawing.Imaging.ImageFormat.Png);
                bmp.Save(projectPath, System.Drawing.Imaging.ImageFormat.Png);
                Console.WriteLine($"截圖已儲存至: {projectPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("截圖失敗: " + ex.Message);
            }
        }
    }
}
