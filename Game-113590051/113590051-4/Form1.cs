using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace _113590051_4
{
    public partial class Form1 : Form
    {
        // ── 「諭」字 32×32 點陣 (由系統字型 msjh.ttc 轉換) ──
        // 1 = 繪製一張 ♦ 牌；0 = 黑色背景
        private static readonly int[,] CharBitmap =
        {
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 0
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 1
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 2
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 3
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 4
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 5
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 6
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 7
            { 0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0 }, // row 8
            { 0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,1,1,1,0,0,0,0,0,0,0,0,0,0 }, // row 9
            { 0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,0,0,0,0,0,0,0,0,0 }, // row 10
            { 0,0,0,1,1,1,1,1,1,1,1,1,0,0,0,0,0,1,1,1,0,1,1,1,0,0,0,0,0,0,0,0 }, // row 11
            { 0,0,0,1,1,1,1,1,1,1,1,1,0,0,0,0,1,1,1,0,0,0,1,1,1,0,0,0,0,0,0,0 }, // row 12
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,0,0,0,0,0,1,1,1,1,0,0,0,0,0 }, // row 13
            { 0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,0,0,0,0 }, // row 14
            { 0,0,0,0,1,1,1,1,1,1,1,0,1,1,1,0,1,1,1,1,1,1,1,1,1,0,1,1,1,0,0,0 }, // row 15
            { 0,0,0,0,1,1,1,1,1,1,1,0,1,1,0,0,1,1,1,1,1,1,1,1,1,0,0,1,1,0,0,0 }, // row 16
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0 }, // row 17
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0 }, // row 18
            { 0,0,0,0,1,1,1,1,1,1,1,0,0,1,1,1,1,1,1,1,0,0,0,0,0,0,1,1,0,0,0,0 }, // row 19
            { 0,0,0,0,1,1,1,1,1,1,1,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 20
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 21
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 22
            { 0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 23
            { 0,0,0,0,1,1,1,1,1,1,1,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 24
            { 0,0,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,0,0,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 25
            { 0,0,0,0,1,1,0,0,0,1,1,0,0,1,1,0,0,0,0,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 26
            { 0,0,0,0,1,1,0,0,0,1,1,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 27
            { 0,0,0,0,1,1,0,0,0,1,1,0,0,1,1,1,1,1,1,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 28
            { 0,0,0,0,1,1,0,0,0,1,1,0,0,1,1,0,0,0,0,1,0,0,1,1,0,0,1,1,0,0,0,0 }, // row 29
            { 0,0,0,0,1,1,0,0,0,1,1,0,0,1,0,0,0,0,0,1,0,0,0,0,0,0,1,1,0,0,0,0 }, // row 30
            { 0,0,0,0,1,1,1,1,1,1,1,0,1,1,0,0,0,0,0,1,0,0,0,0,0,0,1,1,0,0,0,0 }, // row 31
        };

        private const int GridRows = 32;
        private const int GridCols = 32;

        // poker.png: 13 欄(A→K) × 4 列(♠♥♦♣), 每張牌 71×120 px
        private static readonly string PokerPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            @"..\..\..\..\ImagesForMidterm\ImagesForMidterm\ImageMaterial\poker.png");

        private const int CardW = 71;
        private const int CardH = 120;
        private const int DiamondRow = 2; // 0=♠ 1=♥ 2=♦ 3=♣

        private Bitmap? _result;

        public Form1()
        {
            InitializeComponent();
            Text = "諭 – Poker Diamonds Dot-Matrix";
            DoubleBuffered = true;
            AutoScroll = true;

            // ── 建立並儲存點陣圖 ──
            _result = BuildCharBitmap();
            string savePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "yu_diamonds.png");
            _result.Save(savePath, ImageFormat.Png);
            Text += $"  →  已存至: {savePath}";

            // 視窗大小（上限 1200×850，可捲動）
            ClientSize = new Size(
                Math.Min(_result.Width + 20, 1200),
                Math.Min(_result.Height + 60, 850));
        }

        /// <summary>
        /// 從 poker.png 擷取 ♦ 的 13 張牌（A,2,…,K），
        /// 依「諭」字點陣循環繪製到黑色 Bitmap。
        /// </summary>
        private Bitmap BuildCharBitmap()
        {
            string fullPath = Path.GetFullPath(PokerPath);
            using var sheet = new Bitmap(fullPath);

            // 擷取 13 張 ♦ 牌（col 0=A … col 12=K, row 2=♦）
            var diamonds = new Bitmap[13];
            for (int i = 0; i < 13; i++)
            {
                var src = new Rectangle(i * CardW, DiamondRow * CardH, CardW, CardH);
                diamonds[i] = sheet.Clone(src, sheet.PixelFormat);
            }

            // 建立結果圖（黑色背景）
            int bmpW = GridCols * CardW;
            int bmpH = GridRows * CardH;
            var result = new Bitmap(bmpW, bmpH, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(result);
            g.Clear(Color.Black);

            // 依點陣逐格繪製，A→2→…→K→A 循環
            int cardIndex = 0;
            for (int row = 0; row < GridRows; row++)
            {
                for (int col = 0; col < GridCols; col++)
                {
                    if (CharBitmap[row, col] == 1)
                    {
                        int x = col * CardW;
                        int y = row * CardH;
                        g.DrawImage(diamonds[cardIndex % 13], x, y, CardW, CardH);
                        cardIndex++;
                    }
                }
            }

            foreach (var card in diamonds) card.Dispose();
            return result;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_result != null)
                e.Graphics.DrawImage(_result, 0, 0);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _result?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
