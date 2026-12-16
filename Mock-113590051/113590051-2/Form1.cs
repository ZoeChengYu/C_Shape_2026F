using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PokerClubs
{
    public partial class Form1 : Form
    {
        private PokerManager pokerManager = null!;
        private PictureBox pbPoker = null!;
        private Label lblInfo = null!;
        private int currentCardIndex = -1;
        private bool autoCapture;

        public Form1(bool autoCapture = false)
        {
            this.autoCapture = autoCapture;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Poker Clubs (梅花 A -> K 循環呈現)";
            this.Size = new Size(800, 600);
            this.MinimumSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.DoubleBuffered = true;

            // 頂部提示資訊列
            lblInfo = new Label
            {
                Text = "請在表單上任意點擊滑鼠：撲克牌將以點選處為中心依序出現 (A, 2, 3 ... K 循環)",
                Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.FromArgb(255, 255, 255),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 42
            };
            // 讓點擊資訊列也能觸發撲克牌點擊
            lblInfo.MouseDown += (s, e) =>
            {
                Point formPoint = this.PointToClient(lblInfo.PointToScreen(e.Location));
                HandleMouseClickAt(formPoint);
            };

            // 撲克牌顯示控制項 (PictureBox)
            pbPoker = new PictureBox
            {
                Size = new Size(PokerManager.CardWidth, PokerManager.CardHeight),
                SizeMode = PictureBoxSizeMode.Normal,
                Visible = false,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            // 點擊撲克牌本身亦切換下一張並以點擊處為中心
            pbPoker.MouseDown += (s, e) =>
            {
                Point formPoint = this.PointToClient(pbPoker.PointToScreen(e.Location));
                HandleMouseClickAt(formPoint);
            };

            // 表單本身的滑鼠點擊事件
            this.MouseDown += (s, e) =>
            {
                HandleMouseClickAt(e.Location);
            };

            this.Controls.Add(pbPoker);
            this.Controls.Add(lblInfo);

            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            pokerManager = new PokerManager();

            if (autoCapture)
            {
                this.Shown += (s, args) => RunAutoSimulationAndCapture();
            }
        }

        /// <summary>
        /// 處理點擊事件：
        /// 1. 每點一次將 Poker 圖形依序切換為 A,2,3,4,5,6,7,8,9,10,J,Q,K，到 K 後再循環回 A
        /// 2. 滑鼠所在位置為圖形的中心點
        /// </summary>
        public void HandleMouseClickAt(Point clickPoint)
        {
            if (pokerManager == null) return;

            // 循環遞增：0(A) ~ 12(K)
            currentCardIndex = (currentCardIndex + 1) % PokerManager.TotalCards;

            // 取得對應梅花卡牌圖形
            pbPoker.Image = pokerManager.GetCard(currentCardIndex);

            // 計算撲克牌左上角座標，使滑鼠點剛好位在圖形的中心點
            int left = clickPoint.X - (PokerManager.CardWidth / 2);
            int top = clickPoint.Y - (PokerManager.CardHeight / 2);

            pbPoker.Location = new Point(left, top);
            pbPoker.Visible = true;
            pbPoker.BringToFront();

            string cardName = pokerManager.GetCardName(currentCardIndex);
            lblInfo.Text = $"目前撲克牌: 梅花 {cardName} (第 {currentCardIndex + 1}/13 張) | 中心點: ({clickPoint.X}, {clickPoint.Y})";
        }

        /// <summary>
        /// 自動化測試模擬與截圖
        /// </summary>
        private void RunAutoSimulationAndCapture()
        {
            // 模擬數次點擊
            // 點擊 1: 表單中心 (400, 300) -> 梅花 A
            HandleMouseClickAt(new Point(400, 300));
            Application.DoEvents();

            // 點擊 2: (250, 200) -> 梅花 2
            HandleMouseClickAt(new Point(250, 200));
            Application.DoEvents();

            // 點擊 3: (550, 380) -> 梅花 3
            HandleMouseClickAt(new Point(550, 380));
            Application.DoEvents();

            SaveWindowScreenshot();
            Application.Exit();
        }

        private void SaveWindowScreenshot()
        {
            try
            {
                Bitmap bmp = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));

                string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "poker_demo.png");
                string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\poker_demo.png"));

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
