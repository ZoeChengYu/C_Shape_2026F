using System;
using System.Collections.Generic;

namespace _4
{
    /// <summary>
    /// 猜AB (1A2B) 基礎類別
    /// </summary>
    public class GuessAB
    {
        protected string answer = "";
        protected int guessCount = 0;
        protected static Random random = new Random();

        public string Answer => answer;
        public int GuessCount => guessCount;

        public GuessAB()
        {
            Reset();
        }

        public GuessAB(string customAnswer)
        {
            if (IsValid(customAnswer))
            {
                answer = customAnswer;
            }
            else
            {
                Reset();
            }
        }

        /// <summary>
        /// 重置遊戲並隨機生成一個答案
        /// </summary>
        public virtual void Reset()
        {
            answer = GenerateRandomNumber();
            guessCount = 0;
        }

        /// <summary>
        /// 猜測數字並取得 AB 判定結果
        /// </summary>
        public virtual int[] Guess(string guess)
        {
            guessCount++;
            return CheckAB(guess, answer);
        }

        /// <summary>
        /// 比對猜測數字與目標數字，回傳 int[] { A, B }
        /// </summary>
        public static int[] CheckAB(string guess, string answer)
        {
            int a = 0;
            int b = 0;

            if (string.IsNullOrEmpty(guess) || string.IsNullOrEmpty(answer) ||
                guess.Length != 4 || answer.Length != 4)
            {
                return new int[] { 0, 0 };
            }

            for (int i = 0; i < 4; i++)
            {
                if (guess[i] == answer[i])
                {
                    a++;
                }
                else if (answer.Contains(guess[i]))
                {
                    b++;
                }
            }

            return new int[] { a, b };
        }

        /// <summary>
        /// 驗證是否為有效的 4 位數 (長度為 4 且數字互不重複)
        /// </summary>
        public static bool IsValid(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length != 4) return false;

            for (int i = 0; i < 4; i++)
            {
                if (!char.IsDigit(s[i])) return false;
            }

            return s[0] != s[1] &&
                   s[0] != s[2] &&
                   s[0] != s[3] &&
                   s[1] != s[2] &&
                   s[1] != s[3] &&
                   s[2] != s[3];
        }

        /// <summary>
        /// 隨機產生一個不重複的四位數 (允許 0 開頭)
        /// </summary>
        public static string GenerateRandomNumber()
        {
            List<int> digits = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            string res = "";
            for (int i = 0; i < 4; i++)
            {
                int idx = random.Next(digits.Count);
                res += digits[idx];
                digits.RemoveAt(idx);
            }
            return res;
        }
    }
}
