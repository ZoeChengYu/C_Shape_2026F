using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace GuessNumberGame
{
    public class MultiColumnTranscriptControl : UserControl
    {
        private List<List<string>> columns = new List<List<string>>();
        private int maxLinesPerColumn = 25; // 附圖規格：第一欄容納 25 行（標題 + 5 個猜測區塊）
        private float lineHeight = 15.2f;
        private int columnWidth = 200;
        private int columnPadding = 4;

        private string currentInput = "";
        private bool isGameOver = false;
        private System.Windows.Forms.Timer cursorTimer = null!;
        private bool showCursor = true;
        private ContextMenuStrip contextMenu = null!;

        public MultiColumnTranscriptControl()
        {
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                           ControlStyles.AllPaintingInWmPaint |
                           ControlStyles.UserPaint |
                           ControlStyles.ResizeRedraw, true);

            this.BackColor = Color.White;
            this.AutoScroll = true;
            this.Font = new Font("Consolas", 10F, FontStyle.Regular);

            InitContextMenu();
            InitCursorTimer();
            Reset();
        }

        private void InitCursorTimer()
        {
            cursorTimer = new System.Windows.Forms.Timer();
            cursorTimer.Interval = 500;
            cursorTimer.Tick += (s, e) =>
            {
                showCursor = !showCursor;
                if (!isGameOver)
                {
                    this.Invalidate();
                }
            };
            cursorTimer.Start();
        }

        private void InitContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            ToolStripMenuItem copyItem = new ToolStripMenuItem("複製歷程 (Copy Log)");
            copyItem.Click += (s, e) =>
            {
                string text = GetMultiColumnText();
                if (!string.IsNullOrEmpty(text))
                {
                    Clipboard.SetText(text);
                }
            };
            contextMenu.Items.Add(copyItem);
            this.ContextMenuStrip = contextMenu;
        }

        public void Reset()
        {
            columns.Clear();
            List<string> col0 = new List<string>
            {
                "Bulls & Cows Game:"
            };
            columns.Add(col0);
            currentInput = "";
            isGameOver = false;
            UpdateContentLayout();
        }

        public void SetCurrentInput(string input)
        {
            currentInput = input;
            this.Invalidate();
        }

        public void SetGameOver(bool over)
        {
            isGameOver = over;
            this.Invalidate();
        }

        public void AddGuessBlock(string guess, List<string> allRecords, bool isCorrect = false, string winNumber = "")
        {
            List<string> block = new List<string>
            {
                $"Your guess: {guess}"
            };

            foreach (var rec in allRecords)
            {
                block.Add(rec);
            }

            if (isCorrect)
            {
                block.Add("");
                block.Add($"You've got the number, {winNumber}.");
                isGameOver = true;
            }
            else
            {
                block.Add(""); // 區塊間空一行
            }

            currentInput = "";
            AddBlock(block);
        }

        public void AddInvalidGuessBlock(string guess)
        {
            List<string> block = new List<string>
            {
                $"Your guess: {guess}",
                "數字格式不符合！",
                ""
            };
            currentInput = "";
            AddBlock(block);
        }

        private void AddBlock(List<string> blockLines)
        {
            if (columns.Count == 0)
            {
                columns.Add(new List<string>());
            }

            List<string> currentColumn = columns[columns.Count - 1];

            // 檢查末尾是否有空行
            int effectiveLines = blockLines.Count;
            if (blockLines.Count > 0 && string.IsNullOrEmpty(blockLines[blockLines.Count - 1]))
            {
                effectiveLines--;
            }

            // 檢查當前欄是否放得下此區塊
            if (currentColumn.Count + effectiveLines > maxLinesPerColumn && currentColumn.Count > 1)
            {
                currentColumn = new List<string>();
                columns.Add(currentColumn);
                currentColumn.AddRange(blockLines);
            }
            else
            {
                if (currentColumn.Count + blockLines.Count > maxLinesPerColumn && blockLines.Count > 0 && string.IsNullOrEmpty(blockLines[blockLines.Count - 1]))
                {
                    blockLines.RemoveAt(blockLines.Count - 1);
                }
                currentColumn.AddRange(blockLines);
            }

            UpdateContentLayout();
        }

        private void UpdateContentLayout()
        {
            int colTotalWidth = columnWidth + columnPadding * 2;
            int totalCols = Math.Max(1, columns.Count);
            int neededWidth = totalCols * colTotalWidth + 10;

            int maxLines = 1;
            foreach (var col in columns)
            {
                if (col.Count > maxLines)
                {
                    maxLines = col.Count;
                }
            }

            // 算入當前打字行的高度
            int neededHeight = (int)((maxLines + 2) * lineHeight + 16);

            int targetWidth = (this.ClientSize.Width > 0 && neededWidth > this.ClientSize.Width) ? neededWidth : 0;
            int targetHeight = (this.ClientSize.Height > 0 && neededHeight > this.ClientSize.Height) ? neededHeight : 0;
            this.AutoScrollMinSize = new Size(targetWidth, targetHeight);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.TranslateTransform(this.AutoScrollPosition.X, this.AutoScrollPosition.Y);

            int colTotalWidth = columnWidth + columnPadding * 2;
            float topY = 4f;

            using (Brush textBrush = new SolidBrush(Color.Black))
            using (Pen dividerPen = new Pen(Color.FromArgb(90, 90, 90), 1f))
            {
                for (int c = 0; c < columns.Count; c++)
                {
                    float colX = c * colTotalWidth + 4f;
                    List<string> lines = columns[c];

                    for (int r = 0; r < lines.Count; r++)
                    {
                        float lineY = topY + r * lineHeight;
                        g.DrawString(lines[r], this.Font, textBrush, colX, lineY);
                    }

                    // 繪製垂直分隔線（附圖：直欄分割，底部向右折線）
                    if (c > 0)
                    {
                        float dividerX = c * colTotalWidth;
                        // 計算垂直線終止高度
                        int rightColCount = lines.Count;
                        if (!isGameOver && c == columns.Count - 1)
                        {
                            rightColCount++; // 包含目前正在輸入的提示行
                        }
                        float endY = topY + rightColCount * lineHeight + 2f;

                        g.DrawLine(dividerPen, dividerX, 0f, dividerX, endY);
                        g.DrawLine(dividerPen, dividerX, endY, dividerX + 6f, endY);
                    }
                }

                // 若遊戲進行中，在當前欄最新行顯示即時輸入提示：Your guess: xxxx_
                if (!isGameOver && columns.Count > 0)
                {
                    int lastColIdx = columns.Count - 1;
                    List<string> lastCol = columns[lastColIdx];

                    // 判斷是否需要換欄顯示即時輸入
                    if (lastCol.Count >= maxLinesPerColumn)
                    {
                        lastColIdx++;
                    }

                    float promptX = lastColIdx * colTotalWidth + 4f;
                    int lineIdx = (lastColIdx == columns.Count - 1) ? lastCol.Count : 0;
                    float promptY = topY + lineIdx * lineHeight;

                    string promptText = $"Your guess: {currentInput}";
                    if (showCursor)
                    {
                        promptText += "_";
                    }

                    g.DrawString(promptText, this.Font, textBrush, promptX, promptY);
                }
            }
        }

        public string GetMultiColumnText()
        {
            if (columns.Count == 0) return "";

            int maxLines = 0;
            foreach (var col in columns)
            {
                if (col.Count > maxLines) maxLines = col.Count;
            }

            StringBuilder sb = new StringBuilder();
            int colWidthChars = 24;

            for (int r = 0; r < maxLines; r++)
            {
                for (int c = 0; c < columns.Count; c++)
                {
                    string text = (r < columns[c].Count) ? columns[c][r] : "";
                    if (c == columns.Count - 1)
                    {
                        sb.Append(text);
                    }
                    else
                    {
                        sb.Append(text.PadRight(colWidthChars));
                        sb.Append(" | ");
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                cursorTimer?.Stop();
                cursorTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
