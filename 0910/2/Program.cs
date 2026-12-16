using System;
using System.Linq;

namespace BingoGame
{
    class Program
    {
        private const int Size = 5;
        private const string Divider = "+-----+-----+-----+-----+-----+";

        static void Main(string[] args)
        {
            // 1. 動態生成 5x5 Bingo Table，隨機填入 1 ~ 25 不重複數值
            int[][] bingoTable = new int[Size][];
            var numbers = Enumerable.Range(1, Size * Size).ToList();
            Random random = new Random();

            for (int i = 0; i < Size; i++)
            {
                bingoTable[i] = new int[Size];
                for (int j = 0; j < Size; j++)
                {
                    int index = random.Next(numbers.Count);
                    bingoTable[i][j] = numbers[index];
                    numbers.RemoveAt(index);
                }
            }

            string reminderMessage = "";

            // 2. 遊戲主迴圈
            while (true)
            {
                SafeClear();
                DisplayTable(bingoTable);
                Console.WriteLine();

                // 檢查 橫、豎、對角 連線總數
                int linesCount = CheckLines(bingoTable);
                if (linesCount >= 5)
                {
                    Console.WriteLine($"已達成 {linesCount} 條連線，遊戲結束！");
                    break;
                }

                // 若有提示訊息則顯示
                if (!string.IsNullOrEmpty(reminderMessage))
                {
                    Console.WriteLine(reminderMessage);
                    reminderMessage = "";
                }

                // 提示使用者輸入
                Console.Write("請輸入要標記的數值: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break; // 讀取到串流結束 (EOF)
                }

                input = input.Trim().Trim('\uFEFF', '\u200B');
                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                if (!int.TryParse(input, out int numberToMark))
                {
                    reminderMessage = "輸入的數值不存在，請重新輸入要標記的數值。";
                    continue;
                }

                // 尋找數值所在位置
                int targetRow = -1;
                int targetCol = -1;
                for (int i = 0; i < Size; i++)
                {
                    for (int j = 0; j < Size; j++)
                    {
                        if (bingoTable[i][j] == numberToMark)
                        {
                            targetRow = i;
                            targetCol = j;
                            break;
                        }
                    }
                    if (targetRow >= 0) break;
                }

                // 若數值存在則標記為 -1，不存在則提醒使用者
                if (targetRow >= 0 && targetCol >= 0)
                {
                    bingoTable[targetRow][targetCol] = -1;
                }
                else
                {
                    reminderMessage = "輸入的數值不存在，請重新輸入要標記的數值。";
                }
            }
        }

        /// <summary>
        /// 印出 Bingo Table，已標記位置以黃色 '#' 呈現
        /// </summary>
        private static void DisplayTable(int[][] table)
        {
            for (int row = 0; row < Size; row++)
            {
                Console.WriteLine(Divider);
                for (int col = 0; col < Size; col++)
                {
                    Console.Write("|");
                    if (table[row][col] == -1)
                    {
                        Console.Write("  ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("#");
                        Console.ResetColor();
                        Console.Write("  ");
                    }
                    else
                    {
                        int val = table[row][col];
                        Console.Write(" " + val.ToString().PadLeft(2) + "  ");
                    }
                }
                Console.WriteLine("|");
            }
            Console.WriteLine(Divider);
        }

        /// <summary>
        /// 計算 橫、豎 與 對角 連續 5 個已標記的總連線數
        /// </summary>
        private static int CheckLines(int[][] table)
        {
            int linesCount = 0;

            // 1. 檢查橫向 (Rows)
            for (int i = 0; i < Size; i++)
            {
                bool complete = true;
                for (int j = 0; j < Size; j++)
                {
                    if (table[i][j] != -1)
                    {
                        complete = false;
                        break;
                    }
                }
                if (complete) linesCount++;
            }

            // 2. 檢查豎向 (Columns)
            for (int j = 0; j < Size; j++)
            {
                bool complete = true;
                for (int i = 0; i < Size; i++)
                {
                    if (table[i][j] != -1)
                    {
                        complete = false;
                        break;
                    }
                }
                if (complete) linesCount++;
            }

            // 3. 檢查主對角線 (左上到右下)
            bool diag1 = true;
            for (int i = 0; i < Size; i++)
            {
                if (table[i][i] != -1)
                {
                    diag1 = false;
                    break;
                }
            }
            if (diag1) linesCount++;

            // 4. 檢查副對角線 (右上到左下)
            bool diag2 = true;
            for (int i = 0; i < Size; i++)
            {
                if (table[i][Size - 1 - i] != -1)
                {
                    diag2 = false;
                    break;
                }
            }
            if (diag2) linesCount++;

            return linesCount;
        }

        private static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // 當 Console 重導向時忽略 Clear 例外
            }
        }
    }
}