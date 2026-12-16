using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace _2
{
    public partial class Form1 : Form
    {
        // 可設定列數與行數 (row * col 必須為偶數)
        private int rows = 5;
        private int cols = 4;

        private const int cardWidth = 71;
        private const int cardHeight = 96;
        private const int spacing = 10;

        // 牌背圖片 (六種牌背中隨機選一種)
        private Image backImage = null!;

        // 52 張撲克牌正面圖形快取 (index: 0 ~ 51)
        private readonly Image[] faceImages = new Image[52];

        // 每一張卡牌對應的正面卡牌編號 (0 ~ 51)
        private readonly Dictionary<PictureBox, int> cardMap = new Dictionary<PictureBox, int>();

        // 記錄每一張卡牌目前是否翻開
        private readonly Dictionary<PictureBox, bool> isFlippedMap = new Dictionary<PictureBox, bool>();

        private readonly Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "撲克成對記憶遊戲";
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if ((rows * cols) % 2 != 0)
            {
                MessageBox.Show("row * col 的值必須為偶數！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((rows * cols / 2) > 52)
            {
                MessageBox.Show("卡牌對數不能超過 52 對！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadPokerSheet();
            InitializeGame();
        }

        private void LoadPokerSheet()
        {
            string imgPath = Path.Combine(Application.StartupPath, "Resources", "poker.png");
            if (!File.Exists(imgPath))
            {
                imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Resources\poker.png");
                imgPath = Path.GetFullPath(imgPath);
            }

            if (!File.Exists(imgPath))
            {
                MessageBox.Show($"找不到圖片資源：{imgPath}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using Bitmap sheet = new Bitmap(imgPath);

            // 裁切 52 張撲克正面 (前 4 列，每列 13 張，每張 71x96)
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 13; c++)
                {
                    Rectangle rect = new Rectangle(c * cardWidth, r * cardHeight, cardWidth, cardHeight);
                    faceImages[r * 13 + c] = sheet.Clone(rect, sheet.PixelFormat);
                }
            }

            // 第 5 列 (r = 4) 前 6 張為 6 種牌背圖案，隨機選一種
            int backIndex = rand.Next(6); // 0 ~ 5
            Rectangle backRect = new Rectangle(backIndex * cardWidth, 4 * cardHeight, cardWidth, cardHeight);
            backImage = sheet.Clone(backRect, sheet.PixelFormat);
        }

        private void InitializeGame()
        {
            this.Controls.Clear();
            cardMap.Clear();
            isFlippedMap.Clear();

            int totalCards = rows * cols;
            int pairCount = totalCards / 2;

            // 隨機自 52 張牌中挑出 pairCount 張不重複的牌
            List<int> chosenCards = Enumerable.Range(0, 52).OrderBy(_ => rand.Next()).Take(pairCount).ToList();

            // 每一張牌複製一份成對 (共 row * col 張)
            List<int> deck = new List<int>();
            foreach (int cardId in chosenCards)
            {
                deck.Add(cardId);
                deck.Add(cardId);
            }

            // 洗牌
            deck = deck.OrderBy(_ => rand.Next()).ToList();

            // 設定視窗大小
            int totalWidth = cols * (cardWidth + spacing) + spacing;
            int totalHeight = rows * (cardHeight + spacing) + spacing;
            this.ClientSize = new Size(totalWidth, totalHeight);

            // 鋪滿卡牌
            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    PictureBox pb = new PictureBox
                    {
                        Size = new Size(cardWidth, cardHeight),
                        Location = new Point(spacing + c * (cardWidth + spacing), spacing + r * (cardHeight + spacing)),
                        Image = backImage,
                        SizeMode = PictureBoxSizeMode.Normal,
                        BorderStyle = BorderStyle.FixedSingle,
                        Cursor = Cursors.Hand
                    };

                    int cardId = deck[idx++];
                    cardMap[pb] = cardId;
                    isFlippedMap[pb] = false;

                    pb.Click += Card_Click;
                    this.Controls.Add(pb);
                }
            }
        }

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is not PictureBox pb) return;

            // 切換正面或背面
            bool flipped = isFlippedMap[pb];
            if (!flipped)
            {
                // 翻至正面
                int cardId = cardMap[pb];
                pb.Image = faceImages[cardId];
                isFlippedMap[pb] = true;
            }
            else
            {
                // 翻回背面
                pb.Image = backImage;
                isFlippedMap[pb] = false;
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
