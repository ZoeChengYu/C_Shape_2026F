using System;

// 1) 動態生成矩形二維陣列並填入 1 到 row*col 的數值
Console.Write("請輸入列數 (row): ");
if (!int.TryParse(Console.ReadLine(), out int row) || row <= 0)
{
    Console.WriteLine("請輸入有效的正整數。");
    return;
}

Console.Write("請輸入行數 (col): ");
if (!int.TryParse(Console.ReadLine(), out int col) || col <= 0)
{
    Console.WriteLine("請輸入有效的正整數。");
    return;
}

int[,] matrix = new int[row, col];
int count = 1;
for (int i = 0; i < row; i++)
{
    for (int j = 0; j < col; j++)
    {
        matrix[i, j] = count++;
    }
}

// 印出二維陣列
Console.WriteLine("\n生成的二維陣列如下：");
for (int i = 0; i < row; i++)
{
    for (int j = 0; j < col; j++)
    {
        Console.Write(matrix[i, j] + (j == col - 1 ? "" : "\t"));
    }
    Console.WriteLine();
}

// 2) 重複提示使用者輸入索引
while (true)
{
    Console.Write($"\n請輸入一個索引數字 (0 到 {row * col - 1}): ");
    string input = Console.ReadLine();
    if (int.TryParse(input, out int index))
    {
        if (index >= 0 && index < (row * col))
        {
            // 根據 row-major 順序計算對應的 row 與 col
            int r = index / col;
            int c = index % col;
            Console.WriteLine($"在索引 {index} 處找到的數值為: {matrix[r, c]}");
        }
        else
        {
            Console.WriteLine("索引超出範圍，程式結束。");
            break;
        }
    }
    else
    {
        Console.WriteLine("請輸入有效的整數。");
    }
}

