using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _3
{
    public partial class Form1 : Form
    {
        // 宣告一個用來儲存所有符合規則四位數的 List (串列)
        // 稍後在猜數字遊戲的進程中，可以隨時新增 (Add) 或從中排除/移除 (Remove, RemoveAt)
        private List<string> candidateList = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 計算所有符合遊戲規則的四位數，並使用 list.Add() 通通放入 List 中
        /// </summary>
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // 重新產生前先清空 List
            candidateList.Clear();

            // 從 100 ~ 9999 尋找 (因為允許 0 開頭，例如 0123；而 0~99 轉成 4 位數必重複兩個 0，例如 0099)
            for (int i = 100; i <= 9999; i++)
            {
                // 將數字轉為 4 位數字串 (不足 4 位前方自動補零)
                string numStr = i.ToString("D4");

                // 檢查是否為符合遊戲規則的有效數字 (4 個位數互不相同)
                if (IsValidGuessNumber(numStr))
                {
                    // 【重要方法】使用 Add 將符合規則的數字加入 List 中
                    candidateList.Add(numStr);
                }
            }

            // 更新 UI 介面
            UpdateUI();
            lblStatus.Text = $"成功產生 {candidateList.Count} 個有效數字並已全數存入 List！";
        }

        /// <summary>
        /// 【重要方法】從 UI 介面上手動輸入並使用 list.Add(value) 將元素新增至 List
        /// </summary>
        private void btnAddValue_Click(object sender, EventArgs e)
        {
            string input = txtAddValue.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                lblStatus.Text = "請先輸入要新增的四位數！";
                return;
            }

            // 若勾選驗證規則
            if (chkValidate.Checked)
            {
                // 檢查是否為 4 位純數字
                if (input.Length != 4 || !int.TryParse(input, out _))
                {
                    lblStatus.Text = "格式錯誤！必須為 4 位數字 (例如: 0123)。";
                    return;
                }

                // 檢查 4 位數是否互不重複
                if (!IsValidGuessNumber(input))
                {
                    lblStatus.Text = "規則錯誤！4 個位數不得重複 (例如: 0123 合格，0122 不合格)。";
                    return;
                }

                // 檢查是否已存在
                if (candidateList.Contains(input))
                {
                    lblStatus.Text = $"數字 \"{input}\" 已經存在於 List 中，不能重複新增！";
                    return;
                }
            }

            // 【重要方法】執行 list.Add(value) 新增至串列
            candidateList.Add(input);

            lblStatus.Text = $"已使用 Add(\"{input}\") 成功將數字加入 List！";
            txtAddValue.Clear();
            UpdateUI();

            // 選取剛新增的元素
            listBoxCandidates.SelectedIndex = candidateList.Count - 1;
        }

        /// <summary>
        /// 驗證 4 位數字串是否互不重複
        /// </summary>
        private bool IsValidGuessNumber(string s)
        {
            if (s.Length != 4) return false;

            return s[0] != s[1] &&
                   s[0] != s[2] &&
                   s[0] != s[3] &&
                   s[1] != s[2] &&
                   s[1] != s[3] &&
                   s[2] != s[3];
        }

        /// <summary>
        /// 【重要方法】使用 list.Remove(value) 移除指定值的數字
        /// </summary>
        private void btnRemoveValue_Click(object sender, EventArgs e)
        {
            string target = txtRemoveValue.Text.Trim();

            if (string.IsNullOrEmpty(target))
            {
                lblStatus.Text = "請先輸入要移除的 4 位數字！";
                return;
            }

            // list.Remove(value) 會尋找串列中第一個匹配的元素並將其移除
            // 若成功移除回傳 true，若該元素不存在於串列中則回傳 false
            bool removed = candidateList.Remove(target);

            if (removed)
            {
                lblStatus.Text = $"已使用 Remove(\"{target}\") 成功從 List 中移除！";
                txtRemoveValue.Clear();
                UpdateUI();
            }
            else
            {
                lblStatus.Text = $"數字 \"{target}\" 不在目前的 List 中，無法移除！";
            }
        }

        /// <summary>
        /// 【重要方法】使用 list.RemoveAt(index) 依索引位置移除項目
        /// </summary>
        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            int selectedIndex = listBoxCandidates.SelectedIndex;

            if (selectedIndex >= 0 && selectedIndex < candidateList.Count)
            {
                string removedItem = candidateList[selectedIndex];

                // list.RemoveAt(index) 依據索引直接移除該位置的元素
                candidateList.RemoveAt(selectedIndex);

                lblStatus.Text = $"已使用 RemoveAt({selectedIndex}) 移除 \"{removedItem}\"！";
                UpdateUI();
            }
            else
            {
                lblStatus.Text = "請先在左側清單中點選要移除的數字！";
            }
        }

        /// <summary>
        /// 清空整個 List
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            candidateList.Clear();
            UpdateUI();
            lblStatus.Text = "已清空 List 內所有項目。";
        }

        /// <summary>
        /// 更新介面顯示與 ListBox 清單
        /// </summary>
        private void UpdateUI()
        {
            lblCount.Text = $"目前 List 元素數量: {candidateList.Count} 個";

            // 重新同步 ListBox 顯示
            listBoxCandidates.BeginUpdate();
            listBoxCandidates.Items.Clear();
            foreach (var num in candidateList)
            {
                listBoxCandidates.Items.Add(num);
            }
            listBoxCandidates.EndUpdate();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
