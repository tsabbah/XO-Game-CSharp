using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XOGAME.Properties;

namespace XOGAME
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }


        enum enPlayer { Player1, Player2 };

        struct stGame
        {

            public int PlayerOneWinner;
            public int PlayertowWinner;
            public int CountPlay;
            public bool GameOver;
            public object CurrentWinner;

        }


        enPlayer WhoPlayer = enPlayer.Player1;

        stGame GameStatus;


        void IncWinner(Button btn)
        {
            if (btn.Tag == "X")
            {
                GameStatus.CurrentWinner = btn.Tag;
                GameStatus.PlayerOneWinner++;
                label1.Text= GameStatus.PlayerOneWinner.ToString();
            }
            else
            {
                GameStatus.CurrentWinner = btn.Tag;
                GameStatus.PlayertowWinner++;
                label2.Text = GameStatus.PlayertowWinner.ToString();

            }
        }


        bool CheckValues(Button btn1, Button btn2, Button btn3)
        {

            if (btn1.Tag.ToString() != "?" && btn1.Tag == btn2.Tag && btn2.Tag == btn3.Tag)
            {
                IncWinner(btn1);
                return true;
            }
            return false;
        }


        void ChangeButtonColor(Button btn1,Button btn2,Button btn3)
        {
            btn1.BackColor = Color.Lime;
            btn2.BackColor=Color.Lime;
            btn3.BackColor=Color.Lime;
        }


        void CheckWinner()
        {

            if (CheckValues(b21, b22, b23)) {
            ChangeButtonColor(b21, b22, b23);
            EndGame();
            return;
        }

            if (CheckValues(b24, b25, b26))
            {
                ChangeButtonColor(b24, b25, b26);
                EndGame();
                return;
            }

            if (CheckValues(b27, b28, b29))
            {
                ChangeButtonColor(b27, b28, b29);
                EndGame();
                return;
            }


            if (CheckValues(b21, b24, b27))
            {
                ChangeButtonColor(b21, b24, b27);
                EndGame();
                return;
            }

            if (CheckValues(b22, b25, b28))
            {
                ChangeButtonColor(b22, b25, b28);
                EndGame();
                return;
            }

            if (CheckValues(b23, b26, b29))
            {
                ChangeButtonColor(b23, b26, b29);
                EndGame();
                return;
            }


            if (CheckValues(b21, b25, b29))
            {
                ChangeButtonColor(b21, b25, b29);
                EndGame();
                return;
            }


            if (CheckValues(b23, b25, b27))
            {
                ChangeButtonColor(b23, b25, b27);
                EndGame();
                return;
            }
        }


       void StopButtonEnable()
        {
            b21.Enabled= false;
            b22.Enabled= false;
            b23.Enabled= false;
            b24.Enabled= false;
            b25.Enabled= false;
            b26.Enabled= false;
            b27.Enabled= false;
            b28.Enabled= false;
            b29.Enabled= false;


        }

        void EndGame()
            {
            GameStatus.GameOver = true;
            LabelWinner();
            StopButtonEnable();
                MessageBox.Show("The Round is Over", "OOh!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        void EndGameRound()
        {
            StopButtonEnable();
            MessageBox.Show("The Round is Draw", "OOh!", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        void ChangeButton(Button b)
        {
            if (b.Tag == "?" && GameStatus.CountPlay < 9)
            {

                switch (WhoPlayer)
                {

                    case enPlayer.Player1:
                        b.Image = Resources.XX221;
                        b.Tag = "X";
                        WhoPlayer = enPlayer.Player2;
                        GameStatus.CountPlay++;
                        CheckWinner();

                        break;


                    case enPlayer.Player2:
                        b.Image = Resources.oo222o;
                        b.Tag = "O";
                        WhoPlayer = enPlayer.Player1;
                        GameStatus.CountPlay++;
                        CheckWinner();
                        break;
                }

            }
            else
            {
                MessageBox.Show("Error Enter!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.GameOver == false && GameStatus.CountPlay == 9)
            {
                EndGameRound();
            }

        }


       void ReplayImage()
        {

            b21.Image = Resources.qq221;
            b22.Image = Resources.qq221;
            b23.Image = Resources.qq221;
            b24.Image = Resources.qq221;
            b25.Image = Resources.qq221;
            b26.Image = Resources.qq221;
            b27.Image = Resources.qq221;
            b28.Image = Resources.qq221;
            b29.Image = Resources.qq221;

        }

        void ChangeBackColor()
        {

            b21.BackColor = Color.Transparent;
            b22.BackColor = Color.Transparent;
            b23.BackColor = Color.Transparent;
            b24.BackColor = Color.Transparent;
            b25.BackColor = Color.Transparent;
            b26.BackColor = Color.Transparent;
            b27.BackColor = Color.Transparent;
            b28.BackColor = Color.Transparent;
            b29.BackColor = Color.Transparent;

        }


        void ChangeButtonTags()
        {

            b21.Tag = "?";
            b22.Tag = "?";
            b23.Tag = "?";
            b24.Tag = "?";
            b25.Tag = "?";
            b26.Tag = "?";
            b27.Tag = "?";
            b28.Tag = "?";
            b29.Tag = "?";

        }


       void EnabelButtons()
        {

            b21.Enabled = true;
            b22.Enabled = true;
            b23.Enabled = true;
            b24.Enabled = true;
            b25.Enabled = true;
            b26.Enabled = true;
            b27.Enabled = true;
            b28.Enabled = true;
            b29.Enabled = true;

        }

        void NewRound()
        {

            EnabelButtons();

            ReplayImage();

            ChangeBackColor();

            ChangeButtonTags();

          WhoPlayer=  enPlayer.Player1;

            GameStatus.GameOver = false;
            GameStatus.CountPlay = 0;

        }


        void LabelWinner()
        {
            if (GameStatus.GameOver == true)
            {
                if (GameStatus.PlayerOneWinner > GameStatus.PlayertowWinner)
                {
                    lwinner1.Text = "Winner";
                    lwinner2.Text = null;
                }

                else if (GameStatus.PlayerOneWinner == GameStatus.PlayertowWinner)
                {
                    lwinner1.Text = null;
                    lwinner2.Text = null;
                }

                else
                {
                    lwinner1.Text = null;
                    lwinner2.Text = "Winner";
                }
            }
        }


        void ReplayGame()
        {

            NewRound();

            lwinner1.Text = null;
            lwinner2.Text = null;

            label1.Text = "0";
            label2.Text = "0";

            GameStatus.PlayerOneWinner = 0;
            GameStatus.PlayertowWinner = 0;

        }


        private void b_Click(object sender, EventArgs e)
        {
            ChangeButton((Button)sender);
        }


        private void bExit3_Click(object sender, EventArgs e)
        {
            this.Close();
            Form frm = new Form1();
            frm.ShowDialog();
        }

        private void bPlayAgain3_Click(object sender, EventArgs e)
        {
            NewRound();
        }

        private void bReplayGame_Click(object sender, EventArgs e)
        {
            ReplayGame();
        }

        private void lwinner2_Click(object sender, EventArgs e)
        {

        }
    }
}
