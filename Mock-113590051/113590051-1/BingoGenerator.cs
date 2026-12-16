using System;

namespace Bingo7x7
{
    public static class BingoGenerator
    {
        /// <summary>
        /// 依序從頭動態生成 7x7 逆時針向內旋轉 (Counter-Clockwise Spiral) 數字陣列：
        /// 起點：右上角 (0, N-1) 數值為 1
        /// 方向依序為：向左 -> 向下 -> 向右 -> 向上，層層向內收縮，直到填滿 1 ~ N*N。
        /// </summary>
        public static int[,] GenerateSpiralMatrix(int n = 7)
        {
            int[,] matrix = new int[n, n];
            int top = 0;
            int bottom = n - 1;
            int left = 0;
            int right = n - 1;
            int num = 1;
            int maxNum = n * n;

            while (num <= maxNum)
            {
                // 1. 在頂列 (top) 向左填入 (從 right 到 left)
                for (int c = right; c >= left && num <= maxNum; c--)
                {
                    matrix[top, c] = num++;
                }
                top++;

                // 2. 在左欄 (left) 向下填入 (從 top 到 bottom)
                for (int r = top; r <= bottom && num <= maxNum; r++)
                {
                    matrix[r, left] = num++;
                }
                left++;

                // 3. 在底列 (bottom) 向右填入 (從 left 到 right)
                for (int c = left; c <= right && num <= maxNum; c++)
                {
                    matrix[bottom, c] = num++;
                }
                bottom--;

                // 4. 在右欄 (right) 向上填入 (從 bottom 到 top)
                for (int r = bottom; r >= top && num <= maxNum; r--)
                {
                    matrix[r, right] = num++;
                }
                right--;
            }

            return matrix;
        }

        /// <summary>
        /// 動態生成 7x7 Bingo 隨機數字陣列（每次遊玩不同位置）：
        /// 將 1 ~ N*N 不重複的數字隨機洗牌填入二維陣列中。
        /// 若傳入特定 seed 亦可用於固定位置重現測試。
        /// </summary>
        public static int[,] GenerateRandomMatrix(int n = 7, int? seed = null)
        {
            int[,] matrix = new int[n, n];
            int total = n * n;
            int[] numbers = new int[total];
            for (int i = 0; i < total; i++)
            {
                numbers[i] = i + 1;
            }

            Random rng = seed.HasValue ? new Random(seed.Value) : new Random();

            // Fisher-Yates 洗牌演算法
            for (int i = total - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            int index = 0;
            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    matrix[r, c] = numbers[index++];
                }
            }

            return matrix;
        }
    }
}
