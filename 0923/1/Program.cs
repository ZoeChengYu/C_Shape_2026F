using System;
using System.Text;

namespace AboutBingo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            playWithComputer();
        }

        private static void playWithComputer()
        {
            Bingo bingo = new Bingo();
            int winTarget = 3; // 達成 3 條連線獲勝 (與範例執行檔一致)
            bingo.show();

            int selectedNum;
            while (true)
            {
                while (true)
                {
                    Console.WriteLine("From Player:");
                    Console.WriteLine("\n請輸入要標記的數值: ");
                    string? input = Console.ReadLine();
                    if (input == null) return;

                    input = input.Trim();
                    if (int.TryParse(input, out selectedNum))
                    {
                        if (selectedNum >= 1 && selectedNum <= 25)
                        {
                            if (!bingo.marked(selectedNum))
                            {
                                break;
                            }
                            Console.WriteLine($"{selectedNum} 已標記過了！");
                        }
                        else
                        {
                            Console.WriteLine("請輸入 1 到 25 之間的數值！");
                        }
                    }
                    else
                    {
                        Console.WriteLine("輸入格式錯誤，請輸入整數數值！");
                    }
                }

                // 玩家選號並標記
                bingo.mark(selectedNum);
                bingo.showMarkedColor();

                if (bingo.getLines() >= winTarget)
                {
                    Console.WriteLine("You Win!");
                    return;
                }

                // 電腦根據評估規則挑選最優號碼
                selectedNum = bingo.estimate();
                bingo.mark(selectedNum);

                // 左方顯示標記後盤面
                bingo.showMarkedColor();

                // 重新計算最新評估數據並顯示在右方 (left: 30, top: 0)
                bingo.estimate();
                bingo.showEstimate(30, 0);

                Console.WriteLine();
                if (bingo.getLines() >= winTarget)
                {
                    break;
                }

                Console.WriteLine($"Computer selected {selectedNum}.");
                Console.WriteLine("lines:" + bingo.getLines());
            }

            Console.WriteLine("Computer Wins!");
            Console.WriteLine($"Computer selected {selectedNum}.");
            Console.WriteLine("lines:" + bingo.getLines());
        }

        private static void exerciseDemo2()
        {
            Bingo bingo = new Bingo();
            bingo.show();
            bingo.showAt(50, 1);
            int num = 0;
            while (true)
            {
                Console.WriteLine("\n請輸入要標記的數值: ");
                string? input = Console.ReadLine();
                if (input == null) break;
                if (!int.TryParse(input.Trim(), out num)) continue;

                if (bingo.marked(num))
                {
                    break;
                }
                bingo.mark(num);
                bingo.showMarkedColor();
                Console.WriteLine("lines:" + bingo.getLines());
            }
            Console.WriteLine($"{num} 已標記過了！");
            bingo.showMarkedColorAt(50, 10);
        }

        private static void exerciseDemo1()
        {
            Console.WriteLine("Generating rectangular 2d array:");
            Console.Write("row: ");
            int row = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("col: ");
            int col = int.Parse(Console.ReadLine() ?? "0");
            int[,] array = new int[row, col];
            int total = row * col;
            int counter = 1;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = counter++;
                }
            }
            for (int k = 0; k < array.GetLength(0); k++)
            {
                for (int l = 0; l < array.GetLength(1); l++)
                {
                    Console.Write($"{array[k, l],2} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            while (true)
            {
                Console.Write("give the index to show: ");
                string? s = Console.ReadLine();
                if (s == null) break;
                if (!int.TryParse(s, out int idx)) break;
                if (idx < 0 || idx >= total)
                {
                    break;
                }
                int r = idx / col;
                int c = idx % col;
                Console.WriteLine($"在索引 {idx} 為: {array[r, c]}\n");
            }
            Console.WriteLine("索引超出範圍！");
            Console.WriteLine("\n感謝您使用本程式！");
            Console.ReadKey();
        }
    }
}
