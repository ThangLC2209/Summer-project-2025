using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameCaro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlChessBoard;
        private ProgressBar prbCountDown;
        private TextBox txbPlayerName;
        private PictureBox pctbmark;
        private PictureBox pctbAvatar;
        private System.Windows.Forms.Timer tmCountDown;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem newGameToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripMenuItem quitToolStripMenuItem;

        private Button btnStartServer;
        private Button btnConnect;
        private TextBox txbServerIP;

        private Button btnJoinRandom;
        private Button btnChangeName;
        private TextBox txbChatLog;
        private TextBox txbChatMsg;
        private Button btnSendChat;

        private Label label2;
        private Panel panelRight;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            // === ChessBoard Panel ===
            pnlChessBoard = new Panel
            {
                Location = new Point(12, 27),
                Size = new Size(492, 486),
                BackColor = SystemColors.Control
            };
            
            pnlChessBoard.Paint += PnlChessBoard_Paint;

            // === Player name & mark ===
            txbPlayerName = new TextBox { Location = new Point(10, 10), Size = new Size(150, 27), ReadOnly = true };
            pctbmark = new PictureBox { Location = new Point(170, 10), Size = new Size(80, 80), SizeMode = PictureBoxSizeMode.StretchImage };

            // === Progress bar ===
            prbCountDown = new ProgressBar { Location = new Point(10, 50), Size = new Size(150, 25) };

            // === Server IP & buttons ===
            txbServerIP = new TextBox { Location = new Point(10, 90), Size = new Size(150, 27), Text = "127.0.0.1" };
            btnStartServer = new Button { Location = new Point(10, 130), Size = new Size(150, 30), Text = "Start Server" };
            btnStartServer.Click += BtnStartServer_Click;
            btnConnect = new Button { Location = new Point(10, 170), Size = new Size(150, 30), Text = "Connect" };
            btnConnect.Click += BtnConnect_Click;
            btnJoinRandom = new Button { Location = new Point(10, 210), Size = new Size(150, 30), Text = "Join Random Room" };
            // Đã sửa lỗi CS0103: Đổi BtnJoinRandom_Click thành BtnJoinRoom_Click
            btnJoinRandom.Click += BtnJoinRoom_Click;
            btnChangeName = new Button { Location = new Point(10, 250), Size = new Size(150, 30), Text = "Change Name" };
            btnChangeName.Click += BtnChangeName_Click;

            // === Chat ===
            txbChatLog = new TextBox { Location = new Point(10, 290), Size = new Size(240, 180), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
            txbChatMsg = new TextBox { Location = new Point(10, 480), Size = new Size(180, 27) };
            btnSendChat = new Button { Location = new Point(200, 480), Size = new Size(50, 27), Text = "Send" };
            btnSendChat.Click += BtnSendChat_Click;

            // === Avatar ===
            pctbAvatar = new PictureBox
            {
                Location = new Point(510, 27),
                Size = new Size(267, 150),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = (Image)resources.GetObject("pctbAvatar.Image")
            };
            pctbAvatar.Click += PctbAvatar_Click;

            // === Label ===
            label2 = new Label { Location = new Point(10, 520), Size = new Size(200, 40), Font = new Font("Impact", 18F), Text = "5 in a line to WIN" };

            // === Right panel ===
            panelRight = new Panel { Location = new Point(510, 188), Size = new Size(267, 540) };
            panelRight.Controls.Add(txbPlayerName);
            panelRight.Controls.Add(pctbmark);
            panelRight.Controls.Add(prbCountDown);
            panelRight.Controls.Add(txbServerIP);
            panelRight.Controls.Add(btnStartServer);
            panelRight.Controls.Add(btnConnect);
            panelRight.Controls.Add(btnJoinRandom);
            panelRight.Controls.Add(btnChangeName);
            panelRight.Controls.Add(txbChatLog);
            panelRight.Controls.Add(txbChatMsg);
            panelRight.Controls.Add(btnSendChat);
            panelRight.Controls.Add(label2);

            // === Menu ===
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem { Text = "Menu" };
            newGameToolStripMenuItem = new ToolStripMenuItem { Text = "New Game" };
            undoToolStripMenuItem = new ToolStripMenuItem { Text = "Undo" };
            quitToolStripMenuItem = new ToolStripMenuItem { Text = "Quit" };
            menuStrip1.Items.Add(menuToolStripMenuItem);
            menuToolStripMenuItem.DropDownItems.Add(newGameToolStripMenuItem);
            menuToolStripMenuItem.DropDownItems.Add(undoToolStripMenuItem);
            menuToolStripMenuItem.DropDownItems.Add(quitToolStripMenuItem);

            newGameToolStripMenuItem.Click += NewGameToolStripMenuItem_Click;
            undoToolStripMenuItem.Click += UndoToolStripMenuItem_Click;
            quitToolStripMenuItem.Click += QuitToolStripMenuItem_Click;

            // === Timer ===
            tmCountDown = new System.Windows.Forms.Timer(components);

            // === Form ===
            ClientSize = new Size(800, 760);
            Controls.Add(pnlChessBoard);
            Controls.Add(panelRight);
            Controls.Add(pctbAvatar);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Text = "Game Caro LAN";
        }

        #endregion
    }
}