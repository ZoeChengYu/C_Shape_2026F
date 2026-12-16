using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GuessNumberGame
{
    public partial class Form1 : Form
    {
        private PlayGuessAB game;
        private bool autoCapture;
        private List<string> historyRecords = new List<string>();
        private string currentInput = "";
        private bool isFinished = false;

        public Form1() : this(new PlayGuessAB(), false)
        {
        }

        public Form1(PlayGuessAB gameInstance, bool autoCaptureMode = false)
        {
            this.game = gameInstance;
            this.autoCapture = autoCaptureMode;

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(game.Number))
            {
                game.Number = game.genNumber();
            }

            ResetGameUI();

            if (autoCapture)
            {
                this.Shown += (s, args) => RunAutoSimulationAndCapture();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                if (currentInput.Length > 0)
                {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                    transcriptControl.SetCurrentInput(currentInput);
                }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(currentInput))
                {
                    ProcessUserGuess(currentInput);
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.R && (isFinished || e.Control))
            {
                ResetGame();
                e.Handled = true;
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isFinished) return;

            // 支援鍵盤輸入 0-9 數字，最多 4 位
            if (char.IsDigit(e.KeyChar))
            {
                if (currentInput.Length < 4)
                {
                    currentInput += e.KeyChar;
                    transcriptControl.SetCurrentInput(currentInput);
                }
                e.Handled = true;
            }
        }

        private void ResetGameUI()
        {
            historyRecords.Clear();
            currentInput = "";
            isFinished = false;
            transcriptControl.Reset();
        }

        private void ResetGame()
        {
            game.Number = game.genNumber();
            ResetGameUI();
        }

        public void MakeGuess(string input)
        {
            ProcessUserGuess(input);
        }

        private void ProcessUserGuess(string guess)
        {
            guess = guess.Trim();
            if (string.IsNullOrEmpty(guess)) return;

            // 格式檢查
            if (!game.validNumber(guess))
            {
                transcriptControl.AddInvalidGuessBlock(guess);
                currentInput = "";
                return;
            }

            int[] ab = game.getAB(guess);
            string record = $"{guess} => {ab[0]}A{ab[1]}B";
            historyRecords.Add(record);

            bool isCorrect = (ab[0] == game.numberLen);
            transcriptControl.AddGuessBlock(guess, historyRecords, isCorrect, game.Number);
            currentInput = "";

            if (isCorrect)
            {
                isFinished = true;
            }
        }

        private void RunAutoSimulationAndCapture()
        {
            string[] testGuesses = new string[]
            {
                "1234",
                "5678",
                "1876",
                "1567",
                "8267",
                "8736"
            };

            foreach (var g in testGuesses)
            {
                MakeGuess(g);
                Application.DoEvents();
            }

            SaveWindowScreenshot();
            Application.Exit();
        }

        private void SaveWindowScreenshot()
        {
            try
            {
                Bitmap bmp = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));

                string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "winforms_result.png");
                string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\winforms_result.png"));

                bmp.Save(localPath, System.Drawing.Imaging.ImageFormat.Png);

                if (File.Exists(projectPath) || Directory.Exists(Path.GetDirectoryName(projectPath)!))
                {
                    bmp.Save(projectPath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Screenshot error: " + ex.Message);
            }
        }
    }
}
