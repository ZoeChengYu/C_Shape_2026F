using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace _2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            bool allowLeadingZero = chkAllowLeadingZero.Checked;

            // 若允許開頭為 0：從 100 到 9999 (0~99 補零為四位數必定有重複的 0，如 0099；最小有效數字為 0123)
            // 若不允許開頭為 0：從 1000 到 9999
            int start = allowLeadingZero ? 100 : 1000;
            int end = 9999;

            List<string> validNumbers = new List<string>();

            Stopwatch sw = Stopwatch.StartNew();

            for (int i = start; i <= end; i++)
            {
                // 轉成四位數的字串 (不足四位前面補 0，例如 123 轉為 "0123")
                string numStr = i.ToString("D4");

                if (IsValidGuessNumber(numStr))
                {
                    validNumbers.Add(numStr);
                }
            }

            sw.Stop();

            // 更新結果標籤
            lblResult.Text = $"符合遊戲規則的數字共: {validNumbers.Count} 個 (耗時: {sw.ElapsedMilliseconds} ms)";
            lblRange.Text = $"搜尋範圍: {start} ~ {end}，格式化為四位數字串並排除重複數字。";

            // 填入清單
            listBoxNumbers.BeginUpdate();
            listBoxNumbers.Items.Clear();
            foreach (var num in validNumbers)
            {
                listBoxNumbers.Items.Add(num);
            }
            listBoxNumbers.EndUpdate();
        }

        /// <summary>
        /// 判斷四位數字串是否符合猜AB遊戲規則 (4 個數字互不相同)
        /// </summary>
        private bool IsValidGuessNumber(string s)
        {
            if (s.Length != 4) return false;

            // 檢查 4 個位數互不相同
            return s[0] != s[1] &&
                   s[0] != s[2] &&
                   s[0] != s[3] &&
                   s[1] != s[2] &&
                   s[1] != s[3] &&
                   s[2] != s[3];
        }

        private void chkAllowLeadingZero_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAllowLeadingZero.Checked)
            {
                lblRange.Text = "搜尋範圍: 100 ~ 9999 (允許開頭為 0，格式化為四位數字串)";
            }
            else
            {
                lblRange.Text = "搜尋範圍: 1000 ~ 9999 (不允許開頭為 0)";
            }
        }

        private void listBoxNumbers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
