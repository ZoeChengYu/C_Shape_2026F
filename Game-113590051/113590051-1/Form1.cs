using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;

namespace _113590051_1
{
    public partial class Form1 : Form
    {
        private readonly Random rng = new Random();

        // 5x5 Bingo 表格 (數值 1~25)
        private int[,] leftBoard = new int[5, 5];
        private int[,] rightBoard = new int[5, 5];

        // 雙方標記狀態 (true 代表已被選中)
        private bool[,] leftMarked = new bool[5, 5];
        private bool[,] rightMarked = new bool[5, 5];
        private readonly HashSet<int> selectedNumbers = new HashSet<int>();

        // 回合與遊戲狀態：1 代表左方玩家 (紅方)，2 代表右方玩家 (藍方)
        private int currentTurn = 1;
        private bool isGameOver = false;
        private string winnerText = "";
        private string statusPrompt = "";
        private int lastSelectedNumber = 0;

        // 表格版面座標設定
        private const int startX1 = 60;   // 左表格起始 X 座標
        private const int startX2 = 480;  // 右表格起始 X 座標
        private const int startY = 110;   // 表格起始 Y 座標
        private const int cellSize = 56;  // 儲存格寬高
        private const int gridSize = cellSize * 5; // 表格總邊長 (280)

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitGame();
        }

        /// <summary>
        /// 初始化或重新開始遊戲
        /// </summary>
        private void InitGame()
        {
            leftBoard = GenerateBoard();
            rightBoard = GenerateBoard();
            leftMarked = new bool[5, 5];
            rightMarked = new bool[5, 5];
            selectedNumbers.Clear();

            currentTurn = 1;
            isGameOver = false;
            winnerText = "";
            lastSelectedNumber = 0;
            statusPrompt = "遊戲開始！請【玩家 1 (左方/紅方)】先點選左邊表格中的數字。";
        }

