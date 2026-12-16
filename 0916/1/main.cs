using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BingoGame
{
    class Program
    {
        private const int Size = 5;
        private const int TargetLines = 3;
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

            int? lastComputerSelected = null;
            string reminderMessage = "";

            // 2. 遊戲主迴圈
            while (true)
            {
                SafeClear();
                DisplayTable(bingoTable);

                if (lastComputerSelected.HasValue)
                {
                    Console.WriteLine($"Computer selected {lastComputerSelected.Value}.");
                }

                int currentLines = CheckLines(bingoTable);
                Console.WriteLine($"lines:{currentLines}");
                Console.WriteLine("From Player:\n");

                if (!string.IsNullOrEmpty(reminderMessage))
                {
                    Console.WriteLine(reminderMessage);
                    reminderMessage = "";
                }

                // 提示玩家輸入
                Console.Write("請輸入要標記的數值:\n");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    break; // EOF
                }

                input = input.Trim().Trim('\uFEFF', '\u200B');
                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                if (!int.TryParse(input, out int playerChoice))
                {
                    reminderMessage = "輸入的數值不存在，請重新輸入要標記的數值。";
                    continue;
                }

                // 檢查玩家選擇的數值是否存在於表格中
                if (!MarkNumber(bingoTable, playerChoice))
                {
                    reminderMessage = "輸入的數值不存在，請重新輸入要標記的數值。";
                    continue;
                }

                // 檢查玩家標記後是否達成 3 條線
                int linesAfterPlayer = CheckLines(bingoTable);
                if (linesAfterPlayer >= TargetLines)
                {
                    SafeClear();
                    DisplayTable(bingoTable);
                    Console.WriteLine($"lines:{linesAfterPlayer}");
                    Console.WriteLine("You win!");
                    break;
                }

                // 電腦回合 (等待短暫時間營造對戰感，若是重導向測試則略過)
                if (!Console.IsInputRedirected)
                {
                    Thread.Sleep(300);
                }

                // 電腦隨機選取一個未標記的數值
                List<int> availableNumbers = GetAvailableNumbers(bingoTable);
                if (availableNumbers.Count == 0)
                {
                    break; // 盤面已全數填滿
                }

                int compChoice = availableNumbers[random.Next(availableNumbers.Count)];
                MarkNumber(bingoTable, compChoice);
                lastComputerSelected = compChoice;

                // 檢查電腦標記後是否達成 3 條線
                int linesAfterComp = CheckLines(bingoTable);
                if (linesAfterComp >= TargetLines)
                {
                    SafeClear();
                    DisplayTable(bingoTable);
                    Console.WriteLine($"Computer selected {compChoice}.");
                    Console.WriteLine($"lines:{linesAfterComp}");
                    Console.WriteLine("Computer wins!");
                    break;
                }
            }
        }

        /// <summary>
        /// 印出 Bingo 表格，已標記位置以黃色 '#' 呈現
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
        /// 標記指定數值為 -1，若數值存在並成功標記則回傳 true
        /// </summary>
        private static bool MarkNumber(int[][] table, int number)
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (table[r][c] == number)
                    {
                        table[r][c] = -1;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 取得盤面上尚未被標記的所有數值
        /// </summary>
        private static List<int> GetAvailableNumbers(int[][] table)
        {
            var list = new List<int>();
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (table[r][c] != -1)
                    {
                        list.Add(table[r][c]);
                    }
                }
            }
            return list;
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
                // 當 Console 輸出重導向時忽略 Clear 例外
            }
        }
    }
}
