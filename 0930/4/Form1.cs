using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _4
{
    public class Form1 : Form
    {
        private MenuStrip menuStrip = null!;
        private ToolStripMenuItem testMenuItem = null!;
        private ToolStripMenuItem showMapMenuItem = null!;
        private ToolStripMenuItem pokerShowMenuItem = null!;

        private Label lblTitle = null!;
        private Panel cardsPanel = null!;
        private PictureBox[] cardBoxes = null!;

        private const string StudentId = "113590051";
        private const int CardWidth = 71;
        private const int CardHeight = 96;

        // 花色對應列索引 (poker.png 共有 5 列，前 4 列為四種花色):
        // 0: 梅花 (Clubs)
        // 1: 方塊 (Diamonds)
        // 2: 紅心 (Hearts)
        // 3: 黑桃 (Spades)
        private static readonly Random rng = new Random();
        private Bitmap? pokerSprite;

        public Form1()
        {
            InitializeComponent();
            LoadPokerSprite();
            DisplayStudentIdCards();
        }

        private void InitializeComponent()
        {
            this.Text = "Form1";
            this.Size = new Size(760, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // MenuStrip (完全配合題目介面: Test, Show map, poker show)
            menuStrip = new MenuStrip();
            testMenuItem = new ToolStripMenuItem("Test");
            showMapMenuItem = new ToolStripMenuItem("Show map");
            pokerShowMenuItem = new ToolStripMenuItem("poker show");

            pokerShowMenuItem.Click += (s, e) => DisplayStudentIdCards();

            menuStrip.Items.Add(testMenuItem);
            menuStrip.Items.Add(showMapMenuItem);
            menuStrip.Items.Add(pokerShowMenuItem);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // 標題文字
            lblTitle = new Label
            {
                Text = $"以學號  {StudentId}  為例:",
                Font = new Font("標楷體", 20F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.Purple,
                AutoSize = true,
                Location = new Point(50, 48)
            };
            this.Controls.Add(lblTitle);

            // 撲克牌放置面板
            cardsPanel = new Panel
            {
                Location = new Point(50, 95),
                Size = new Size((CardWidth + 4) * StudentId.Length + 10, CardHeight + 10),
                AutoScroll = false
            };
            this.Controls.Add(cardsPanel);

            // PictureBox 陣列展示各張牌
            cardBoxes = new PictureBox[StudentId.Length];
            for (int i = 0; i < StudentId.Length; i++)
            {
                cardBoxes[i] = new PictureBox
                {
                    Size = new Size(CardWidth, CardHeight),
                    Location = new Point(i * (CardWidth + 2), 0),
                    SizeMode = PictureBoxSizeMode.Normal
                };
                cardsPanel.Controls.Add(cardBoxes[i]);
            }
        }

        private void LoadPokerSprite()
        {
            string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "poker.png");
            if (!File.Exists(imgPath))
            {
                imgPath = Path.Combine(Application.StartupPath, "poker.png");
            }
            if (!File.Exists(imgPath))
            {
                imgPath = "poker.png";
            }

            if (File.Exists(imgPath))
            {
                pokerSprite = new Bitmap(imgPath);
            }
        }

        private void DisplayStudentIdCards()
        {
            if (pokerSprite == null)
            {
                LoadPokerSprite();
                if (pokerSprite == null) return;
            }

            if (pokerSprite == null) return;

            Bitmap sprite = pokerSprite;
            for (int i = 0; i < StudentId.Length; i++)
            {
                char ch = StudentId[i];
                int col = MapCharToColumn(ch);
                // 隨機選四種花色之一 (0: 梅花, 1: 方塊, 2: 紅心, 3: 黑桃)
                int row = rng.Next(0, 4);

                Rectangle srcRect = new Rectangle(col * CardWidth, row * CardHeight, CardWidth, CardHeight);
                Bitmap cardBmp = sprite.Clone(srcRect, sprite.PixelFormat);

                if (cardBoxes[i].Image != null)
                {
                    cardBoxes[i].Image!.Dispose();
                }
                cardBoxes[i].Image = cardBmp;
            }
        }

        private int MapCharToColumn(char c)
        {
            // 規則:
            // 0 -> 以 10 表示 (直欄索引 9)
            // A -> 以 J 表示 (直欄索引 10)
            // B -> 以 Q 表示 (直欄索引 11)
            // 1~9 -> 索引 (數字 - 1)
            if (c == '0') return 9;
            if (c == 'A' || c == 'a') return 10;
            if (c == 'B' || c == 'b') return 11;

            if (char.IsDigit(c))
            {
                int val = c - '0';
                return val - 1;
            }

            return 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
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
