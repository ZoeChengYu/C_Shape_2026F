using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _2
{
    public partial class Form1 : Form
    {
        private int[,] board = new int[9, 9];
        private int clickCount = 0;
        private Random random = new Random();

        // Cached cell images
        private Image[] typeImages = new Image[9];
        private Image? mineImage = null;

        public Form1()
        {
            InitializeComponent();
            LoadImages();
        }

        private void LoadImages()
        {
            string baseDir = AppContext.BaseDirectory;

            // Load type0 ~ type8
            for (int i = 0; i <= 8; i++)
            {
                string path = Path.Combine(baseDir, $"type{i}.jpg");
                if (File.Exists(path))
                {
                    typeImages[i] = Image.FromFile(path);
                }
            }

            // Load mine.jpg
            string minePath = Path.Combine(baseDir, "mine.jpg");
            if (File.Exists(minePath))
            {
                mineImage = Image.FromFile(minePath);
            }
        }

        private void btnShow_Click(object? sender, EventArgs e)
        {
            clickCount++;
            if (clickCount == 1)
            {
                // 第一次按下: 全為 0 的 9x9 二維佈雷陣列
                InitializeBoard();
                DrawBoard();
            }
            else if (clickCount == 2)
            {
                // 第二次按下: 隨機添加 10 個位置不重複的地雷 (-1)
                PlaceMines(10);
                DrawBoard();
            }
            else if (clickCount == 3)
            {
                // 第三次按下: 計算非地雷儲存格周圍 8 個鄰居的地雷總數
                ComputeNeighborCounts();
                DrawBoard();
            }
            else
            {
                // 重置回第一次狀態，便於反覆測試
                clickCount = 1;
                InitializeBoard();
                DrawBoard();
            }
        }

        private void InitializeBoard()
        {
            board = new int[9, 9];
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    board[r, c] = 0;
                }
            }
        }

        private void PlaceMines(int totalMines)
        {
            InitializeBoard();
            int placed = 0;
            while (placed < totalMines)
            {
                int r = random.Next(0, 9);
                int c = random.Next(0, 9);
                if (board[r, c] != -1)
                {
                    board[r, c] = -1;
                    placed++;
                }
            }
        }

        private void ComputeNeighborCounts()
        {
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (board[r, c] == -1) continue; // 地雷格維持 -1

                    int count = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        int nr = r + dr[k];
                        int nc = c + dc[k];
                        // 排除超出陣列範圍的情況
                        if (nr >= 0 && nr < 9 && nc >= 0 && nc < 9)
                        {
                            if (board[nr, nc] == -1)
                            {
                                count++;
                            }
                        }
                    }
                    board[r, c] = count;
                }
            }
        }

        private void DrawBoard()
        {
            int cellSize = 40;
            int boardSize = 9 * cellSize; // 360 x 360

            Bitmap bmp = new Bitmap(boardSize, boardSize);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int r = 0; r < 9; r++)
                {
                    for (int c = 0; c < 9; c++)
                    {
                        int x = c * cellSize;
                        int y = r * cellSize;
                        Rectangle rect = new Rectangle(x, y, cellSize, cellSize);

                        int val = board[r, c];
                        if (val == -1)
                        {
                            if (mineImage != null)
                            {
                                g.DrawImage(mineImage, rect);
                            }
                        }
                        else if (val >= 0 && val <= 8)
                        {
                            if (typeImages[val] != null)
                            {
                                g.DrawImage(typeImages[val], rect);
                            }
                        }
                    }
                }
            }

            var oldImg = pictureBox1.Image;
            pictureBox1.Image = bmp;
            oldImg?.Dispose();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
