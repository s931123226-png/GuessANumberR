using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuessANumberApp
{
    public partial class GueseANumberForm : Form
    {

        private Random rnd= new Random();
        private int randomNumber;
        private int attempts;
        public GueseANumberForm()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            randomNumber = rnd.Next(0, 10);
            attempts = 0;
            lblMsgLog.Text = "";
            rtxtLog.Clear();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if(int.TryParse(txtInput.Text, out int userGuess))
            {
                attempts++;
                if(userGuess < 0 || userGuess > 9)
                {
                    lblMsgLog.Text = "Please enter a number between 0 and 9.";
                    return;
                }
                attempts++;
                if (userGuess == randomNumber)
                {
                    lblMsgLog.Text = $"Congratulations! You've guessed the number {randomNumber} in {attempts} attempts.";
                    StartNewGame();
                }
                else
                {
                    lblMsgLog.Text = "Incorrect guess. Try again!";
                    rtxtLog.AppendText($"Attempt {attempts}: {userGuess}\n");
                }
            }
            else
            {
                lblMsgLog.Text = "Invalid input. Please enter a valid number.";
            }
        }
    }
}
