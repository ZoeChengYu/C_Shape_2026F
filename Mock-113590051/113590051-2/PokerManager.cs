using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;

namespace PokerClubs
{
    public class PokerManager
    {
        public const int CardWidth = 71;
        public const int CardHeight = 96;
        public const int TotalCards = 13;

        public static readonly string[] CardNames = new string[]
        {
            "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"
        };

        private Image[] clubsCards = new Image[TotalCards];

        public PokerManager()
        {
            LoadAndSliceClubs();
        }

        public Image GetCard(int index)
        {
            if (index < 0 || index >= TotalCards)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return clubsCards[index];
        }

        public string GetCardName(int index)
        {
            if (index < 0 || index >= TotalCards) return "";
            return CardNames[index];
        }

        private void LoadAndSliceClubs()
        {
            using (Bitmap sheet = LoadPokerSheet())
            {
                // 題意指定：以 poker Clubs (梅花，第 0 列) 依序擷取 A, 2, 3, ..., K
                for (int i = 0; i < TotalCards; i++)
                {
                    Rectangle srcRect = new Rectangle(i * CardWidth, 0, CardWidth, CardHeight);
                    Bitmap cardBmp = new Bitmap(CardWidth, CardHeight);
                    using (Graphics g = Graphics.FromImage(cardBmp))
                    {
                        g.DrawImage(sheet, new Rectangle(0, 0, CardWidth, CardHeight), srcRect, GraphicsUnit.Pixel);
                    }
                    clubsCards[i] = cardBmp;
                }
            }
        }

        private Bitmap LoadPokerSheet()
        {
            string[] searchPaths = new string[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photo", "poker.png"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\photo", "poker.png"),
                Path.Combine(Application.StartupPath, "photo", "poker.png"),
                @"c:\Users\ChengYu\Desktop\C#\Mock-113590051\113590051-2\photo\poker.png"
            };

            foreach (var path in searchPaths)
            {
                if (File.Exists(path))
                {
                    return new Bitmap(path);
                }
            }

            // 若找不到本機圖檔，備援自題目指定網址下載
            try
            {
                using var client = new HttpClient();
                byte[] data = client.GetByteArrayAsync("http://122.116.46.152/~richwang/exercise/images/poker.png").GetAwaiter().GetResult();
                using var ms = new MemoryStream(data);
                return new Bitmap(ms);
            }
            catch (Exception ex)
            {
                throw new FileNotFoundException("找不到 poker.png，且無法連線下載。", ex);
            }
        }
    }
}
