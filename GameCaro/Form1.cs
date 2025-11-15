using System;
using System.Drawing;
using System.Windows.Forms;
using GameCaro.Network;

namespace GameCaro
{
    public partial class Form1 : Form
    {
        private readonly ChessBoardManager chessBoard;
        private GameServer? server;
        private GameClient? client;
        private string currentRoom = "";

        public Form1()
        {
            InitializeComponent();

            chessBoard = new ChessBoardManager(pnlChessBoard, txbPlayerName, pctbmark);
            chessBoard.PlayerMarked += ChessBoard_PlayerMarked;
            chessBoard.GameEnded += ChessBoard_GameEnded;
            chessBoard.MovePlayedLocal += ChessBoard_MovePlayedLocal;

            prbCountDown.Maximum = Cons.COUNT_DOWN_TIME;
            prbCountDown.Value = 0;

            tmCountDown.Interval = Cons.COUNT_DOWN_INTERVAL;
            tmCountDown.Tick += TmCountDown_Tick;

            NewGame();
        }

        private void NewGame()
        {
            prbCountDown.Value = 0;
            // ĐÃ SỬA: KHÔNG START TIMER NGAY KHI VÀO GAME
            tmCountDown.Stop();
            pnlChessBoard.Enabled = false; // Vô hiệu hóa bàn cờ cho đến khi game bắt đầu
            chessBoard.DrawChessBoard();
            currentRoom = "";
            AppendChat("[SYSTEM] Game reset. Press Connect and Join Room to start.");
        }

