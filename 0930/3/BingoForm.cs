// File: C:\Users\ChengYu\Desktop\C#\0930\3\BingoForm.cs
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace _3
{
    public class BingoForm : Form
    {
        private readonly TableLayoutPanel _table;
        private readonly Random _rand = new();

        public BingoForm()
        {
            Text = "Bingo 5×5";
            Size = new Size(420, 440);
            StartPosition = FormStartPosition.CenterScreen;

            _table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5,
                ColumnCount = 5,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };

            for (int i = 0; i < 5; i++)
            {
                _table.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
                _table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            }

            PopulateCells();
            Controls.Add(_table);
        }

        private void PopulateCells()
        {
            var numbers = Enumerable.Range(1, 25)
                                    .OrderBy(_ => _rand.Next())
                                    .ToArray();
            int idx = 0;
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    var lbl = new Label
                    {
                        Text = numbers[idx++].ToString(),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill,
                        Font = new Font(FontFamily.GenericSansSerif, 14F, FontStyle.Bold),
                        BackColor = Color.White,
                        Margin = new Padding(2)
                    };
                    lbl.Click += Cell_Click;
                    _table.Controls.Add(lbl, c, r);
                }
            }
        }

        private void Cell_Click(object? sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.Text = "#";
            }
        }
    }
}
