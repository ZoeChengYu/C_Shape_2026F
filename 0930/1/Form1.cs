using System;
using System.Windows.Forms;
using System.Drawing;

namespace _1
{
    public partial class Form1 : Form
    {
        private int[,] board;
        private int clickCount;
        private Random random;
        private Button btnShow;
        private TextBox txtDisplay;

        private void BtnShow_Click(object sender, EventArgs e)
        {
            clickCount++;
            if (clickCount == 1)
            {
                // First click: show zeros
                InitializeBoard();
                DisplayBoard();
            }
            else if (clickCount == 2)
            {
                // Second click: add mines
                PlaceMines();
                DisplayBoard();
            }
            else if (clickCount == 3)
            {
                // Third click: compute neighbor counts
                ComputeNeighborCounts();
                DisplayBoard();
            }
            else
            {
                // Reset after third click
                clickCount = 0;
                txtDisplay.Clear();
            }
        }

        private void InitializeBoard()
        {
            board = new int[9, 9];
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    board[i, j] = 0;
        }

        private void PlaceMines()
        {
            // Ensure board is initialized
            if (board == null) InitializeBoard();
            int mines = 10;
            int placed = 0;
            while (placed < mines)
            {
                int r = random.Next(0, 9);
                int c = random.Next(0, 9);
                if (board[r, c] != -1)
                {
                    board[r, c] = -1;
                    placed++;
                }
            }
        }

        private void ComputeNeighborCounts()
        {
            if (board == null) return;
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (board[i, j] == -1) continue;
                    int count = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        int nr = i + dr[k];
                        int nc = j + dc[k];
                        if (nr >= 0 && nr < 9 && nc >= 0 && nc < 9 && board[nr, nc] == -1)
                            count++;
                    }
                    board[i, j] = count;
                }
            }
        }

        private void DisplayBoard()
        {
            if (board == null) return;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    sb.Append(board[i, j].ToString().PadLeft(2));
                }
                sb.AppendLine();
            }
            txtDisplay.Text = sb.ToString();
        }

        public Form1()
        {
            InitializeComponent();
            // Initialize board and UI
            this.board = new int[9, 9];
            this.clickCount = 0;
            this.random = new Random();

            // Create Show button
            btnShow = new Button();
            btnShow.Text = "Show";
            btnShow.Location = new System.Drawing.Point(10, 10);
            btnShow.Size = new System.Drawing.Size(75, 30);
            btnShow.Click += BtnShow_Click;
            this.Controls.Add(btnShow);

            // Create multiline TextBox to display the board
            txtDisplay = new TextBox();
            txtDisplay.Multiline = true;
            txtDisplay.Font = new System.Drawing.Font("Consolas", 10);
            txtDisplay.Location = new System.Drawing.Point(10, 50);
            txtDisplay.Size = new System.Drawing.Size(400, 300);
            txtDisplay.ScrollBars = ScrollBars.Both;
            this.Controls.Add(txtDisplay);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