        private void Quit()
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.OKCancel) == DialogResult.OK)
                Close();
        }

        private static void Undo()
        {
            MessageBox.Show("Undo chưa được triển khai.", "Thông báo");
        }

        private void ChessBoard_PlayerMarked(object? sender, EventArgs e)
        {
            // ĐÃ SỬA: Chỉ reset Progress Bar nếu Timer đang hoạt động (Game đang chạy)
            if (tmCountDown.Enabled)
            {
                prbCountDown.Value = 0;
            }
        }

        private void ChessBoard_GameEnded(object? sender, EventArgs e)
        {
            tmCountDown.Stop();
            client?.SendRaw("END|");
        }

        private void ChessBoard_MovePlayedLocal(int x, int y, int playerIndex)
        {
            if (client != null && client.IsConnected && !string.IsNullOrEmpty(currentRoom))
                client.SendMove(x, y, playerIndex);
        }

        private void TmCountDown_Tick(object? sender, EventArgs e)
        {
            if (prbCountDown.Value < prbCountDown.Maximum)
                prbCountDown.Value += Cons.COUNT_DOWN_STEP;
            else
            {
                tmCountDown.Stop();
                pnlChessBoard.Enabled = false;
                // Nếu hết giờ, thông báo người chơi hiện tại thua
                MessageBox.Show($"{chessBoard.Players[chessBoard.CurrentPlayer].Name} thua do hết thời gian!", "Hết giờ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnStartServer_Click(object sender, EventArgs e)
        {
            server ??= new GameServer();
            try
            {
                server.Start(txbServerIP.Text.Trim(), Cons.DEFAULT_PORT);
                AppendChat("[SYSTEM] Server started on " + txbServerIP.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi start server: " + ex.Message);
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            client ??= new GameClient();
            try
            {
                client.Connect(txbServerIP.Text.Trim(), Cons.DEFAULT_PORT);
                client.MessageReceived += Client_MessageReceived;
                AppendChat("[SYSTEM] Connected to server " + txbServerIP.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connect failed: " + ex.Message);
            }
        }

        private void BtnJoinRoom_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsConnected)
            {
                MessageBox.Show("Bạn chưa kết nối server.");
                return;
            }

            // Tạo Room ID ngẫu nhiên (hoặc bạn có thể thêm TextBox để nhập ID phòng)
            // Lấy 1 số ngẫu nhiên từ 1 đến 10
            currentRoom = "Room" + new Random().Next(1, 11);
            client.SendJoin(currentRoom);
            AppendChat($"[SYSTEM] Joined {currentRoom}. Waiting for opponent...");
            pnlChessBoard.Enabled = false; // Đợi đối thủ
        }

        private void BtnSendChat_Click(object sender, EventArgs e)
        {
            string text = txbChatMsg.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            if (client == null || !client.IsConnected || string.IsNullOrEmpty(currentRoom))
            {
                MessageBox.Show("Bạn chưa kết nối hoặc chưa vào phòng.");
                return;
            }

            string sendText = $"{txbPlayerName.Text}: {text}";
            client.SendChat(sendText, currentRoom);
            txbChatMsg.Clear();
            AppendChat("[Tôi] " + text);
        }

        private void BtnChangeName_Click(object? sender, EventArgs e)
        {
            // Sử dụng MessageBox để thay thế cho InputBox nếu bạn không dùng thư viện Microsoft.VisualBasic
            string newName = Prompt.ShowDialog("Nhập tên mới:", "Đổi tên", txbPlayerName.Text);

            if (!string.IsNullOrEmpty(newName))
            {
                txbPlayerName.Text = newName;
                chessBoard.SetPlayerName(0, newName);
                if (client != null && client.IsConnected) client.SendName(newName);
            }
        }

        private void Client_MessageReceived(string raw)
        {
            var parts = raw.Split('|', 2);
            var cmd = parts[0];
            var payload = parts.Length > 1 ? parts[1] : "";

            switch (cmd)
            {
                case "CHAT": AppendChat(payload); break;
                case "MOVE":
                    var tokens = payload.Split(';');
                    if (tokens.Length >= 3
                        && int.TryParse(tokens[0], out int x)
                        && int.TryParse(tokens[1], out int y)
                        && int.TryParse(tokens[2], out int playerIdx))
                    {
                        Invoke((MethodInvoker)delegate {
                            chessBoard.ApplyRemoteMove(x, y, playerIdx);
                        });
                    }
                    break;
                case "NAME": AppendChat("[Opponent renamed] " + payload); break;
                case "SYSTEM":
                    AppendChat("[SYSTEM] " + payload);
                    // ĐÃ SỬA: KÍCH HOẠT TIMER KHI CÓ ĐỐI THỦ VÀO PHÒNG
                    if (payload.Contains("A player joined") && !tmCountDown.Enabled)
                    {
                        Invoke((MethodInvoker)delegate {
                            tmCountDown.Start();
                            pnlChessBoard.Enabled = true;
                            AppendChat("[SYSTEM] Game Started! Timer Active.");
                        });
                    }
                    break;
                case "END":
                    Invoke((MethodInvoker)delegate {
                        pnlChessBoard.Enabled = false;
                        MessageBox.Show("Đối thủ báo kết thúc");
                    });
                    break;
                default: AppendChat("[RECV] " + raw); break;
            }
        }

        private void AppendChat(string line)
        {
            if (txbChatLog.InvokeRequired)
            {
                txbChatLog.Invoke((MethodInvoker)delegate { AppendChat(line); });
                return;
            }
            txbChatLog.AppendText(line + Environment.NewLine);
        }

        private void NewGameToolStripMenuItem_Click(object sender, EventArgs e) => NewGame();
        private void QuitToolStripMenuItem_Click(object sender, EventArgs e) => Quit();
        private void UndoToolStripMenuItem_Click(object sender, EventArgs e) => Undo();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try { client?.Disconnect(); } catch { }
            try { server?.Stop(); } catch { }
        }

        private void PnlChessBoard_Paint(object sender, PaintEventArgs e)
        {
            // Được gọi từ Designer, giữ trống.
        }

        private void PctbAvatar_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
                pctbAvatar.Image = Image.FromFile(ofd.FileName);
        }
    }

    // Thêm class Prompt đơn giản để thay thế Microsoft.VisualBasic.Interaction.InputBox
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption, string defaultValue = "")
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Width = 250, Text = text };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 250, Text = defaultValue };
            Button confirmation = new Button() { Text = "Ok", Left = 170, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : defaultValue;
        }
    }
}