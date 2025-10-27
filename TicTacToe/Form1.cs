using System;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        int turn = 0;
        int move = 0;
        string[,] game_board = new string[3, 3];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < 9; i++)
            {
                Button b1 = new Button();
                b1.Size = new System.Drawing.Size(80,80);
                b1.Font = new System.Drawing.Font("Arial", 24);
                b1.Click += new EventHandler(move_player);
                flowLayoutPanel1.Controls.Add(b1);

                int row = i / 3;
                int col = i % 3;
                game_board[row, col] = "";
            }
        }

        private void move_player(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            if (clickedButton.Text != "") return;

            clickedButton.Text = (turn == 0) ? "O" : "X";
            clickedButton.BackColor = System.Drawing.Color.Lavender;
            clickedButton.Enabled = false;

            int index = flowLayoutPanel1.Controls.IndexOf(clickedButton);
            int row = index / 3;
            int col = index % 3;
            game_board[row, col] = clickedButton.Text;
            move++;

            if (check_winning_condition(row, col))
            {
                MessageBox.Show("Winner is " + clickedButton.Text);
                DisableAllButtons();
                return;
            }

            if (move == 9)
            {
                MessageBox.Show("Game is Drawn");
                return;
            }

            turn = 1 - turn;
        }

        private bool check_winning_condition(int row, int col)
        {
            string player = game_board[row, col];

            // Check row
            if (game_board[row, 0] == player && game_board[row, 1] == player && game_board[row, 2] == player)
                return true;

            // Check column
            if (game_board[0, col] == player && game_board[1, col] == player && game_board[2, col] == player)
                return true;

            // Check main diagonal
            if (row == col && game_board[0, 0] == player && game_board[1, 1] == player && game_board[2, 2] == player)
                return true;

            // Check anti-diagonal
            if (row + col == 2 && game_board[0, 2] == player && game_board[1, 1] == player && game_board[2, 0] == player)
                return true;

            return false;
        }

        private void DisableAllButtons()
        {
            foreach (Button b in flowLayoutPanel1.Controls)
            {
                b.Enabled = false;
            }
        }

        private void newGame_click(object sender, EventArgs e)
        {
            turn = 0;
            move = 0;

            for (int i = 0; i < 9; i++)
            {
                Button b = (Button)flowLayoutPanel1.Controls[i];
                b.Text = "";
                b.Enabled = true;
                b.BackColor = System.Drawing.Color.White;
            }

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    game_board[i, j] = "";
        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
    }
}
