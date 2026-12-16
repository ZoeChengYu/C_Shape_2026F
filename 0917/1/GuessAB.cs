using System;

namespace GuessNumberGame
{
    public class GuessAB
    {
        public int numberLen = 4;  // 數字的長度
        private static char[] nos = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        private string number = "";  // 要猜的目標數字
        private Random rand = new Random();

        // 屬性：Getter 與 Setter
        public string Number
        {
            get { return number; }
            set { number = value; }
        }

        // 檢查輸入數字是否合法
        public bool validNumber(string no)
        {
            // 檢查長度
            if (string.IsNullOrEmpty(no) || no.Length != numberLen) return false;

            // 檢查是否皆為 0-9 數字
            for (int i = 0; i < no.Length; i++)
            {
                if (no[i] < '0' || no[i] > '9') return false;
            }

            // 檢查是否有重複數字
            for (int i = 0; i < no.Length - 1; i++)
            {
                for (int j = i + 1; j < no.Length; j++)
                {
                    if (no[i] == no[j]) return false;
                }
            }
            return true;
        }

        // Fisher-Yates 洗牌法
        public void shuffle()
        {
            int p;
            for (int i = nos.Length - 1; i > 0; i--)
            {
                p = rand.Next(i + 1);
                (nos[i], nos[p]) = (nos[p], nos[i]);
            }
        }

        // 隨機產生不重複的 4 位數字
        public string genNumber()
        {
            shuffle();

            string numStr = "";
            for (int i = 0; i < numberLen; i++)
            {
                numStr += nos[i];
            }

            return numStr;
        }

        // 判定輸入與目標之 A 與 B 的數量
        public int[] getAB(string guess)
        {
            int[] ab = new int[] { 0, 0 };  // ab[0]: A (位置對、數字對), ab[1]: B (數字對、位置錯)
            if (validNumber(guess))
            {
                for (int i = 0; i < numberLen; i++)
                {
                    if (guess[i] == Number[i])
                    {
                        ab[0]++;
                    }
                    else if (Number.Contains(guess[i]))
                    {
                        ab[1]++;
                    }
                }
            }
            return ab;
        }
    }

    public class PlayGuessAB : GuessAB
    {
        public void guessAB()
        {
            guessAB(false);
        }

        public void guessAB(bool autoCapture)
        {
            if (string.IsNullOrEmpty(Number))
            {
                Number = genNumber();
            }

            Form1 form = new Form1(this, autoCapture);
            Application.Run(form);
        }
    }
}
