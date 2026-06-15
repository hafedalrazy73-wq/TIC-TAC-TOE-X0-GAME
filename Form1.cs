using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO_Game.Properties;

namespace XO_Game
{
    public partial class Form1 : Form
    {
        string _Player1Name;
        string _Player2Name;

       
      
        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;
        public Form1(string Player1Name,string Player2Name )

        {
            InitializeComponent();

            _Player1Name = Player1Name;
            _Player2Name = Player2Name;
            foreach (Button but in new[] { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 })

            {

                
                but.MouseEnter += btn_MouseEnter;

                but.MouseLeave += btn_MouseLeave;

            }
        }
            
        enum enGameWinner { Player1, Player2, Draw, GameInProgress };

        enum enPlayer { Player1, Player2 };



        struct stGameStatus
        {
            public enGameWinner GameWinner;
            public bool GameOver;
            public short GameRound;

        }





        private void Form1_Load(object sender, EventArgs e)
        {
            lblPlayer1Name.Text = _Player1Name;
            lblPlayer2Name.Text = _Player2Name;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color berlin = Color.FromArgb(255, 255, 192);
            Pen Pen = new Pen(berlin);

            Pen.Width = 7;

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 350, 100, 350, 400);
            e.Graphics.DrawLine(Pen, 500, 100, 500, 400);

            e.Graphics.DrawLine(Pen, 200, 190, 650, 190);

            e.Graphics.DrawLine(Pen, 200, 300, 650, 300);

        }

        private void pbPicture1_Click(object sender, EventArgs e)
        {
            // pbPicture1.Image=Resources.Images.
        }

        public void ResetButton(Button btn)
        {
            btn.BackColor = Color.Transparent;
            btn.Tag = "?";
            btn.Image = Resources.question_mark_96;
            // PlayerTurn = enPlayer.Player1;

        }

        public void EndGame()
        {
            lblTurn.Text = "Game Over";
            switch (GameStatus.GameWinner)
            {
                case enGameWinner.Player1:
                    lblWinner.Text = _Player1Name ;
                    break;

                case enGameWinner.Player2:
                    lblWinner.Text = _Player2Name;
                    break;

                case enGameWinner.Draw:
                    lblWinner.Text = "Draw";
                    break;


            }

            MessageBox.Show("Game Over", "Game Over!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void ResetGame()
        {
            ResetButton(btn1);
            ResetButton(btn2);
            ResetButton(btn3);
            ResetButton(btn4);
            ResetButton(btn5);
            ResetButton(btn6);
            ResetButton(btn7);
            ResetButton(btn8);
            ResetButton(btn9);

            GameStatus.GameOver = false;
            lblTurn.Text = _Player1Name;
            GameStatus.GameWinner = enGameWinner.GameInProgress;
            lblWinner.Text = "In Progress";
            GameStatus.GameRound = 0;
            PlayerTurn = enPlayer.Player1 ;


        }


        public bool CheckValue(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.GameWinner = enGameWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;

                }
                else 
                {
                    GameStatus.GameWinner = enGameWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
             

            }

            return false;

        }

        public void CheckWinner()
        {
            if (CheckValue(btn1, btn2, btn3)) return;
            if (CheckValue(btn4, btn5, btn6)) return;
            if (CheckValue(btn7, btn8, btn9)) return;

            if (CheckValue(btn1, btn4, btn7)) return;
            if (CheckValue(btn2, btn5, btn8)) return;
            if (CheckValue(btn3, btn6, btn9)) return;

            if (CheckValue(btn1, btn5, btn9)) return;
            if (CheckValue(btn3, btn5, btn7)) return;

            // Draw
            if (GameStatus.GameRound == 9)
            {
                GameStatus.GameWinner = enGameWinner.Draw;
                GameStatus.GameOver = true;
                EndGame();
            }
        }

        public void ChangeImage(Button btn)
        {
            

            if (btn.Tag.ToString() == "?")
            {
                if (!GameStatus.GameOver)
                {
                    switch (PlayerTurn)
                    {
                        case enPlayer.Player1:

                            btn.Image = Resources.X;
                            btn.Tag = "X";
                            lblTurn.Text = _Player2Name;
                            PlayerTurn = enPlayer.Player2;
                            GameStatus.GameRound++;
                            CheckWinner();

                            break;


                        case enPlayer.Player2:

                            btn.Image = Resources.O;
                            btn.Tag = "O";
                            lblTurn.Text = _Player1Name;
                            PlayerTurn = enPlayer.Player1;
                            GameStatus.GameRound++;

                            CheckWinner();
                            break;


                    }


                }
                else
                {
                    MessageBox.Show("Game Over!","Game Over",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
             




            }

            

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ChangeImage(btn1);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ChangeImage(btn2);

        }

        private void btn3_Click(object sender, EventArgs e)
        {
            ChangeImage(btn3);

        }

        private void btn4_Click(object sender, EventArgs e)
        {
            ChangeImage(btn4);

        }

        private void btn5_Click(object sender, EventArgs e)
        {
            ChangeImage(btn5);

        }

        private void btn6_Click(object sender, EventArgs e)
        {
            ChangeImage(btn6);

        }

        private void btn7_Click(object sender, EventArgs e)
        {
            ChangeImage(btn7);

        }

        private void btn8_Click(object sender, EventArgs e)
        {
            ChangeImage(btn8);

        }

        private void btn9_Click(object sender, EventArgs e)
        {
            ChangeImage(btn9);

        }

        private void btn_MouseEnter(object sender, EventArgs e)
        {
            if (!(((Button)sender).BackColor == Color.GreenYellow))
            {
                           ((Button)sender).BackColor = Color.White;

            }

        }

        private void btn_MouseLeave(object sender, EventArgs e)
        {
            if (((Button)sender).BackColor == Color.GreenYellow)
            {
                return;
            }

            ((Button)sender).BackColor = Color.Transparent;
        }

    

        private void btnResetGame_Click(object sender, EventArgs e)
        {

            ResetGame();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}

