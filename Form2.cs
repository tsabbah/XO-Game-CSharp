using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XOGAME.Properties;


namespace XOGAME
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            FillRandom();

        }


        List<int> numbers = new List<int>();


        private void button5_Click(object sender, EventArgs e)
        {
            Form frm = new Form3();
            frm.ShowDialog();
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


        Random rnd=new Random();


        enum Buttons
        {

             b11=1,b12,b13,b14,b15,b16,b17,b18,b19

        }


        void ChangeComputerButton(Button btn,int rnd)
        {

            if (btn.Tag.ToString()=="?")
            {

                btn.Image = Resources.oo222o;
                btn.Tag = "O";
                WhoPlayer = enPlayer.Player1;
                GameStatus.CountPlay++;
                numbers.Remove(rnd);
                CheckWinner();

            }
            else
            {
                ComputerPlayer();
            }

        }


        void FillRandom()
        {

            for (int i = 0; i < 9; i++)
            {

                numbers.Add(i);

            }

        }


        int RandomNumber()
        {

            if (numbers.Count > 0)
                return rnd.Next(numbers.Count);

            return -1;

        }


        void ComputerPlayer()
        {
            if (numbers.Count == 0)
                return;

            int index = RandomNumber();
            int buttonNumber = numbers[index];

            switch (buttonNumber)
            {

                    case 0:  ChangeComputerButton(b11, buttonNumber);
                    break;

                    case 1:ChangeComputerButton(b12, buttonNumber);
                    break;

                    case 2: ChangeComputerButton(b13, buttonNumber);
                    break;

                    case 3: ChangeComputerButton(b14, buttonNumber);
                    break;

                    case 4: ChangeComputerButton(b15, buttonNumber);
                    break;

                    case 5: ChangeComputerButton(b16, buttonNumber);
                    break;

                    case 6: ChangeComputerButton(b17, buttonNumber);
                    break;

                    case 7: ChangeComputerButton(b18, buttonNumber);
                    break;

                    case 8: ChangeComputerButton(b19, buttonNumber);
                    break;


            }

        }


        void ReplayImage()
        {

            b11.Image = Resources.qq221;
            b12.Image = Resources.qq221;
            b13.Image = Resources.qq221;
            b14.Image = Resources.qq221;
            b15.Image = Resources.qq221;
            b16.Image = Resources.qq221;
            b17.Image = Resources.qq221;
            b18.Image = Resources.qq221;
            b19.Image = Resources.qq221;

        }

        void ChangeBackColor()
        {

            b11.BackColor = Color.Transparent;
            b12.BackColor = Color.Transparent;
            b13.BackColor = Color.Transparent;
            b14.BackColor = Color.Transparent;
            b15.BackColor = Color.Transparent;
            b16.BackColor = Color.Transparent;
            b17.BackColor = Color.Transparent;
            b18.BackColor = Color.Transparent;
            b19.BackColor = Color.Transparent;

        }

        void ChangeButtonTags()
        {

            b11.Tag = "?";
            b12.Tag = "?";
            b13.Tag = "?";
            b14.Tag = "?";
            b15.Tag = "?";
            b16.Tag = "?";
            b17.Tag = "?";
            b18.Tag = "?";
            b19.Tag = "?";

        }

        void EnabelButtons()
        {

            b11.Enabled = true;
            b12.Enabled = true;
            b13.Enabled = true;
            b14.Enabled = true;
            b15.Enabled = true;
            b16.Enabled = true;
            b17.Enabled = true;
            b18.Enabled = true;
            b19.Enabled = true;

        }


        void NewRound()
        {
            GameStatus.GameOver = false;

            EnabelButtons();

            ReplayImage();

            ChangeBackColor();

            ChangeButtonTags();

            numbers.Clear();

            FillRandom();

            WhoPlayer = enPlayer.Player1;

            GameStatus.CountPlay = 0;

        }


        void ReplayGame()
        {

            NewRound();

            lwinner1.Text = null;
            lwinner2.Text = null;

            label3.Text = "0";
            label4.Text = "0";

            GameStatus.PlayerOneWinner = 0;
            GameStatus.PlayertowWinner = 0;

        }


        void StopButtonEnable()
        {
            b11.Enabled = false;
            b12.Enabled = false;
            b13.Enabled = false;
            b14.Enabled = false;
            b15.Enabled = false;
            b16.Enabled = false;
            b17.Enabled = false;
            b18.Enabled = false;
            b19.Enabled = false;


        }


        void ChangeButtonColor(Button btn1, Button btn2, Button btn3)
        {
            btn1.BackColor = Color.Lime;
            btn2.BackColor = Color.Lime;
            btn3.BackColor = Color.Lime;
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


        void CheckWinner()
        {

            if (CheckValues(b11, b12, b13))
            {
                ChangeButtonColor(b11, b12, b13);
                EndGame();
                return;
            }

            if (CheckValues(b14, b15, b16))
            {
                ChangeButtonColor(b14, b15, b16);
                EndGame();
                return;
            }

            if (CheckValues(b17, b18, b19))
            {
                ChangeButtonColor(b17, b18, b19);
                EndGame();
                return;
            }


            if (CheckValues(b11, b14, b17))
            {
                ChangeButtonColor(b11, b14, b17);
                EndGame();
                return;
            }

            if (CheckValues(b12, b15, b18))
            {
                ChangeButtonColor(b12, b15, b18);
                EndGame();
                return;
            }

            if (CheckValues(b13, b16, b19))
            {
                ChangeButtonColor(b13, b16, b19);
                EndGame();
                return;
            }


            if (CheckValues(b11, b15, b19))
            {
                ChangeButtonColor(b11, b15, b19);
                EndGame();
                return;
            }


            if (CheckValues(b13, b15, b17))
            {
                ChangeButtonColor(b13, b15, b17);
                EndGame();
                return;
            }
        }


        void IncWinner(Button btn)
        {
            if (btn.Tag == "X")
            {
                GameStatus.CurrentWinner = btn.Tag;
                GameStatus.PlayerOneWinner++;
                label3.Text = GameStatus.PlayerOneWinner.ToString();
            }
            else
            {
                GameStatus.CurrentWinner = btn.Tag;
                GameStatus.PlayertowWinner++;
                label4.Text = GameStatus.PlayertowWinner.ToString();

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


        void RemoveFromList(Button b)
        {

            if (b == b11)
                numbers.Remove(0);

            else if (b == b12)
                numbers.Remove(1);

            else if (b == b13)
                numbers.Remove(2);

            else if (b == b14)
                numbers.Remove(3);

            else if (b == b15)
                numbers.Remove(4);

            else if (b == b16)
                numbers.Remove(5);

            else if (b == b17)
                numbers.Remove(6);

            else if (b == b18)
                numbers.Remove(7);

            else if (b == b19)
                numbers.Remove(8);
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
                        RemoveFromList(b);
                        CheckWinner();

                        if(!GameStatus.GameOver)
                        ComputerPlayer();

                        break;


                }

            }
            else
            {
                MessageBox.Show("Error Enter!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.GameOver==false && GameStatus.CountPlay == 9)
            {
                EndGameRound();
            }

        }


        private void b_Click(object sender, EventArgs e)
        {
            ChangeButton((Button)sender);
        }

        private void bPlayAgain1_Click(object sender, EventArgs e)
        {
            NewRound();
        }

        private void bExit2_Click(object sender, EventArgs e)
        {
            Form frm=new Form1();
            frm.ShowDialog();
        }

        private void bReplayGame_Click(object sender, EventArgs e)
        {
            ReplayGame();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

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

        private void lwinner2_Click(object sender, EventArgs e)
        {

        }
    }
}
