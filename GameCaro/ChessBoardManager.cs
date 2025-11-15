using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GameCaro
{
    public class ChessBoardManager
    {
        #region Properties
        public Panel ChessBoard { get; set; }
        public List<Player> Players { get; set; } = new();
        public int CurrentPlayer { get; set; }
        public TextBox PlayerName { get; set; }
        public PictureBox PlayerMark { get; set; }
        public List<List<Button>> Matrix { get; private set; } = new();

        // Events
        public event EventHandler? GameEnded;
        public event EventHandler? PlayerMarked;
        public event Action<int, int, int>? MovePlayedLocal;
        #endregion

        #region Initialize
        public ChessBoardManager(Panel chessBoard, TextBox playerName, PictureBox playerMark)
        {
            ChessBoard = chessBoard;
            PlayerName = playerName;
            PlayerMark = playerMark;

            Players = new List<Player>
            {
                new Player("Player 1", Image.FromFile(Application.StartupPath + "\\Resources\\X.jpg")),
                new Player("Player 2", Image.FromFile(Application.StartupPath + "\\Resources\\O.png"))
            };

            CurrentPlayer = 0;
            UpdatePlayerInfo();
        }
        #endregion

        #region Methods
        public void DrawChessBoard()
        {
            Matrix.Clear();
            ChessBoard.Controls.Clear();

            Button oldButton = new() { Width = 0, Location = new Point(0, 0) };
            for (int i = 0; i < Cons.CHESS_BOARD_HEIGHT; i++)
            {
                Matrix.Add(new List<Button>());

                for (int j = 0; j < Cons.CHESS_BOARD_WIDTH; j++)
                {
                    Button btn = new()
                    {
                        Width = Cons.CHESS_WIDTH,
                        Height = Cons.CHESS_HEIGHT,
                        Location = new Point(oldButton.Location.X + Cons.CHESS_WIDTH, oldButton.Location.Y),
                        BackgroundImageLayout = ImageLayout.Stretch,
                        Tag = new Point(j, i)
                    };

                    btn.Click += Btn_Click;
                    ChessBoard.Controls.Add(btn);
                    Matrix[i].Add(btn);
                    oldButton = btn;
                }

                oldButton.Location = new Point(0, oldButton.Location.Y + Cons.CHESS_HEIGHT);
                oldButton.Width = 0;
                oldButton.Height = 0;
            }

            CurrentPlayer = 0;
            UpdatePlayerInfo();
            // Bàn cờ được kích hoạt khi game bắt đầu (nhận lệnh JOIN của đối thủ)
            ChessBoard.Enabled = false;
        }

        private void Btn_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            if (btn.BackgroundImage != null) return;

            btn.BackgroundImage = Players[CurrentPlayer].Mark;
            PlayerMarked?.Invoke(this, EventArgs.Empty);

            Point p = GetChessPoint(btn);
            MovePlayedLocal?.Invoke(p.X, p.Y, CurrentPlayer);

            if (IsEndGame(btn))
            {
                EndGame();
                return;
            }

            CurrentPlayer = 1 - CurrentPlayer;
            UpdatePlayerInfo();
        }

        public void EndGame()
        {
            MessageBox.Show($"{Players[CurrentPlayer].Name} thắng!", "Kết thúc game", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ChessBoard.Enabled = false;
            GameEnded?.Invoke(this, EventArgs.Empty);
        }

        public bool ApplyRemoteMove(int x, int y, int playerIndex)
        {
            if (x < 0 || x >= Cons.CHESS_BOARD_WIDTH || y < 0 || y >= Cons.CHESS_BOARD_HEIGHT) return false;
            var btn = Matrix[y][x];
            if (btn.BackgroundImage != null) return false;

            btn.BackgroundImage = Players[playerIndex].Mark;

            CurrentPlayer = 1 - playerIndex;
            UpdatePlayerInfo();
            PlayerMarked?.Invoke(this, EventArgs.Empty);

            if (IsEndGame(btn))
            {
                MessageBox.Show($"{Players[playerIndex].Name} thắng!", "Kết thúc game", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ChessBoard.Enabled = false;
                GameEnded?.Invoke(this, EventArgs.Empty);
            }
            return true;
        }

        private bool IsEndGame(Button btn)
        {
            return IsEndHorizontal(btn) || IsEndVertical(btn) || IsEndPrimaryDiagonal(btn) || IsEndSubDiagonal(btn);
        }

        public static Point GetChessPoint(Button btn) => (Point)btn.Tag!;

        // ... Các phương thức kiểm tra thắng IsEndHorizontal, IsEndVertical, IsEndPrimaryDiagonal, IsEndSubDiagonal giữ nguyên ...
        private bool IsEndHorizontal(Button btn)
        {
            Point point = GetChessPoint(btn);
            int countLeft = 0, countRight = 0;

            for (int i = point.X - 1; i >= 0; i--)
            {
                if (Matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) countLeft++;
                else break;
            }

            for (int i = point.X + 1; i < Cons.CHESS_BOARD_WIDTH; i++)
            {
                if (Matrix[point.Y][i].BackgroundImage == btn.BackgroundImage) countRight++;
                else break;
            }

            return (countLeft + countRight + 1) >= 5;
        }

        private bool IsEndVertical(Button btn)
        {
            Point point = GetChessPoint(btn);
            int countUp = 0, countDown = 0;

            for (int i = point.Y - 1; i >= 0; i--)
            {
                if (Matrix[i][point.X].BackgroundImage == btn.BackgroundImage) countUp++;
                else break;
            }

            for (int i = point.Y + 1; i < Cons.CHESS_BOARD_HEIGHT; i++)
            {
                if (Matrix[i][point.X].BackgroundImage == btn.BackgroundImage) countDown++;
                else break;
            }

            return (countUp + countDown + 1) >= 5;
        }

        private bool IsEndPrimaryDiagonal(Button btn)
        {
            Point point = GetChessPoint(btn);
            int countTopLeft = 0, countBottomRight = 0;

            for (int i = 1; i < 5 && point.X - i >= 0 && point.Y - i >= 0; i++)
                if (Matrix[point.Y - i][point.X - i].BackgroundImage == btn.BackgroundImage) countTopLeft++;
                else break;

            for (int i = 1; i < 5 && point.X + i < Cons.CHESS_BOARD_WIDTH && point.Y + i < Cons.CHESS_BOARD_HEIGHT; i++)
                if (Matrix[point.Y + i][point.X + i].BackgroundImage == btn.BackgroundImage) countBottomRight++;
                else break;

            return (countTopLeft + countBottomRight + 1) >= 5;
        }

        private bool IsEndSubDiagonal(Button btn)
        {
            Point point = GetChessPoint(btn);
            int countTopRight = 0, countBottomLeft = 0;

            for (int i = 1; i < 5 && point.X + i < Cons.CHESS_BOARD_WIDTH && point.Y - i >= 0; i++)
                if (Matrix[point.Y - i][point.X + i].BackgroundImage == btn.BackgroundImage) countTopRight++;
                else break;

            for (int i = 1; i < 5 && point.X - i >= 0 && point.Y + i < Cons.CHESS_BOARD_HEIGHT; i++)
                if (Matrix[point.Y + i][point.X - i].BackgroundImage == btn.BackgroundImage) countBottomLeft++;
                else break;

            return (countTopRight + countBottomLeft + 1) >= 5;
        }


        public void SetPlayerName(int index, string name)
        {
            if (index >= 0 && index < Players.Count) Players[index].Name = name;
            UpdatePlayerInfo();
        }

        public void UpdatePlayerInfo()
        {
            if (Players == null || Players.Count == 0) return;
            if (PlayerName != null) PlayerName.Text = Players[CurrentPlayer].Name;
            if (PlayerMark != null) PlayerMark.Image = Players[CurrentPlayer].Mark;
        }
        #endregion
    }
}