using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _1
{
    public partial class Form1 : Form
    {
        private const int CardWidth = 71;
        private const int CardHeight = 96;
        private const int CardCount = 13;

        // 4種花色順序：0: 梅花 (Clubs), 1: 方塊 (Diamonds), 2: 愛心 (Hearts), 3: 黑桃 (Spades)
        private int currentSuit = 0;

        private Bitmap? pokerSprite;
        private readonly PictureBox[] cardBoxes = new PictureBox[CardCount];

        // 拖曳狀態變數
        private bool isDragging = false;
        private Point dragCursorOffset;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadPokerSprite();
            CreatePokerCards();
        }

        private void LoadPokerSprite()
        {
            string[] possiblePaths = new string[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "poker.png"),
                Path.Combine(Application.StartupPath, "poker.png"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\poker.png"),
                "poker.png"
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    pokerSprite = new Bitmap(path);
                    return;
                }
            }

            MessageBox.Show("找不到 poker.png 圖檔！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void CreatePokerCards()
        {
            if (pokerSprite == null) return;

            Random rnd = new Random();

            int minX = 10;
            int maxX = Math.Max(minX, this.ClientSize.Width - CardWidth - 20);
            int minY = menuStrip1.Height + 10;
            int maxY = Math.Max(minY, this.ClientSize.Height - CardHeight - 20);

            for (int i = 0; i < CardCount; i++)
            {
                int randomX = rnd.Next(minX, maxX);
                int randomY = rnd.Next(minY, maxY);

                PictureBox pb = new PictureBox
                {
                    Size = new Size(CardWidth, CardHeight),
                    Location = new Point(randomX, randomY),
                    SizeMode = PictureBoxSizeMode.Normal,
                    Tag = i, // 記錄點數 index: 0(A) ~ 12(K)
                    Cursor = Cursors.Hand
                };

                pb.MouseDown += Poker_MouseDown;
                pb.MouseMove += Poker_MouseMove;
                pb.MouseUp += Poker_MouseUp;

                cardBoxes[i] = pb;
                this.Controls.Add(pb);
            }

            UpdateCardsDisplay();
        }

        private void UpdateCardsDisplay()
        {
            if (pokerSprite == null) return;

            for (int i = 0; i < CardCount; i++)
            {
                if (cardBoxes[i] == null) continue;

                int rankIndex = cardBoxes[i].Tag is int val ? val : i;
                Rectangle srcRect = new Rectangle(rankIndex * CardWidth, currentSuit * CardHeight, CardWidth, CardHeight);

                Bitmap cardImage = pokerSprite.Clone(srcRect, pokerSprite.PixelFormat);

                if (cardBoxes[i].Image != null)
                {
                    cardBoxes[i].Image!.Dispose();
                }
                cardBoxes[i].Image = cardImage;
            }
        }

        private void changeSuitMenuItem_Click(object? sender, EventArgs e)
        {
            // 在四種花色間循環更換 (0 -> 1 -> 2 -> 3 -> 0)
            currentSuit = (currentSuit + 1) % 4;
            UpdateCardsDisplay();
        }

        private void Poker_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && sender is PictureBox pb)
            {
                isDragging = true;
                dragCursorOffset = e.Location;
                pb.BringToFront(); // 拖曳時置於最頂層
            }
        }

        private void Poker_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging && sender is PictureBox pb)
            {
                pb.Left += e.X - dragCursorOffset.X;
                pb.Top += e.Y - dragCursorOffset.Y;
            }
        }

        private void Poker_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();

                if (pokerSprite != null)
                {
                    pokerSprite.Dispose();
                    pokerSprite = null;
                }

                for (int i = 0; i < cardBoxes.Length; i++)
                {
                    if (cardBoxes[i]?.Image != null)
                    {
                        cardBoxes[i].Image?.Dispose();
                    }
                }
            }
            base.Dispose(disposing);
        }
    }
}
