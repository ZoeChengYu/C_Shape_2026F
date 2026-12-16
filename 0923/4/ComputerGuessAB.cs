using System;
using System.Collections.Generic;

namespace _4
{
    /// <summary>
    /// 電腦猜數字演算法類別 (繼承自 GuessAB)
    /// </summary>
    public class ComputerGuessAB : GuessAB
    {
        // 使用 candidates 來儲存可能的數字:
        public List<string> candidates = new List<string>();

        // 紀錄當前或最近一次所猜測的數字
        public string currentGuess = "";

        public ComputerGuessAB() : base()
        {
            genCandidates();
        }

        public ComputerGuessAB(string secretAnswer) : base(secretAnswer)
        {
            genCandidates();
        }

        /// <summary>
        /// 生成所有可能的有效數字 (0123 ~ 9876，共 5040 個)
        /// </summary>
        public void genCandidates()
        {
            candidates.Clear();

            // 從 100 ~ 9999 尋找 (不足 4 位補零，0~99 轉成 4 位數必定有重複的 0)
            for (int i = 100; i <= 9999; i++)
            {
                string numStr = i.ToString("D4");
                if (IsValid(numStr))
                {
                    candidates.Add(numStr);
                }
            }
        }

        /// <summary>
        /// 從 candidates 中，隨機取出一個數字作為本次猜測
        /// </summary>
        public string pickOneCandidate()
        {
            if (candidates.Count == 0)
            {
                currentGuess = "";
                return "";
            }

            int index = random.Next(candidates.Count);
            currentGuess = candidates[index];
            return currentGuess;
        }

        /// <summary>
        /// 移除 candidates 中不符合猜測 AB 值的部分，藉以縮減可能的範圍
        /// </summary>
        /// <param name="ab">猜測結果 int[] { A, B }</param>
        public void removeNotIncluded(int[] ab)
        {
            removeNotIncluded(currentGuess, ab);
        }

        /// <summary>
        /// 根據指定的猜測數字與 AB 結果，過濾候選清單
        /// </summary>
        public void removeNotIncluded(string guess, int[] ab)
        {
            if (string.IsNullOrEmpty(guess) || ab == null || ab.Length < 2) return;

            // 從後向前巡訪 candidates，安全使用 RemoveAt 移除不符合條件的候選數
            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                // 假設 candidates[i] 是真理答案，與 guess 比對得到的 AB 必須與目標 ab 完全一致
                int[] check = CheckAB(guess, candidates[i]);

                if (check[0] != ab[0] || check[1] != ab[1])
                {
                    candidates.RemoveAt(i);
                }
            }
        }
    }
}
