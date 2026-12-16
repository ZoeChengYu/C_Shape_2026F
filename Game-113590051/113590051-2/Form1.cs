using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace _113590051_2
{
    public partial class Form1 : Form
    {
        // -------------------------------------------------------------
        // 地圖結構常數
        // -------------------------------------------------------------
        private const int Rows = 9;              // 9 列 (0 ~ 8)
        private const int MainCols = 9;          // 9 行 (0 ~ 8)
        private const int TotalCols = 11;        // 總共 11 行 (9x9 + 2行突出部分)

        private const int MainGridMineCount = 10; // 原 9x9 矩形區域隨機 10 個地雷
        private int protrusionMineCount = 3;      // 突出部分 (5x2) 隨機若干地雷 (預設 3 個，可於選單設定 1~5)

        // 儲存格類別
        private class Cell
        {
            public int Row { get; set; }
            public int Col { get; set; }
            public bool IsInProtrusion { get; set; }
            public bool HasMine { get; set; }
            public bool IsRevealed { get; set; }
            public bool IsFlagged { get; set; }
            public bool IsExploded { get; set; } // 玩家點擊引爆的地雷
            public int AdjacentMines { get; set; }
        }

        private Cell[,] board = new Cell[Rows, TotalCols];
        private readonly Random rng = new Random();

        // 遊戲狀態
        private bool isGameStarted = false;
        private bool isGameOver = false;
        private bool isGameWon = false;
        private bool isFirstClick = true;
        private int secondsElapsed = 0;
        private bool isCheatMode = false;

        // 滑鼠操作狀態
        private bool isFacePressed = false;
        private bool isBoardMouseDown = false;
        private Point lastMouseDownCell = new Point(-1, -1);

        // 版面配置
        private const int boardStartX = 35;
        private const int boardStartY = 125;
        private const int cellSize = 40;

        // 上方資訊列位置
        private readonly Rectangle faceRect = new Rectangle(235, 48, 38, 38);
        private readonly Rectangle mineCounterRect = new Rectangle(40, 50, 60, 34);
        private readonly Rectangle timerRect = new Rectangle(408, 50, 60, 34);

        // 圖檔快取
        private readonly Dictionary<string, Image> imageCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            LoadAllImages();
            InitGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 初始化已在建構函式完成
        }

        // =============================================================
        // 1. 圖檔載入與快取 (支援多種路徑與備用繪圖機制)
        // =============================================================
        private void LoadAllImages()
        {
            string[] imageNames = new string[]
            {
                "closed.jpg", "pressed.jpg", "flag.jpg",
                "mine.jpg", "mine_red.jpg", "mine_wrong.jpg",
                "face_unpressed.jpg", "face_pressed.jpg", "face_lose.jpg",
                "type0.jpg", "type1.jpg", "type2.jpg", "type3.jpg",
                "type4.jpg", "type5.jpg", "type6.jpg", "type7.jpg", "type8.jpg",
                "d0.jpg", "d1.jpg", "d2.jpg", "d3.jpg", "d4.jpg",
                "d5.jpg", "d6.jpg", "d7.jpg", "d8.jpg", "d9.jpg"
            };

            foreach (string name in imageNames)
            {
                Image? img = TryLoadImageFromFile(name);
                if (img != null)
                {
                    imageCache[name] = img;
                }
                else
                {
                    // 若磁碟找不到圖檔，自動生成相應的向量備用圖檔，防止程式崩潰
                    imageCache[name] = GenerateFallbackImage(name);
                }
            }
        }

        private Image? TryLoadImageFromFile(string fileName)
        {
            string[] candidateDirs = new string[]
            {
                Path.Combine(Application.StartupPath, "MineMap"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MineMap"),
                Path.Combine(Application.StartupPath, "..", "..", "..", "MineMap"),
                Path.Combine(Application.StartupPath, "..", "..", "..", "..", "ImagesForMidterm", "ImagesForMidterm", "MineMap"),
                Path.Combine(Application.StartupPath, "ImagesForMidterm", "MineMap")
            };

            foreach (string dir in candidateDirs)
            {
                string fullPath = Path.Combine(dir, fileName);
                if (File.Exists(fullPath))
                {
                    try
                    {
                        // 使用 MemoryStream 載入以避免佔用檔案控制代碼
                        using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            return Image.FromStream(fs);
                        }
                    }
                    catch
                    {
                        // 忽略例外繼續嘗試
                    }
                }
            }
            return null;
        }

        private Image GenerateFallbackImage(string name)
        {
            Bitmap bmp = new Bitmap(94, 94);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.LightGray);
                using (Pen darkPen = new Pen(Color.Gray, 2))
                {
                    g.DrawRectangle(darkPen, 1, 1, 92, 92);
                }
            }
            return bmp;
        }

        // =============================================================
        // 2. 地圖有效格判斷與遊戲初始化
        // =============================================================
        /// <summary>
        /// 判斷指定座標是否為合法踩地雷格
        /// 主矩形：9x9 (Row 0~8, Col 0~8)
        /// 突出部分：5列 x 2行 (Row 2~6, Col 9~10)
        /// </summary>
        private bool IsValidCell(int r, int c)
        {
            if (r >= 0 && r < Rows && c >= 0 && c < MainCols)
                return true;
            if (r >= 2 && r <= 6 && c >= 9 && c <= 10)
                return true;
            return false;
        }

        /// <summary>
        /// 取得周圍 8 方位的所有合法相鄰格
        /// </summary>
        private List<Point> GetNeighbors(int r, int c)
        {
            List<Point> list = new List<Point>();
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nr = r + dr;
                    int nc = c + dc;
                    if (IsValidCell(nr, nc))
                    {
                        list.Add(new Point(nc, nr));
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 初始化新遊戲局
        /// </summary>
        private void InitGame()
        {
            gameTimer.Stop();
            secondsElapsed = 0;
            isGameStarted = false;
            isGameOver = false;
            isGameWon = false;
            isFirstClick = true;
            isFacePressed = false;
            isBoardMouseDown = false;

            // 建立所有有效儲存格
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (IsValidCell(r, c))
                    {
                        bool isProt = (c >= 9);
                        board[r, c] = new Cell
                        {
                            Row = r,
                            Col = c,
                            IsInProtrusion = isProt,
                            HasMine = false,
                            IsRevealed = false,
                            IsFlagged = false,
                            IsExploded = false,
                            AdjacentMines = 0
                        };
                    }
                    else
                    {
                        board[r, c] = null!;
                    }
                }
            }

            // 放置地雷
            PlaceMines();

            // 計算相鄰地雷數
            CalculateAdjacentMines();

            UpdateStatusText();
            Invalidate();
        }

        /// <summary>
        /// 依題目要求放置地雷：
        /// 1. 在原 9x9 矩形區域中隨機放置 10 個不重複的地雷
        /// 2. 在突出部分 (5x2, 10格) 隨機加上若干個 (預設 3 個) 不重複地雷
        /// </summary>
        private void PlaceMines()
        {
            // 1. 矩形區域 9x9 清單
            List<Point> mainCells = new List<Point>();
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < MainCols; c++)
                {
                    mainCells.Add(new Point(c, r));
                }
            }
            // Fisher-Yates 洗牌
            for (int i = mainCells.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Point temp = mainCells[i];
                mainCells[i] = mainCells[j];
                mainCells[j] = temp;
            }
            // 隨機選取 10 個地雷
            for (int i = 0; i < MainGridMineCount && i < mainCells.Count; i++)
            {
                board[mainCells[i].Y, mainCells[i].X].HasMine = true;
            }

            // 2. 突出區域 (Row 2~6, Col 9~10，共 10 格) 清單
            List<Point> protCells = new List<Point>();
            for (int r = 2; r <= 6; r++)
            {
                for (int c = 9; c <= 10; c++)
                {
                    protCells.Add(new Point(c, r));
                }
            }
            // Fisher-Yates 洗牌
            for (int i = protCells.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Point temp = protCells[i];
                protCells[i] = protCells[j];
                protCells[j] = temp;
            }
            // 隨機選取若干 (protrusionMineCount) 個地雷
            int actualProtMines = Math.Min(protrusionMineCount, protCells.Count);
            for (int i = 0; i < actualProtMines; i++)
            {
                board[protCells[i].Y, protCells[i].X].HasMine = true;
            }
        }

        /// <summary>
        /// 重新計算全盤每個儲存格的相鄰地雷總數
        /// </summary>
        private void CalculateAdjacentMines()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (IsValidCell(r, c))
                    {
                        int count = 0;
                        foreach (Point np in GetNeighbors(r, c))
                        {
                            if (board[np.Y, np.X].HasMine)
                            {
                                count++;
                            }
                        }
                        board[r, c].AdjacentMines = count;
                    }
                }
            }
        }

        // =============================================================
        // 3. 遊戲邏輯 (翻開、插旗、連鎖擴散、勝負判定)
        // =============================================================
        private int TotalMines => MainGridMineCount + protrusionMineCount;

        private int FlaggedCount
        {
            get
            {
                int count = 0;
                for (int r = 0; r < Rows; r++)
                {
                    for (int c = 0; c < TotalCols; c++)
                    {
                        if (IsValidCell(r, c) && board[r, c].IsFlagged)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }

        private int RemainingMines => TotalMines - FlaggedCount;

        private void RevealCell(int r, int c)
        {
            if (!IsValidCell(r, c) || isGameOver || isGameWon) return;

            Cell cell = board[r, c];
            if (cell.IsRevealed || cell.IsFlagged) return;

            // 首次點擊保險機制：確保第一次點擊絕不踩雷
            if (isFirstClick)
            {
                isFirstClick = false;
                if (!isGameStarted)
                {
                    isGameStarted = true;
                    gameTimer.Start();
                }

                if (cell.HasMine)
                {
                    RelocateMine(r, c);
                }
            }

            // 踩到地雷：遊戲結束失敗
            if (cell.HasMine)
            {
                cell.IsExploded = true;
                cell.IsRevealed = true;
                GameOver(won: false);
                return;
            }

            // 翻開非地雷格
            cell.IsRevealed = true;

            // 若為空白格 (周圍 0 地雷)，執行廣度優先連鎖擴散 (Flood Fill)
            if (cell.AdjacentMines == 0)
            {
                Queue<Point> queue = new Queue<Point>();
                queue.Enqueue(new Point(c, r));

                while (queue.Count > 0)
                {
                    Point cur = queue.Dequeue();
                    foreach (Point np in GetNeighbors(cur.Y, cur.X))
                    {
                        Cell neighbor = board[np.Y, np.X];
                        if (!neighbor.IsRevealed && !neighbor.IsFlagged && !neighbor.HasMine)
                        {
                            neighbor.IsRevealed = true;
                            if (neighbor.AdjacentMines == 0)
                            {
                                queue.Enqueue(np);
                            }
                        }
                    }
                }
            }

            CheckWinCondition();
        }

        /// <summary>
        /// 首次點擊若踩雷，將地雷移至同區域另一個無雷位置
        /// </summary>
        private void RelocateMine(int hitR, int hitC)
        {
            board[hitR, hitC].HasMine = false;
            bool inProt = board[hitR, hitC].IsInProtrusion;

            List<Point> safeCandidates = new List<Point>();
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (IsValidCell(r, c) && board[r, c].IsInProtrusion == inProt && !board[r, c].HasMine && !(r == hitR && c == hitC))
                    {
                        safeCandidates.Add(new Point(c, r));
                    }
                }
            }

            if (safeCandidates.Count > 0)
            {
                Point target = safeCandidates[rng.Next(safeCandidates.Count)];
                board[target.Y, target.X].HasMine = true;
            }
            CalculateAdjacentMines();
        }

        private void ToggleFlag(int r, int c)
        {
            if (!IsValidCell(r, c) || isGameOver || isGameWon) return;

            Cell cell = board[r, c];
            if (cell.IsRevealed) return;

            if (!cell.IsFlagged)
            {
                cell.IsFlagged = true;
            }
            else
            {
                cell.IsFlagged = false;
            }

            if (!isGameStarted)
            {
                isGameStarted = true;
                gameTimer.Start();
            }

            CheckWinCondition();
            UpdateStatusText();
        }

        /// <summary>
        /// 雙擊已翻開的數字格：若周圍旗標數等於該數字，翻開周圍未標記格
        /// </summary>
        private void ChordReveal(int r, int c)
        {
            if (!IsValidCell(r, c) || isGameOver || isGameWon) return;

            Cell cell = board[r, c];
            if (!cell.IsRevealed || cell.AdjacentMines == 0) return;

            List<Point> neighbors = GetNeighbors(r, c);
            int flagCount = neighbors.Count(p => board[p.Y, p.X].IsFlagged);

            if (flagCount == cell.AdjacentMines)
            {
                foreach (Point np in neighbors)
                {
                    Cell nCell = board[np.Y, np.X];
                    if (!nCell.IsRevealed && !nCell.IsFlagged)
                    {
                        RevealCell(np.Y, np.X);
                    }
                }
            }
        }

        /// <summary>
        /// 檢查勝利條件：所有非地雷格皆已翻開
        /// </summary>
        private void CheckWinCondition()
        {
            if (isGameOver || isGameWon) return;

            int unrevealedSafeCells = 0;
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (IsValidCell(r, c))
                    {
                        Cell cell = board[r, c];
                        if (!cell.HasMine && !cell.IsRevealed)
                        {
                            unrevealedSafeCells++;
                        }
                    }
                }
            }

            if (unrevealedSafeCells == 0)
            {
                GameOver(won: true);
            }
        }

        private void GameOver(bool won)
        {
            gameTimer.Stop();
            isGameOver = !won;
            isGameWon = won;

            // 遊戲結束時將所有地雷自動標示
            if (won)
            {
                for (int r = 0; r < Rows; r++)
                {
                    for (int c = 0; c < TotalCols; c++)
                    {
                        if (IsValidCell(r, c) && board[r, c].HasMine)
                        {
                            board[r, c].IsFlagged = true;
                        }
                    }
                }
            }

            UpdateStatusText();
            Invalidate();

            if (won)
            {
                MessageBox.Show($"恭喜獲勝！\n成功拆除全盤共 {TotalMines} 個地雷！\n耗時：{secondsElapsed} 秒", "勝利！", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"踩到地雷了！遊戲結束。\n點擊上方笑臉或按 F2 可重新開始新局。", "遊戲結束", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void UpdateStatusText()
        {
            if (isGameWon)
            {
                lblStatus.Text = $"【遊戲結束】★ 恭喜獲勝！★ 耗時 {secondsElapsed} 秒，成功標記所有地雷！";
            }
            else if (isGameOver)
            {
                lblStatus.Text = "【遊戲結束】踩到地雷！請點擊上方表情按鈕或按 F2 重新開始。";
            }
            else
            {
                lblStatus.Text = $"尚未尋獲地雷: {RemainingMines} | 總地雷數: {TotalMines} (主矩形: 10, 突出部: {protrusionMineCount}) | 經過時間: {secondsElapsed} 秒";
            }
        }

        // =============================================================
        // 4. 滑鼠與使用者互動事件
        // =============================================================
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (faceRect.Contains(e.Location))
            {
                if (e.Button == MouseButtons.Left)
                {
                    isFacePressed = true;
                    Invalidate();
                }
                return;
            }

            // 判斷是否點擊在棋盤有效格上
            Point cellCoord = GetCellFromPoint(e.Location);
            if (cellCoord.X != -1 && cellCoord.Y != -1)
            {
                lastMouseDownCell = cellCoord;
                if (!isGameOver && !isGameWon && e.Button == MouseButtons.Left)
                {
                    isBoardMouseDown = true;
                    Invalidate();
                }
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isFacePressed)
            {
                isFacePressed = false;
                if (faceRect.Contains(e.Location))
                {
                    InitGame();
                    return;
                }
                Invalidate();
            }

            if (isBoardMouseDown)
            {
                isBoardMouseDown = false;
                Invalidate();
            }

            if (isGameOver || isGameWon) return;

            Point cellCoord = GetCellFromPoint(e.Location);
            if (cellCoord.X != -1 && cellCoord.Y != -1)
            {
                int c = cellCoord.X;
                int r = cellCoord.Y;

                if (e.Button == MouseButtons.Left)
                {
                    Cell cell = board[r, c];
                    if (cell.IsRevealed)
                    {
                        // 點擊已翻開的數字格支援連鎖快速翻開 (Chord)
                        ChordReveal(r, c);
                    }
                    else
                    {
                        RevealCell(r, c);
                    }
                    Invalidate();
                }
                else if (e.Button == MouseButtons.Right)
                {
                    ToggleFlag(r, c);
                    Invalidate();
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            // 滑鼠移動提示
        }

        private Point GetCellFromPoint(Point pt)
        {
            int relX = pt.X - boardStartX;
            int relY = pt.Y - boardStartY;
            if (relX < 0 || relY < 0) return new Point(-1, -1);

            int c = relX / cellSize;
            int r = relY / cellSize;

            if (r >= 0 && r < Rows && c >= 0 && c < TotalCols)
            {
                if (IsValidCell(r, c))
                {
                    return new Point(c, r);
                }
            }
            return new Point(-1, -1);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (secondsElapsed < 999)
            {
                secondsElapsed++;
                UpdateStatusText();
                // 僅重繪計時器區域以增強效能
                Invalidate(timerRect);
            }
        }

        // =============================================================
        // 5. 畫面繪製 (OnPaint)
        // =============================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 1. 繪製頂端資訊面板與外框
            DrawTopInfoPanel(g);

            // 2. 繪製踩地雷棋盤各儲存格
            DrawBoardCells(g);

            // 3. 繪製邊界線：主 9x9 矩形用黑色，突出部用鮮明紅色
            DrawBoardGridBorders(g);
        }

        /// <summary>
        /// 繪製上方資訊看板：尚未尋獲地雷數、笑臉表情按鈕、計時器
        /// </summary>
        private void DrawTopInfoPanel(Graphics g)
        {
            // 上方飾板背景 (微立體邊框風格)
            Rectangle topBanner = new Rectangle(boardStartX - 5, 28, (TotalCols * cellSize) + 10, 68);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
            using (Pen borderPen = new Pen(Color.FromArgb(160, 160, 160), 2))
            {
                g.FillRectangle(bgBrush, topBanner);
                g.DrawRectangle(borderPen, topBanner);
            }

            // 標題說明文字
            using (Font labelFont = new Font("Microsoft JhengHei", 9F, FontStyle.Bold))
            {
                g.DrawString("尚未尋獲地雷", labelFont, Brushes.DarkRed, 35, 32);
                g.DrawString("經過時間 (秒)", labelFont, Brushes.DarkBlue, 403, 32);
            }

            // 1. 尚未尋獲地雷數 (3 位 LED 數位管圖檔)
            int displayMines = Math.Max(-99, Math.Min(999, RemainingMines));
            DrawDigitalNumber(g, mineCounterRect.X, mineCounterRect.Y, displayMines, 3);

            // 2. 中央笑臉表情按鈕
            Image faceImg;
            if (isFacePressed)
            {
                faceImg = imageCache["face_pressed.jpg"];
            }
            else if (isGameOver)
            {
                faceImg = imageCache["face_lose.jpg"];
            }
            else if (isBoardMouseDown)
            {
                faceImg = imageCache["face_pressed.jpg"];
            }
            else
            {
                faceImg = imageCache["face_unpressed.jpg"];
            }
            g.DrawImage(faceImg, faceRect);
            using (Pen facePen = new Pen(Color.DarkGray, 1))
            {
                g.DrawRectangle(facePen, faceRect);
            }

            // 3. 計時器 (3 位 LED 數位管圖檔)
            int displayTime = Math.Min(999, secondsElapsed);
            DrawDigitalNumber(g, timerRect.X, timerRect.Y, displayTime, 3);

            // 4. 地圖提示說明
            using (Font tipFont = new Font("Microsoft JhengHei", 8.5F, FontStyle.Regular))
            {
                string infoStr = $"【主區域 9x9：10 個地雷】 ＋ 【右方紅色突出部 5x2：{protrusionMineCount} 個地雷】 ＝ 總共 {TotalMines} 個地雷";
                g.DrawString(infoStr, tipFont, Brushes.Black, boardStartX, 102);
            }
        }

        /// <summary>
        /// 利用 d0.jpg ~ d9.jpg 繪製經典 LED 數位管顯示
        /// </summary>
        private void DrawDigitalNumber(Graphics g, int x, int y, int value, int digits)
        {
            string strVal;
            if (value < 0)
            {
                strVal = value.ToString(); // 負號
            }
            else
            {
                strVal = value.ToString().PadLeft(digits, '0');
                if (strVal.Length > digits)
                {
                    strVal = strVal.Substring(strVal.Length - digits);
                }
            }

            int digitWidth = 19;
            int digitHeight = 34;

            // 數位管黑色凹槽背景
            Rectangle bg = new Rectangle(x - 2, y - 2, digits * digitWidth + 4, digitHeight + 4);
            g.FillRectangle(Brushes.Black, bg);

            for (int i = 0; i < strVal.Length; i++)
            {
                char ch = strVal[i];
                Rectangle destRect = new Rectangle(x + i * digitWidth, y, digitWidth, digitHeight);
                if (ch >= '0' && ch <= '9')
                {
                    string key = $"d{ch}.jpg";
                    if (imageCache.TryGetValue(key, out Image? img))
                    {
                        g.DrawImage(img, destRect);
                    }
                }
                else
                {
                    // 負號或空格
                    using (Pen p = new Pen(Color.Red, 3))
                    {
                        g.DrawLine(p, destRect.X + 3, destRect.Y + digitHeight / 2, destRect.Right - 3, destRect.Y + digitHeight / 2);
                    }
                }
            }
        }

        /// <summary>
        /// 繪製踩地雷各儲存格影像
        /// </summary>
        private void DrawBoardCells(Graphics g)
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (!IsValidCell(r, c)) continue;

                    Cell cell = board[r, c];
                    Rectangle rect = new Rectangle(boardStartX + c * cellSize, boardStartY + r * cellSize, cellSize, cellSize);

                    Image cellImage;

                    if (cell.IsRevealed)
                    {
                        if (cell.HasMine)
                        {
                            cellImage = cell.IsExploded ? imageCache["mine_red.jpg"] : imageCache["mine.jpg"];
                        }
                        else
                        {
                            string typeKey = $"type{cell.AdjacentMines}.jpg";
                            if (cell.AdjacentMines == 0 && imageCache.ContainsKey("type0.jpg"))
                            {
                                cellImage = imageCache["type0.jpg"];
                            }
                            else if (imageCache.TryGetValue(typeKey, out Image? typeImg))
                            {
                                cellImage = typeImg;
                            }
                            else
                            {
                                cellImage = imageCache["pressed.jpg"];
                            }
                        }
                    }
                    else
                    {
                        // 未翻開狀態
                        if (isGameOver)
                        {
                            // 失敗結束時揭露地雷與插錯的旗子
                            if (cell.IsFlagged && !cell.HasMine)
                            {
                                cellImage = imageCache["mine_wrong.jpg"];
                            }
                            else if (!cell.IsFlagged && cell.HasMine)
                            {
                                cellImage = imageCache["mine.jpg"];
                            }
                            else if (cell.IsFlagged && cell.HasMine)
                            {
                                cellImage = imageCache["flag.jpg"];
                            }
                            else
                            {
                                cellImage = imageCache["closed.jpg"];
                            }
                        }
                        else
                        {
                            // 進行中
                            cellImage = cell.IsFlagged ? imageCache["flag.jpg"] : imageCache["closed.jpg"];
                        }
                    }

                    // 繪製格紋底圖
                    g.DrawImage(cellImage, rect);

                    // 作弊模式：在地雷格上標記半透明紅點，方便檢測驗證
                    if (isCheatMode && cell.HasMine && !cell.IsRevealed)
                    {
                        using (SolidBrush cheatBrush = new SolidBrush(Color.FromArgb(160, 220, 20, 60)))
                        {
                            g.FillEllipse(cheatBrush, rect.X + 8, rect.Y + 8, rect.Width - 16, rect.Height - 16);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 繪製邊界線：主 9x9 矩形用黑色，突出部用紅色，完全呼應題目圖示
        /// </summary>
        private void DrawBoardGridBorders(Graphics g)
        {
            // 1. 儲存格細部網格線
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < TotalCols; c++)
                {
                    if (!IsValidCell(r, c)) continue;

                    Rectangle rect = new Rectangle(boardStartX + c * cellSize, boardStartY + r * cellSize, cellSize, cellSize);

                    if (board[r, c].IsInProtrusion)
                    {
                        // 突出部分：紅色網格線
                        using (Pen redInnerPen = new Pen(Color.Red, 1.5f))
                        {
                            g.DrawRectangle(redInnerPen, rect);
                        }
                    }
                    else
                    {
                        // 9x9 矩形主區域：黑色網格線
                        using (Pen blackInnerPen = new Pen(Color.FromArgb(80, 80, 80), 1f))
                        {
                            g.DrawRectangle(blackInnerPen, rect);
                        }
                    }
                }
            }

            // 2. 主 9x9 矩形外粗黑框
            using (Pen mainOuterPen = new Pen(Color.Black, 2.5f))
            {
                g.DrawRectangle(mainOuterPen, boardStartX, boardStartY, MainCols * cellSize, Rows * cellSize);
            }

            // 3. 突出區域外粗紅框 (Row 2~6, Col 9~10)
            int protX = boardStartX + MainCols * cellSize;
            int protY = boardStartY + 2 * cellSize;
            int protW = 2 * cellSize;
            int protH = 5 * cellSize;

            using (Pen protOuterPen = new Pen(Color.Red, 3f))
            {
                g.DrawRectangle(protOuterPen, protX, protY, protW, protH);
            }
        }

        public void RenderToBitmap(Bitmap bmp)
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(BackColor);
                OnPaint(new PaintEventArgs(g, new Rectangle(0, 0, bmp.Width, bmp.Height)));
            }
        }

        // =============================================================
        // 6. 選單事件處理
        // =============================================================
        private void MenuNewGame_Click(object sender, EventArgs e)
        {
            InitGame();
        }

        private void MenuMinesOption_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item)
            {
                menuMines1.Checked = false;
                menuMines2.Checked = false;
                menuMines3.Checked = false;
                menuMines4.Checked = false;
                menuMines5.Checked = false;

                item.Checked = true;

                if (item == menuMines1) protrusionMineCount = 1;
                else if (item == menuMines2) protrusionMineCount = 2;
                else if (item == menuMines3) protrusionMineCount = 3;
                else if (item == menuMines4) protrusionMineCount = 4;
                else if (item == menuMines5) protrusionMineCount = 5;

                InitGame();
            }
        }

        private void MenuCheat_Click(object sender, EventArgs e)
        {
            isCheatMode = menuCheat.Checked;
            Invalidate();
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
