using System;

namespace AboutBingo
{
    public class Bingo
    {
        private int side = 5;
        private int CellNo;
        private int[] nos;
        private int[] numbers;
        private int[] selected;
        private string bar = "";
        private int[] guessOrder;
        private int[] gCount;

        public int Side => side;
        public int TotalCells => CellNo;
        public int[] Numbers => (int[])numbers.Clone();
        public int[] Selected => (int[])selected.Clone();
        public int[] GCount => (int[])gCount.Clone();

        public Bingo(int side = 5)
        {
            this.side = side;
            CellNo = side * side;
            nos = new int[CellNo];
            numbers = new int[CellNo];
            selected = new int[CellNo];
            guessOrder = new int[CellNo];
            gCount = new int[CellNo];

            for (int i = 0; i < CellNo; i++)
            {
                nos[i] = i + 1;
                guessOrder[i] = i;
            }

            shuffle();

            bar = "+";
            for (int j = 0; j < side; j++)
            {
                bar += "----+";
            }

            reset();
        }

        public void reset(int[]? assignedNumber = null)
        {
            if (assignedNumber != null && assignedNumber.Length == CellNo)
            {
                for (int i = 0; i < CellNo; i++)
                {
                    numbers[i] = assignedNumber[i];
                }
            }
            else
            {
                shuffle();
                for (int j = 0; j < CellNo; j++)
                {
                    numbers[j] = nos[j];
                }
            }

            for (int k = 0; k < CellNo; k++)
            {
                selected[k] = 0;
            }
        }

        public void mark(int value)
        {
            for (int i = 0; i < CellNo; i++)
            {
                if (selected[i] == 0 && numbers[i] == value)
                {
                    selected[i] = 1;
                    break;
                }
            }
        }

        public bool marked(int value)
        {
            for (int i = 0; i < CellNo; i++)
            {
                if (selected[i] == 1 && numbers[i] == value)
                {
                    return true;
                }
            }
            return false;
        }

        public void show()
        {
            string text = bar;
            for (int i = 0; i < side; i++)
            {
                text += "\n|";
                for (int j = 0; j < side; j++)
                {
                    text += $" {numbers[i * side + j],-2} |";
                }
                text = text + "\n" + bar;
            }
            Console.WriteLine(text);
        }

        public int getValue()
        {
            shuffleGuess();
            int result = 0;
            for (int i = 0; i < CellNo; i++)
            {
                if (selected[guessOrder[i]] == 0)
                {
                    result = numbers[guessOrder[i]];
                    break;
                }
            }
            return result;
        }

        public void showMarkedColor(char mark = '#')
        {
            try
            {
                Console.Clear();
            }
            catch { }

            Console.Write(bar);
            for (int i = 0; i < side; i++)
            {
                Console.Write("\n|");
                for (int j = 0; j < side; j++)
                {
                    int num = i * side + j;
                    if (selected[num] == 1)
                    {
                        Console.Write(" ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{mark,-2}");
                        Console.ResetColor();
                        Console.Write(" |");
                    }
                    else
                    {
                        Console.Write($" {numbers[num],-2} |");
                    }
                }
                Console.Write("\n" + bar);
            }
            Console.WriteLine();
        }

        public void showMarked(char mark = '#')
        {
            string text = bar;
            for (int i = 0; i < side; i++)
            {
                text += "\n|";
                for (int j = 0; j < side; j++)
                {
                    int num = i * side + j;
                    text = (selected[num] != 1)
                        ? (text + $" {numbers[num],-2} |")
                        : (text + $" {mark,-2} |");
                }
                text = text + "\n" + bar;
            }
            Console.WriteLine(text);
        }

        public void showAt(int left = 0, int top = 0)
        {
            string text = bar;
            for (int i = 0; i < side; i++)
            {
                text += "\n|";
                for (int j = 0; j < side; j++)
                {
                    text += $" {numbers[i * side + j],-2} |";
                }
                text = text + "\n" + bar;
            }
            string[] array = text.Split('\n');
            for (int k = 0; k < array.Length; k++)
            {
                SafeSetCursorPosition(left, top + k);
                Console.Write(array[k]);
            }
        }

        public void showMarkedAt(int left = 0, int top = 0, char mark = '#')
        {
            string text = bar;
            for (int i = 0; i < side; i++)
            {
                text += "\n|";
                for (int j = 0; j < side; j++)
                {
                    int num = i * side + j;
                    text = (selected[num] != 1)
                        ? (text + $" {numbers[num],-2} |")
                        : (text + $" {mark,-2} |");
                }
                text = text + "\n" + bar;
            }
            string[] array = text.Split('\n');
            for (int k = 0; k < array.Length; k++)
            {
                SafeSetCursorPosition(left, top + k);
                Console.Write(array[k]);
            }
        }

