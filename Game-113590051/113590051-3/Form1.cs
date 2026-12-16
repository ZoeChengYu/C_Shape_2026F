using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace _113590051_3
{
    public partial class Form1 : Form
    {
        // 畫布大小與影像相同 (612x612)
        private const int CanvasW = 612;
        private const int CanvasH = 612;

        // 用於繪圖的 Bitmap (顯示於 PictureBox)
        private Bitmap _canvas = null!;
        // 背景影像 (sunset-with-snoopy.jpg)
        private Bitmap _bgImage = null!;

        // 邊界線顏色 (用於 flood fill 的邊界判斷)
        private Color _borderColor = Color.Black;

        private PictureBox _pictureBox = null!;

        public Form1()
        {
            InitializeComponent();
            LoadResources();
            SetupCanvas();
        }

        private void LoadResources()
        {
            // 尋找影像路徑 (相對於 exe 或從 ImagesForMidterm)
            string? imgPath = FindImagePath("sunset-with-snoopy.jpg");
            if (!string.IsNullOrEmpty(imgPath) && File.Exists(imgPath))
            {
                _bgImage = new Bitmap(imgPath);
                // 確保大小正確
                if (_bgImage.Width != CanvasW || _bgImage.Height != CanvasH)
                {
                    var scaled = new Bitmap(_bgImage, CanvasW, CanvasH);
                    _bgImage.Dispose();
                    _bgImage = scaled;
                }
            }
            else
            {
                // fallback: 純色背景
                _bgImage = new Bitmap(CanvasW, CanvasH);
                using var g = Graphics.FromImage(_bgImage);
                g.Clear(Color.OrangeRed);
            }
        }

        private string FindImagePath(string filename)
        {
            // 從 exe 目錄向上尋找
            var dirs = new[]
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\..\"),
            };
            foreach (var dir in dirs)
            {
                // 遞迴搜尋
                try
                {
                    var files = Directory.GetFiles(Path.GetFullPath(dir), filename, SearchOption.AllDirectories);
                    if (files.Length > 0) return files[0];
                }
                catch { }
            }
            return string.Empty;
        }

        private void SetupCanvas()
        {
            _canvas = new Bitmap(CanvasW, CanvasH, PixelFormat.Format32bppArgb);
            DrawShapes();

            _pictureBox = new PictureBox
            {
                Size = new Size(CanvasW, CanvasH),
                Location = new Point(0, 0),
                Image = _canvas,
                SizeMode = PictureBoxSizeMode.Normal
            };
            _pictureBox.MouseClick += PictureBox_MouseClick;

            // 調整 Form 大小以容納畫布
            this.ClientSize = new Size(CanvasW, CanvasH);
            this.Text = "FloodFill 轉場效果";
            this.Controls.Add(_pictureBox);
        }

        /// <summary>
        /// 在 _canvas 上繪製幾何分割線（使用黑色作為邊界）
        /// </summary>
        private void DrawShapes()
        {
            using var g = Graphics.FromImage(_canvas);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

            // 為了讓 flood fill 正確辨識邊界，使用黑色且寬度為 1
            using var pen = new Pen(_borderColor, 1f);

            int W = CanvasW;
            int H = CanvasH;
            int half = W / 2; // 306

            // 外框矩形
            g.DrawRectangle(pen, 0, 0, W - 1, H - 1);

            // 參考圖：四段弧線將正方形分成 5 個區域
            // 弧線設計（模仿範例圖的 S 型分割）：
            //
            //  ┌────────────────────┐
            //  │    1    │    2     │
            //  │      ╮  │  ╭       │
            //  │         │          │
            //  ├─────────┼──────────┤
            //  │         │          │
            //  │      ╰  │  ╯       │
            //  │    3    │    4     │
            //  └────────────────────┘
            //       (5 在中間？)
            //
            // 根據範例圖分析：
            // 藍色弧：左上角為圓心(0,0)，半徑 half，從 0° 掃到 90°
            // 紅色弧：右上角為圓心(W,0)，半徑 half，從 90° 掃到 180°（但中心在右上，所以弧往左）
            // 綠色弧：左下角為圓心(0,H)，半徑 half，從 270° 掃到 360°（往上右）
            // 粉色弧：右下角為圓心(W,H)，半徑 half，從 180° 掃到 270°（往左上）
            //
            // DrawArc 參數: (pen, x, y, width, height, startAngle, sweepAngle)
            // 其中 (x,y) 是外接矩形的左上角

            // 藍色弧：圓心在 (0, 0)，半徑 half
            // 外接矩形左上 = (-half, -half)，大小 = (2*half, 2*half)
            // 從 0° 到 90°
            g.DrawArc(pen, -half, -half, 2 * half, 2 * half, 0, 90);

            // 紅色弧：圓心在 (W, 0)，半徑 half
            // 外接矩形左上 = (W - half, -half)
            // 從 90° 到 180°
            g.DrawArc(pen, W - half, -half, 2 * half, 2 * half, 90, 90);

            // 綠色弧：圓心在 (0, H)，半徑 half
            // 外接矩形左上 = (-half, H - half)
            // 從 270° 到 360°（即 -90° 到 0°，sweepAngle = 90）
            g.DrawArc(pen, -half, H - half, 2 * half, 2 * half, 270, 90);

            // 粉色弧：圓心在 (W, H)，半徑 half
            // 外接矩形左上 = (W - half, H - half)
            // 從 180° 到 270°
            g.DrawArc(pen, W - half, H - half, 2 * half, 2 * half, 180, 90);
        }

        private void PictureBox_MouseClick(object? sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;

            // 確保點擊在畫布內
            if (x < 0 || x >= CanvasW || y < 0 || y >= CanvasH) return;

            // 如果點擊到邊界線則忽略
            Color clickedColor = _canvas.GetPixel(x, y);
            if (IsBlack(clickedColor)) return;

            // 執行 flood fill，用背景影像對應區域填充
            FloodFill(x, y, clickedColor);

            _pictureBox.Invalidate();
        }

        /// <summary>
        /// BFS Flood Fill：將從 (startX, startY) 開始，與 targetColor 相同的連通區域
        /// 替換成背景影像對應位置的像素。
        /// </summary>
        private void FloodFill(int startX, int startY, Color targetColor)
        {
            // 鎖定 bitmap 以加速像素存取
            var rect = new Rectangle(0, 0, CanvasW, CanvasH);
            BitmapData canvasData = _canvas.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            BitmapData bgData = _bgImage.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            int stride = canvasData.Stride;
            int pixelSize = 4; // 32bppArgb

            unsafe
            {
                byte* canvasPtr = (byte*)canvasData.Scan0;
                byte* bgPtr = (byte*)bgData.Scan0;

                // 目標顏色的 ARGB bytes
                uint targetArgb = (uint)targetColor.ToArgb();

                // 黑色邊界的 ARGB
                uint blackArgb = (uint)Color.Black.ToArgb();

                var queue = new Queue<(int x, int y)>();
                queue.Enqueue((startX, startY));

                // 用 visited 陣列避免重複
                bool[,] visited = new bool[CanvasH, CanvasW];
                visited[startY, startX] = true;

                while (queue.Count > 0)
                {
                    var (cx, cy) = queue.Dequeue();

                    // 取得目前像素的顏色
                    int offset = cy * stride + cx * pixelSize;
                    uint curArgb = *(uint*)(canvasPtr + offset);

                    // 如果不是目標顏色（已被填充或是邊界），跳過
                    if (curArgb != targetArgb) continue;

                    // 用背景影像的對應像素填充
                    uint bgPixel = *(uint*)(bgPtr + offset);
                    *(uint*)(canvasPtr + offset) = bgPixel;

                    // 四方向擴展
                    if (cx > 0 && !visited[cy, cx - 1]) { visited[cy, cx - 1] = true; queue.Enqueue((cx - 1, cy)); }
                    if (cx < CanvasW - 1 && !visited[cy, cx + 1]) { visited[cy, cx + 1] = true; queue.Enqueue((cx + 1, cy)); }
                    if (cy > 0 && !visited[cy - 1, cx]) { visited[cy - 1, cx] = true; queue.Enqueue((cx, cy - 1)); }
                    if (cy < CanvasH - 1 && !visited[cy + 1, cx]) { visited[cy + 1, cx] = true; queue.Enqueue((cx, cy + 1)); }
                }
            }

            _canvas.UnlockBits(canvasData);
            _bgImage.UnlockBits(bgData);

            // 重新繪製邊界線（flood fill 後疊回去）
            RedrawBorder();
        }

        /// <summary>
        /// Flood fill 後重新在 canvas 上繪製邊界線，確保線條不被蓋掉
        /// </summary>
        private void RedrawBorder()
        {
            using var g = Graphics.FromImage(_canvas);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            using var pen = new Pen(_borderColor, 1f);

            int W = CanvasW;
            int H = CanvasH;
            int half = W / 2;

            g.DrawRectangle(pen, 0, 0, W - 1, H - 1);
            g.DrawArc(pen, -half, -half, 2 * half, 2 * half, 0, 90);
            g.DrawArc(pen, W - half, -half, 2 * half, 2 * half, 90, 90);
            g.DrawArc(pen, -half, H - half, 2 * half, 2 * half, 270, 90);
            g.DrawArc(pen, W - half, H - half, 2 * half, 2 * half, 180, 90);
        }

        private static bool IsBlack(Color c)
        {
            return c.R < 30 && c.G < 30 && c.B < 30;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _canvas?.Dispose();
            _bgImage?.Dispose();
        }
    }
}
