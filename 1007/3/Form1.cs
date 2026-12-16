using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _3
{
    public partial class Form1 : Form
    {
        private const int GridRows = 9;
        private const int GridCols = 9;
        private const int TotalMines = 10;
        private const int CellSize = 40;

        // 格子狀態
        private readonly bool[,] isMine = new bool[GridRows, GridCols];
        private readonly int[,] neighborMines = new int[GridRows, GridCols];
        private readonly bool[,] isRevealed = new bool[GridRows, GridCols];
        private readonly bool[,] isFlagged = new bool[GridRows, GridCols];
        private readonly PictureBox[,] cells = new PictureBox[GridRows, GridCols];

        private bool isGameOver = false;

        // 圖片資源
        private Image imgClosed = null!;
        private Image imgFlag = null!;
        private Image imgMine = null!;
        private Image imgMineRed = null!;
        private Image imgPressed = null!; // 空白開格子 (0)
        private readonly Image[] imgTypes = new Image[9]; // 1 ~ 8

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "踩地雷 (9x9 10地雷)";
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadImages();
            InitializeBoard();
        }

        private void LoadImages()
        {
            string imgDir = Path.Combine(Application.StartupPath, "Resources", "Images");
            if (!Directory.Exists(imgDir))
            {
                imgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Resources\Images");
                imgDir = Path.GetFullPath(imgDir);
            }

            imgClosed = Image.FromFile(Path.Combine(imgDir, "closed.png"));
            imgFlag = Image.FromFile(Path.Combine(imgDir, "flag.png"));
            imgMine = Image.FromFile(Path.Combine(imgDir, "mine.png"));
            imgMineRed = Image.FromFile(Path.Combine(imgDir, "mine_red.png"));
            imgPressed = Image.FromFile(Path.Combine(imgDir, "pressed.png"));

            for (int i = 1; i <= 8; i++)
            {
                imgTypes[i] = Image.FromFile(Path.Combine(imgDir, $"type{i}.png"));
            }
        }

        private void InitializeBoard()
        {
            this.Controls.Clear();
            this.ClientSize = new Size(GridCols * CellSize, GridRows * CellSize);
            isGameOver = false;

            // 1. 初始化資料與建立 PictureBox 網格
            for (int r = 0; r < GridRows; r++)
            {
                for (int c = 0; c < GridCols; c++)
                {
                    isMine[r, c] = false;
                    neighborMines[r, c] = 0;
                    isRevealed[r, c] = false;
                    isFlagged[r, c] = false;

                    PictureBox pb = new PictureBox
                    {
                        Size = new Size(CellSize, CellSize),
                        Location = new Point(c * CellSize, r * CellSize),
                        Image = imgClosed,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Tag = new Point(r, c),
                        Cursor = Cursors.Hand
                    };

                    pb.MouseDown += Cell_MouseDown;
                    cells[r, c] = pb;
                    this.Controls.Add(pb);
                }
            }

            // 2. 隨機佈放 10 個地雷
            Random rand = new Random();
            int placedMines = 0;
            while (placedMines < TotalMines)
            {
                int r = rand.Next(GridRows);
                int c = rand.Next(GridCols);
                if (!isMine[r, c])
                {
                    isMine[r, c] = true;
                    placedMines++;
                }
            }

            // 3. 計算每個格子的 8-neighbor 地雷數
            for (int r = 0; r < GridRows; r++)
            {
                for (int c = 0; c < GridCols; c++)
                {
                    if (isMine[r, c]) continue;
                    int count = 0;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int nr = r + dr;
                            int nc = c + dc;
                            if (nr >= 0 && nr < GridRows && nc >= 0 && nc < GridCols && isMine[nr, nc])
                            {
                                count++;
                            }
                        }
                    }
                    neighborMines[r, c] = count;
                }
            }
        }

        private void Cell_MouseDown(object? sender, MouseEventArgs e)
        {
            if (isGameOver) return;
            if (sender is not PictureBox pb) return;
            Point pt = (Point)pb.Tag!;
            int r = pt.X;
            int c = pt.Y;

            // 已經翻開的格子不作處理
            if (isRevealed[r, c]) return;

            if (e.Button == MouseButtons.Right)
            {
                // 右鍵點選: 切換旗號 🚩 / 無旗號
                isFlagged[r, c] = !isFlagged[r, c];
                pb.Image = isFlagged[r, c] ? imgFlag : imgClosed;
            }
            else if (e.Button == MouseButtons.Left)
            {
                // 插旗保護：插旗狀態下不可翻開
                if (isFlagged[r, c]) return;

                if (isMine[r, c])
                {
                    // 2) 點到 地雷 的部分: 顯示所有的炸彈，包含誤按的部分，Game Over
                    GameOver(r, c);
                }
                else
                {
                    // 1) 與 3): 點到數字或空白區域
                    RevealCell(r, c);
                    CheckWin();
                }
            }
        }

        // 遞迴翻開儲存格 (8-neighbor Flood Fill)
        private void RevealCell(int r, int c)
        {
            if (r < 0 || r >= GridRows || c < 0 || c >= GridCols) return;
            if (isRevealed[r, c] || isFlagged[r, c]) return;

            isRevealed[r, c] = true;
            PictureBox pb = cells[r, c];
            pb.Cursor = Cursors.Default;

            int count = neighborMines[r, c];
            if (count > 0)
            {
                // 1) 點到 數字 的部分: 顯示該位置的數字 (以數字為邊界停止遞迴)
                pb.Image = imgTypes[count];
            }
            else
            {
                // 3) 點到 空白區域: 顯示空白格子，並遞迴翻開相鄰 (8-neighbor) 儲存格
                pb.Image = imgPressed;
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        RevealCell(r + dr, c + dc);
                    }
                }
            }
        }

        // 點到地雷，遊戲結束
        private void GameOver(int hitRow, int hitCol)
        {
            isGameOver = true;

            for (int r = 0; r < GridRows; r++)
            {
                for (int c = 0; c < GridCols; c++)
                {
                    PictureBox pb = cells[r, c];
                    if (isMine[r, c])
                    {
                        if (r == hitRow && c == hitCol)
                        {
                            pb.Image = imgMineRed; // 誤踩引爆的地雷顯示紅底炸彈
                        }
                        else
                        {
                            pb.Image = imgMine; // 其他地雷顯示一般炸彈
                        }
                    }
                }
            }

            MessageBox.Show("踩到地雷，遊戲結束！(Game Over)", "踩地雷", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 檢查是否獲勝 (翻開所有非地雷格子)
        private void CheckWin()
        {
            int revealedCount = 0;
            for (int r = 0; r < GridRows; r++)
            {
                for (int c = 0; c < GridCols; c++)
                {
                    if (isRevealed[r, c]) revealedCount++;
                }
            }

            if (revealedCount == (GridRows * GridCols - TotalMines))
            {
                isGameOver = true;

                // 獲勝時將剩餘的地雷自動標記為旗子
                for (int r = 0; r < GridRows; r++)
                {
                    for (int c = 0; c < GridCols; c++)
                    {
                        if (isMine[r, c])
                        {
                            cells[r, c].Image = imgFlag;
                        }
                    }
                }

                MessageBox.Show("恭喜你！成功找出所有安全區域！", "獲勝", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