        public void showMarkedColorAt(int left = 0, int top = 0, char mark = '#')
        {
            SafeSetCursorPosition(left, top);
            Console.Write(bar);
            for (int i = 0; i < side; i++)
            {
                SafeSetCursorPosition(left, top + 1 + i * 2);
                Console.Write("|");
                for (int j = 0; j < side; j++)
                {
                    int num = i * side + j;
                    if (selected[num] == 1)
                    {
                        Console.Write(" ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write($"{mark,-2}");
                        Console.ResetColor();
                        Console.Write(" |");
                    }
                    else
                    {
                        Console.Write($" {numbers[num],-2} |");
                    }
                }
                SafeSetCursorPosition(left, top + 1 + i * 2 + 1);
                Console.Write(bar);
            }
        }

        public int getLines()
        {
            int lines = 0;
            // Rows
            for (int i = 0; i < side; i++)
            {
                int count = 0;
                for (int j = 0; j < side && selected[i * side + j] == 1; j++)
                {
                    count++;
                }
                if (count == side) lines++;
            }
            // Columns
            for (int k = 0; k < side; k++)
            {
                int count = 0;
                for (int l = 0; l < side && selected[l * side + k] == 1; l++)
                {
                    count++;
                }
                if (count == side) lines++;
            }
            // Main diagonal (top-left to bottom-right)
            int diag1 = 0;
            for (int m = 0; m < side && selected[m * side + m] == 1; m++)
            {
                diag1++;
            }
            if (diag1 == side) lines++;

            // Anti-diagonal (top-right to bottom-left)
            int diag2 = 0;
            for (int n = 0; n < side && selected[n * side + (side - 1 - n)] == 1; n++)
            {
                diag2++;
            }
            if (diag2 == side) lines++;

            return lines;
        }

        /// <summary>
        /// 評估規則：計算各個「未選號位置」能夠與其形成連線的已標記數字數目。
        /// 遍歷所有尚未標記的格子，累計其所在的行、列與對角線上已標記的格子數目，
        /// 並挑選出具有最高累計分數的未選號數值回傳。
        /// </summary>
        public int estimate()
        {
            gCount = new int[CellNo];
            int bestIndex = -1;
            int maxScore = -1;

            for (int i = 0; i < CellNo; i++)
            {
                // 已選過的格子不計算（分數維持 0）
                if (selected[i] > 0)
                {
                    continue;
                }

                // 預設第一個找到的未標記格子為備選
                if (bestIndex == -1)
                {
                    bestIndex = i;
                }

                int r = i / side;
                int c = i % side;

                // 1. 同一行的已標記數目 (直行)
                for (int j = 0; j < side; j++)
                {
                    if (selected[j * side + c] == 1)
                    {
                        gCount[i]++;
                    }
                }

                // 2. 同一列的已標記數目 (橫列)
                for (int k = 0; k < side; k++)
                {
                    if (selected[r * side + k] == 1)
                    {
                        gCount[i]++;
                    }
                }

                // 3. 主對角線 (左上到右下，r == c)
                if (r == c)
                {
                    for (int l = 0; l < side; l++)
                    {
                        if (selected[l * side + l] == 1)
                        {
                            gCount[i]++;
                        }
                    }
                }

                // 4. 反對角線 (右上到左下，c == side - 1 - r)
                if (c == side - 1 - r)
                {
                    for (int m = 0; m < side; m++)
                    {
                        if (selected[m * side + side - 1 - m] == 1)
                        {
                            gCount[i]++;
                        }
                    }
                }

                if (gCount[i] > maxScore)
                {
                    bestIndex = i;
                    maxScore = gCount[i];
                }
            }

            return bestIndex >= 0 ? numbers[bestIndex] : 0;
        }

        /// <summary>
        /// 在 console 的指定座標 (left, top) 繪製評估表格
        /// </summary>
        public void showEstimate(int left, int top)
        {
            string text = bar;
            for (int i = 0; i < side; i++)
            {
                text += "\n|";
                for (int j = 0; j < side; j++)
                {
                    text += $" {gCount[i * side + j],-2} |";
                }
                text = text + "\n" + bar;
            }
            string[] array = text.Split('\n');
            if (Console.IsOutputRedirected)
            {
                string indent = new string(' ', Math.Max(0, left));
                for (int k = 0; k < array.Length; k++)
                {
                    Console.WriteLine(indent + array[k]);
                }
            }
            else
            {
                for (int k = 0; k < array.Length; k++)
                {
                    SafeSetCursorPosition(left, top + k);
                    Console.Write(array[k]);
                }
            }
        }

        public void winOrNot()
        {
            int lines = getLines();
            if (lines >= 5)
            {
                Console.WriteLine("Win!");
            }
            else
            {
                Console.WriteLine("Not yet!");
            }
        }

        private void shuffle()
        {
            Random random = new Random();
            for (int num = nos.Length - 1; num > 0; num--)
            {
                int p = random.Next(num + 1);
                (nos[num], nos[p]) = (nos[p], nos[num]);
            }
        }

        private void shuffleGuess()
        {
            Random random = new Random();
            for (int num = guessOrder.Length - 1; num > 0; num--)
            {
                int p = random.Next(num + 1);
                (guessOrder[num], guessOrder[p]) = (guessOrder[p], guessOrder[num]);
            }
        }

        private static void SafeSetCursorPosition(int left, int top)
        {
            try
            {
                if (!Console.IsOutputRedirected && left >= 0 && top >= 0)
                {
                    Console.SetCursorPosition(left, top);
                }
            }
            catch
            {
                // Ignore if redirection or unsupported
            }
        }
    }
}
