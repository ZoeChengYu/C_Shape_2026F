using System;
using System.Windows.Forms;

namespace _4
{
    public partial class Form1 : Form
    {
        private ComputerGuessAB? computer;
        private int round = 0;
        private bool isGameOver = false;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 隨機產生一個合規的四位數謎底
        /// </summary>
        private void btnRandomSecret_Click(object sender, EventArgs e)
        {
            txtSecret.Text = GuessAB.GenerateRandomNumber();
        }

        /// <summary>
        /// 開始 / 重置遊戲
        /// </summary>
        private void btnStartGame_Click(object sender, EventArgs e)
        {
            string secret = txtSecret.Text.Trim();

            if (!GuessAB.IsValid(secret))
            {
                MessageBox.Show("謎底格式不正確！必須為 4 位數字且各個位數不能重複（允許 0 開頭）。",
                    "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 初始化電腦應戰物件 (繼承自 GuessAB)
            computer = new ComputerGuessAB(secret);
            round = 0;
            isGameOver = false;

            // 清空紀錄
            lstHistory.Items.Clear();
            lstHistory.Items.Add($"=== 遊戲開始，目標謎底已設定 ===");
            lstHistory.Items.Add($"初始候選集合數量: {computer.candidates.Count} 個");

            lblCurrentGuess.Text = "本次猜測: ----  |  結果: -A-B";
            lblRemaining.Text = $"候選池剩餘: {computer.candidates.Count} 個";
            lblStatus.Text = "狀態: 遊戲進行中，請讓電腦開始猜測";
            lblStatus.ForeColor = Color.DarkBlue;

            btnStep.Enabled = true;
            btnAuto.Enabled = true;

            UpdateCandidatesView();
        }

        /// <summary>
        /// 電腦單步猜測 (Step)
        /// </summary>
        private void btnStep_Click(object sender, EventArgs e)
        {
            if (computer == null || isGameOver) return;

            ExecuteComputerTurn();
        }

        /// <summary>
        /// 電腦自動猜完 (Auto)
        /// </summary>
        private void btnAuto_Click(object sender, EventArgs e)
        {
            if (computer == null || isGameOver) return;

            while (!isGameOver && computer.candidates.Count > 0)
            {
                ExecuteComputerTurn();
            }
        }

        /// <summary>
        /// 執行單一回合電腦猜測與篩選核心邏輯
        /// </summary>
        private void ExecuteComputerTurn()
        {
            if (computer == null) return;

            round++;

            // 1. 從 candidates 中隨機挑選一個數字進行猜測
            string guess = computer.pickOneCandidate();

            if (string.IsNullOrEmpty(guess))
            {
                lblStatus.Text = "錯誤: 候選池已空，無符合數字！";
                lblStatus.ForeColor = Color.Red;
                isGameOver = true;
                btnStep.Enabled = false;
                btnAuto.Enabled = false;
                return;
            }

            // 2. 比對謎底，取得 AB 值
            int[] ab = computer.Guess(guess);
            int a = ab[0];
            int b = ab[1];

            lblCurrentGuess.Text = $"第 {round} 回合猜測: [{guess}]  |  結果: {a}A{b}B";

            // 3. 判斷是否猜中 (4A0B)
            if (a == 4)
            {
                lstHistory.Items.Add($"★ 第 {round} 回合: 電腦猜測 [{guess}] -> 4A0B (猜中了！)");
                lstHistory.SelectedIndex = lstHistory.Items.Count - 1;

                lblRemaining.Text = "候選池剩餘: 1 個 (即為答案)";
                lblStatus.Text = $"🎉 成功猜出答案 [{guess}]！總共花了 {round} 回合。";
                lblStatus.ForeColor = Color.DarkGreen;

                isGameOver = true;
                btnStep.Enabled = false;
                btnAuto.Enabled = false;
                return;
            }

            // 4. 未猜中時，將不符合此 AB 數值的候選數字自 candidates 中剔除
            int beforeCount = computer.candidates.Count;
            computer.removeNotIncluded(ab);
            int afterCount = computer.candidates.Count;

            lstHistory.Items.Add($"第 {round} 回合: 猜測 [{guess}] -> {a}A{b}B (候選範圍: {beforeCount} -> {afterCount} 個)");
            lstHistory.SelectedIndex = lstHistory.Items.Count - 1;

            lblRemaining.Text = $"候選池剩餘: {afterCount} 個";
            UpdateCandidatesView();
        }

        /// <summary>
        /// 更新候選清單顯示
        /// </summary>
        private void UpdateCandidatesView()
        {
            if (computer == null) return;

            lstCandidates.BeginUpdate();
            lstCandidates.Items.Clear();

            // 若候選過多，只顯示前 500 筆避免卡頓
            int displayLimit = Math.Min(computer.candidates.Count, 500);
            for (int i = 0; i < displayLimit; i++)
            {
                lstCandidates.Items.Add(computer.candidates[i]);
            }

            if (computer.candidates.Count > displayLimit)
            {
                lstCandidates.Items.Add($"... 尚有 {computer.candidates.Count - displayLimit} 筆");
            }

            lstCandidates.EndUpdate();
        }

        private void grpGame_Enter(object sender, EventArgs e)
        {

        }
    }
}