        /// <summary>
        /// 隨機生成 1~25 不重複數字的 5x5 Bingo 表格
        /// </summary>
        private int[,] GenerateBoard()
        {
            List<int> numbers = Enumerable.Range(1, 25).ToList();
            // Fisher-Yates 洗牌演算法
            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            int[,] board = new int[5, 5];
            int index = 0;
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    board[r, c] = numbers[index++];
                }
            }
            return board;
        }

        /// <summary>
        /// 計算 5x5 表格的連線數 (行、列、兩條對角線)
        /// </summary>
        private int CountLines(bool[,] marked)
        {
            int lines = 0;

            // 檢查 5 橫列 (Row)
            for (int r = 0; r < 5; r++)
            {
                bool complete = true;
                for (int c = 0; c < 5; c++)
                {
                    if (!marked[r, c])
                    {
                        complete = false;
                        break;
                    }
                }
                if (complete) lines++;
            }

            // 檢查 5 直欄 (Column)
            for (int c = 0; c < 5; c++)
            {
                bool complete = true;
                for (int r = 0; r < 5; r++)
                {
                    if (!marked[r, c])
                    {
                        complete = false;
                        break;
                    }
                }
                if (complete) lines++;
            }

            // 檢查主對角線 (左上至右下)
            bool diag1 = true;
            for (int i = 0; i < 5; i++)
            {
                if (!marked[i, i])
                {
                    diag1 = false;
                    break;
                }
            }
            if (diag1) lines++;

            // 檢查反對角線 (右上至左下)
            bool diag2 = true;
            for (int i = 0; i < 5; i++)
            {
                if (!marked[i, 4 - i])
                {
                    diag2 = false;
                    break;
                }
            }
            if (diag2) lines++;

            return lines;
        }

        /// <summary>
        /// 處理點按選號：需依序輪流點按其中一個表的數字
        /// </summary>
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (isGameOver)
            {
                statusPrompt = "遊戲已結束！請點選下方「重新開始」按鈕開始新局。";
                Invalidate();
                return;
            }

            Rectangle leftRect = new Rectangle(startX1, startY, gridSize, gridSize);
            Rectangle rightRect = new Rectangle(startX2, startY, gridSize, gridSize);

            if (leftRect.Contains(e.Location))
            {
                // 點擊左邊表格
                if (currentTurn != 1)
                {
                    statusPrompt = "【提示】現在是【玩家 2 (右方/藍方)】的回合，請在右邊表格選號！";
                    Invalidate();
                    return;
                }

                int col = (e.X - startX1) / cellSize;
                int row = (e.Y - startY) / cellSize;
                if (row >= 0 && row < 5 && col >= 0 && col < 5)
                {
                    int num = leftBoard[row, col];
                    if (leftMarked[row, col] || selectedNumbers.Contains(num))
                    {
                        statusPrompt = $"【提示】數字 {num} 已經被選取過了，請選擇其他數字！";
                        Invalidate();
                        return;
                    }
                    SelectNumber(num);
                }
            }
            else if (rightRect.Contains(e.Location))
            {
                // 點擊右邊表格
                if (currentTurn != 2)
                {
                    statusPrompt = "【提示】現在是【玩家 1 (左方/紅方)】的回合，請在左邊表格選號！";
                    Invalidate();
                    return;
                }

                int col = (e.X - startX2) / cellSize;
                int row = (e.Y - startY) / cellSize;
                if (row >= 0 && row < 5 && col >= 0 && col < 5)
                {
                    int num = rightBoard[row, col];
                    if (rightMarked[row, col] || selectedNumbers.Contains(num))
                    {
                        statusPrompt = $"【提示】數字 {num} 已經被選取過了，請選擇其他數字！";
                        Invalidate();
                        return;
                    }
                    SelectNumber(num);
                }
            }
        }

        /// <summary>
        /// 選取數字，同時更新雙方表格並檢查勝負條件
        /// </summary>
        private void SelectNumber(int num)
        {
            lastSelectedNumber = num;
            selectedNumbers.Add(num);

            // 同時更新左邊表格標記
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (leftBoard[r, c] == num)
                    {
                        leftMarked[r, c] = true;
                    }
                }
            }

            // 同時更新右邊表格標記
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (rightBoard[r, c] == num)
                    {
                        rightMarked[r, c] = true;
                    }
                }
            }

            int leftLines = CountLines(leftMarked);
            int rightLines = CountLines(rightMarked);

            // 檢查勝負條件：先達到三條或以上連線的一方勝利
            if (leftLines >= 3 || rightLines >= 3)
            {
                isGameOver = true;

                string title = "遊戲結束";
                string msg;

                if (leftLines >= 3 && rightLines < 3)
                {
                    winnerText = "玩家 1 (左方/紅方) 獲勝！";
                    msg = $"恭喜【玩家 1 (左方/紅方)】獲勝！\n\n玩家 1 連線數：{leftLines} 條 (達成 3 條或以上)\n玩家 2 連線數：{rightLines} 條";
                }
                else if (rightLines >= 3 && leftLines < 3)
                {
                    winnerText = "玩家 2 (右方/藍方) 獲勝！";
                    msg = $"恭喜【玩家 2 (右方/藍方)】獲勝！\n\n玩家 2 連線數：{rightLines} 條 (達成 3 條或以上)\n玩家 1 連線數：{leftLines} 條";
                }
                else // 雙方皆 >= 3
                {
                    if (leftLines > rightLines)
                    {
                        winnerText = "玩家 1 (左方/紅方) 獲勝！";
                        msg = $"雙方皆達標！【玩家 1 (左方/紅方)】以 {leftLines} 條比 {rightLines} 條獲勝！";
                    }
                    else if (rightLines > leftLines)
                    {
                        winnerText = "玩家 2 (右方/藍方) 獲勝！";
                        msg = $"雙方皆達標！【玩家 2 (右方/藍方)】以 {rightLines} 條比 {leftLines} 條獲勝！";
                    }
                    else
                    {
                        winnerText = "雙方平手！";
                        msg = $"雙方同時達成 {leftLines} 條連線，平手！";
                    }
                }

                statusPrompt = $"【遊戲結束】{winnerText}";
                Invalidate();
                Update(); // 確保畫面立即繪製最新標記與連線數

                MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // 輪流切換回合
                currentTurn = (currentTurn == 1) ? 2 : 1;
                statusPrompt = $"已選取號碼 【{num}】！輪到【玩家 {(currentTurn == 1 ? "1 (左方/紅方)" : "2 (右方/藍方)")}】選號。";
                Invalidate();
            }
        }

        /// <summary>
        /// 繪製遊戲畫面
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int leftLines = CountLines(leftMarked);
            int rightLines = CountLines(rightMarked);

            // 1. 遊戲主標題
            using (Font titleFont = new Font("Microsoft JhengHei", 16F, FontStyle.Bold))
            {
                string titleText = "BINGO 雙人對戰模式";
                SizeF titleSize = g.MeasureString(titleText, titleFont);
                g.DrawString(titleText, titleFont, Brushes.DarkSlateGray, (ClientSize.Width - titleSize.Width) / 2, 10);
            }

            // 2. 當前回合提示橫幅
            using (Font bannerFont = new Font("Microsoft JhengHei", 11.5F, FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle bannerRect = new Rectangle(140, 42, ClientSize.Width - 280, 32);
                if (isGameOver)
                {
                    using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(254, 243, 199)))
                    using (Pen borderPen = new Pen(Color.FromArgb(245, 158, 11), 2))
                    {
                        g.FillRectangle(bgBrush, bannerRect);
                        g.DrawRectangle(borderPen, bannerRect);
                    }
                    g.DrawString($"★ 遊戲結束：{winnerText} ★", bannerFont, Brushes.DarkGoldenrod, bannerRect, sf);
                }
                else
                {
                    Color bgColor = (currentTurn == 1) ? Color.FromArgb(254, 226, 226) : Color.FromArgb(224, 242, 254);
                    Color borderColor = (currentTurn == 1) ? Color.Crimson : Color.RoyalBlue;
                    Brush textBrush = (currentTurn == 1) ? Brushes.Crimson : Brushes.RoyalBlue;
                    string turnStr = (currentTurn == 1)
                        ? "▶ 當前回合：【玩家 1 (左方/紅方)】，請點選左邊表格的數字 ◀"
                        : "▶ 當前回合：【玩家 2 (右方/藍方)】，請點選右邊表格的數字 ◀";

                    using (SolidBrush bgBrush = new SolidBrush(bgColor))
                    using (Pen borderPen = new Pen(borderColor, 2))
                    {
                        g.FillRectangle(bgBrush, bannerRect);
                        g.DrawRectangle(borderPen, bannerRect);
                    }
                    g.DrawString(turnStr, bannerFont, textBrush, bannerRect, sf);
                }
            }

            // 3. 中間 VS 標誌與最後選號
            using (Font vsFont = new Font("Arial", 22F, FontStyle.Bold | FontStyle.Italic))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle vsRect = new Rectangle(340, 200, 140, 40);
                g.DrawString("VS", vsFont, Brushes.Gray, vsRect, sf);
            }
            if (lastSelectedNumber > 0)
            {
                using (Font lastNumFont = new Font("Microsoft JhengHei", 10F, FontStyle.Bold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    Rectangle lastRect = new Rectangle(340, 245, 140, 30);
                    g.DrawString($"最後選號: {lastSelectedNumber}", lastNumFont, Brushes.DarkSlateGray, lastRect, sf);
                }
            }

            // 4. 表格上方標註 (玩家名稱)
            using (Font headerFont = new Font("Microsoft JhengHei", 13F, FontStyle.Bold))
            {
                g.DrawString("玩家 1 (左方 - 紅色)", headerFont, Brushes.Crimson, startX1, 82);
                g.DrawString("玩家 2 (右方 - 藍色)", headerFont, Brushes.RoyalBlue, startX2, 82);
            }

            // 5. 繪製左右兩方表格
            // 左邊表格 (黑色網格、紅色數字、以 @ 覆蓋)
            DrawBingoBoard(g, leftBoard, leftMarked, startX1, startY, isLeft: true);
            // 右邊表格 (黑色網格、藍色數字、以 # 覆蓋)
            DrawBingoBoard(g, rightBoard, rightMarked, startX2, startY, isLeft: false);

            // 6. 表格附近註記目前連線數
            using (Font lineFont = new Font("Microsoft JhengHei", 12F, FontStyle.Bold))
            {
                string leftLineText = $"★ 目前連線數：{leftLines} 條 (達 3 條獲勝)";
                g.DrawString(leftLineText, lineFont, Brushes.Crimson, startX1, startY + gridSize + 10);

                string rightLineText = $"★ 目前連線數：{rightLines} 條 (達 3 條獲勝)";
                g.DrawString(rightLineText, lineFont, Brushes.RoyalBlue, startX2, startY + gridSize + 10);
            }

            // 7. 底部狀態列/提示文字
            using (Font promptFont = new Font("Microsoft JhengHei", 9.5F, FontStyle.Regular))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle promptRect = new Rectangle(20, 480, ClientSize.Width - 40, 30);
                g.DrawString(statusPrompt, promptFont, Brushes.DimGray, promptRect, sf);
            }
        }

        /// <summary>
        /// 繪製單一 Bingo 表格 (限用 DrawLine 畫黑線，每個數字置中用 DrawString，以 @ 或 # 覆蓋)
        /// </summary>
        private void DrawBingoBoard(Graphics g, int[,] board, bool[,] marked, int startX, int startY, bool isLeft)
        {
            // 表格白色底色
            g.FillRectangle(Brushes.White, startX, startY, gridSize, gridSize);

            // 表格限使用 DrawLine 畫線的方式產生，一律以黑色繪製
            using (Pen blackPen = new Pen(Color.Black, 2))
            {
                for (int i = 0; i <= 5; i++)
                {
                    // 水平線
                    g.DrawLine(blackPen, startX, startY + i * cellSize, startX + gridSize, startY + i * cellSize);
                    // 垂直線
                    g.DrawLine(blackPen, startX + i * cellSize, startY, startX + i * cellSize, startY + gridSize);
                }
            }

            // 數字與覆蓋符號繪製
            // 每個儲存格中的數字，請用 DrawString 畫在該儲存格的正中間
            // 左邊表格的數字請用紅色，右邊表格的數字請用藍色
            // 點選某個數字後，左邊填 @ 符號覆蓋該數字，右邊填 # 符號覆蓋該數字
            using (Font numberFont = new Font("Microsoft JhengHei", 15F, FontStyle.Bold))
            using (Font symbolFont = new Font("Microsoft JhengHei", 20F, FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Brush numBrush = isLeft ? Brushes.Red : Brushes.Blue;
                Brush symBrush = isLeft ? Brushes.Red : Brushes.Blue;
                string symbol = isLeft ? "@" : "#";

                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 5; c++)
                    {
                        RectangleF cellRect = new RectangleF(
                            startX + c * cellSize,
                            startY + r * cellSize,
                            cellSize,
                            cellSize);

                        if (marked[r, c])
                        {
                            // 填符號覆蓋該數字
                            g.DrawString(symbol, symbolFont, symBrush, cellRect, sf);
                        }
                        else
                        {
                            // 數字畫在儲存格正中間
                            g.DrawString(board[r, c].ToString(), numberFont, numBrush, cellRect, sf);
                        }
                    }
                }
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            InitGame();
            Invalidate();
        }
    }
}
