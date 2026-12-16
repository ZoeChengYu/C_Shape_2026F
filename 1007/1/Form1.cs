using System.Drawing.Drawing2D;

namespace _1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
            this.Resize += (s, e) => Invalidate();
            this.DoubleBuffered = true;
        }

        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 圓形半徑與直徑
            float r = 40f;
            float d = 2 * r;

            // 三角堆疊的行數 (1, 2, 3, 4)
            int rows = 4;

            // 行與行之間的垂直中心距為 sqrt(3) * r (相切緊密排列)
            float verticalSpacing = (float)(Math.Sqrt(3) * r);

            // 計算圖形總寬度與總高度
            float totalWidth = (rows - 1) * d + d; // 底層4個圓寬度 = 4 * d
            float totalHeight = (rows - 1) * verticalSpacing + d;

            // 置中繪製的起始基準點 (最頂層圓的中心 X, 最頂層圓的頂部 Y)
            float startCenterX = (this.ClientSize.Width) / 2f;
            float startTopY = (this.ClientSize.Height - totalHeight) / 2f;

            using Pen pen = new Pen(Color.Blue, 2f);

            for (int row = 0; row < rows; row++)
            {
                int count = row + 1; // 該層的圓個數 (1, 2, 3, 4)
                float cy = startTopY + r + row * verticalSpacing;
                // 該層圓形中心 X 起始位置
                float rowStartX = startCenterX - (row * d) / 2f;

                for (int col = 0; col < count; col++)
                {
                    float cx = rowStartX + col * d;
                    g.DrawEllipse(pen, cx - r, cy - r, d, d);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
