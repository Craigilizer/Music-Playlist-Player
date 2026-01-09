using AxWMPLib;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Music_Player
{
    partial class musicPlayerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new Container();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(musicPlayerForm));
            playCheck = new CheckBox();
            musicDurationTextLabel = new Label();
            musicSearcher = new FolderBrowserDialog();
            lockToSongCheck = new CheckBox();
            restartSongButton = new Button();
            skipSongButton = new Button();
            playlistDisplay = new ListBox();
            songNameLabel = new Label();
            shuffleCheck = new CheckBox();
            findPlaylistButton = new Button();
            songDurationUpdater = new System.Windows.Forms.Timer(components);
            musicDurationTrackBar = new TrackBar();
            muteCheck = new CheckBox();
            volumeTextBox = new TextBox();
            volumeTrackBar = new TrackBar();
            audioPlayer = new AxWindowsMediaPlayer();
            ((ISupportInitialize)musicDurationTrackBar).BeginInit();
            ((ISupportInitialize)volumeTrackBar).BeginInit();
            ((ISupportInitialize)audioPlayer).BeginInit();
            SuspendLayout();
            // 
            // playCheck
            // 
            playCheck.Appearance = Appearance.Button;
            playCheck.BackColor = Color.SteelBlue;
            playCheck.CheckAlign = ContentAlignment.TopCenter;
            playCheck.Cursor = Cursors.Hand;
            playCheck.FlatAppearance.BorderSize = 0;
            playCheck.FlatStyle = FlatStyle.Flat;
            playCheck.ForeColor = Color.AntiqueWhite;
            playCheck.Location = new Point(2, 90);
            playCheck.Margin = new Padding(2, 3, 2, 3);
            playCheck.Name = "playCheck";
            playCheck.Size = new Size(75, 24);
            playCheck.TabIndex = 1;
            playCheck.Text = "Play";
            playCheck.TextAlign = ContentAlignment.MiddleCenter;
            playCheck.UseVisualStyleBackColor = false;
            playCheck.CheckedChanged += toggleAudioPlay;
            playCheck.Paint += paint_checkBox;
            playCheck.MouseDown += InvertCheckBoxIfFalse;
            // 
            // musicDurationTextLabel
            // 
            musicDurationTextLabel.AutoSize = true;
            musicDurationTextLabel.BackColor = Color.DimGray;
            musicDurationTextLabel.ForeColor = Color.AntiqueWhite;
            musicDurationTextLabel.Location = new Point(2, 69);
            musicDurationTextLabel.Margin = new Padding(2, 0, 2, 0);
            musicDurationTextLabel.Name = "musicDurationTextLabel";
            musicDurationTextLabel.Size = new Size(119, 17);
            musicDurationTextLabel.TabIndex = 3;
            musicDurationTextLabel.Text = "00:00:00 / 00:00:00";
            // 
            // musicSearcher
            // 
            musicSearcher.Description = "Select a folder containing valid audio files, or shortcuts to valid audio files";
            // 
            // lockToSongCheck
            // 
            lockToSongCheck.Appearance = Appearance.Button;
            lockToSongCheck.BackColor = Color.Indigo;
            lockToSongCheck.Cursor = Cursors.Hand;
            lockToSongCheck.FlatAppearance.BorderSize = 0;
            lockToSongCheck.FlatStyle = FlatStyle.Flat;
            lockToSongCheck.ForeColor = Color.AntiqueWhite;
            lockToSongCheck.Location = new Point(81, 120);
            lockToSongCheck.Margin = new Padding(2, 3, 2, 3);
            lockToSongCheck.Name = "lockToSongCheck";
            lockToSongCheck.Size = new Size(75, 24);
            lockToSongCheck.TabIndex = 4;
            lockToSongCheck.Text = "Lock";
            lockToSongCheck.TextAlign = ContentAlignment.MiddleCenter;
            lockToSongCheck.UseVisualStyleBackColor = false;
            lockToSongCheck.Paint += paint_checkBox;
            lockToSongCheck.MouseDown += InvertCheckBox;
            // 
            // restartSongButton
            // 
            restartSongButton.BackColor = Color.SteelBlue;
            restartSongButton.Cursor = Cursors.Hand;
            restartSongButton.FlatAppearance.BorderSize = 0;
            restartSongButton.FlatStyle = FlatStyle.Flat;
            restartSongButton.ForeColor = Color.AntiqueWhite;
            restartSongButton.Location = new Point(81, 90);
            restartSongButton.Margin = new Padding(2, 3, 2, 3);
            restartSongButton.Name = "restartSongButton";
            restartSongButton.Size = new Size(75, 24);
            restartSongButton.TabIndex = 5;
            restartSongButton.Text = "Restart";
            restartSongButton.UseVisualStyleBackColor = false;
            restartSongButton.Click += RestartSong;
            restartSongButton.Paint += paint_button;
            restartSongButton.MouseDown += InvertButton;
            restartSongButton.MouseUp += InvertButton;
            // 
            // skipSongButton
            // 
            skipSongButton.BackColor = Color.Indigo;
            skipSongButton.Cursor = Cursors.Hand;
            skipSongButton.FlatAppearance.BorderSize = 0;
            skipSongButton.FlatStyle = FlatStyle.Flat;
            skipSongButton.ForeColor = Color.AntiqueWhite;
            skipSongButton.Location = new Point(2, 120);
            skipSongButton.Margin = new Padding(2, 3, 2, 3);
            skipSongButton.Name = "skipSongButton";
            skipSongButton.Size = new Size(75, 24);
            skipSongButton.TabIndex = 6;
            skipSongButton.Text = "Skip";
            skipSongButton.UseVisualStyleBackColor = false;
            skipSongButton.Click += SkipSong;
            skipSongButton.Paint += paint_button;
            skipSongButton.MouseDown += InvertButton;
            skipSongButton.MouseUp += InvertButton;
            // 
            // playlistDisplay
            // 
            playlistDisplay.BackColor = Color.Indigo;
            playlistDisplay.BorderStyle = BorderStyle.None;
            playlistDisplay.Cursor = Cursors.Hand;
            playlistDisplay.DrawMode = DrawMode.OwnerDrawVariable;
            playlistDisplay.ForeColor = Color.AntiqueWhite;
            playlistDisplay.FormattingEnabled = true;
            playlistDisplay.ItemHeight = 15;
            playlistDisplay.Location = new Point(2, 150);
            playlistDisplay.Margin = new Padding(2, 3, 2, 3);
            playlistDisplay.Name = "playlistDisplay";
            playlistDisplay.Size = new Size(380, 408);
            playlistDisplay.TabIndex = 7;
            playlistDisplay.DrawItem += draw_playlistDisplay_item;
            playlistDisplay.DoubleClick += selectSong;
            // 
            // songNameLabel
            // 
            songNameLabel.AutoSize = true;
            songNameLabel.BackColor = Color.SteelBlue;
            songNameLabel.ForeColor = Color.AntiqueWhite;
            songNameLabel.Location = new Point(2, 1);
            songNameLabel.Margin = new Padding(2, 0, 2, 0);
            songNameLabel.Name = "songNameLabel";
            songNameLabel.Size = new Size(101, 17);
            songNameLabel.TabIndex = 8;
            songNameLabel.Text = "No Songs Found!";
            // 
            // shuffleCheck
            // 
            shuffleCheck.Appearance = Appearance.Button;
            shuffleCheck.BackColor = Color.Indigo;
            shuffleCheck.Cursor = Cursors.Hand;
            shuffleCheck.FlatAppearance.BorderSize = 0;
            shuffleCheck.FlatStyle = FlatStyle.Flat;
            shuffleCheck.ForeColor = Color.AntiqueWhite;
            shuffleCheck.Location = new Point(160, 120);
            shuffleCheck.Margin = new Padding(2, 3, 2, 3);
            shuffleCheck.Name = "shuffleCheck";
            shuffleCheck.Size = new Size(75, 24);
            shuffleCheck.TabIndex = 10;
            shuffleCheck.Text = "Shuffle";
            shuffleCheck.TextAlign = ContentAlignment.MiddleCenter;
            shuffleCheck.UseVisualStyleBackColor = false;
            shuffleCheck.CheckedChanged += InvertCheckBoxIfFalse;
            shuffleCheck.Paint += paint_checkBox;
            shuffleCheck.MouseDown += InvertCheckBoxIfFalse;
            // 
            // findPlaylistButton
            // 
            findPlaylistButton.BackColor = Color.Indigo;
            findPlaylistButton.Cursor = Cursors.Hand;
            findPlaylistButton.FlatAppearance.BorderSize = 0;
            findPlaylistButton.FlatStyle = FlatStyle.Flat;
            findPlaylistButton.ForeColor = Color.AntiqueWhite;
            findPlaylistButton.Location = new Point(278, 120);
            findPlaylistButton.Margin = new Padding(2, 3, 2, 3);
            findPlaylistButton.Name = "findPlaylistButton";
            findPlaylistButton.Size = new Size(104, 24);
            findPlaylistButton.TabIndex = 11;
            findPlaylistButton.Text = "Find Playlist";
            findPlaylistButton.UseVisualStyleBackColor = false;
            findPlaylistButton.Click += FindSaveFolder;
            findPlaylistButton.Paint += paint_button;
            findPlaylistButton.MouseDown += InvertButton;
            findPlaylistButton.MouseUp += InvertButton;
            // 
            // songDurationUpdater
            // 
            songDurationUpdater.Enabled = true;
            songDurationUpdater.Interval = 1;
            songDurationUpdater.Tick += RecordSongDuration;
            // 
            // musicDurationTrackBar
            // 
            musicDurationTrackBar.BackColor = Color.DimGray;
            musicDurationTrackBar.Location = new Point(2, 21);
            musicDurationTrackBar.Margin = new Padding(2, 3, 2, 3);
            musicDurationTrackBar.Name = "musicDurationTrackBar";
            musicDurationTrackBar.RightToLeft = RightToLeft.No;
            musicDurationTrackBar.Size = new Size(380, 45);
            musicDurationTrackBar.TabIndex = 13;
            musicDurationTrackBar.TickStyle = TickStyle.Both;
            musicDurationTrackBar.MouseUp += restartSongHere;
            // 
            // muteCheck
            // 
            muteCheck.Appearance = Appearance.Button;
            muteCheck.BackColor = Color.SteelBlue;
            muteCheck.Cursor = Cursors.Hand;
            muteCheck.FlatAppearance.BorderSize = 0;
            muteCheck.FlatStyle = FlatStyle.Flat;
            muteCheck.ForeColor = Color.AntiqueWhite;
            muteCheck.ImageAlign = ContentAlignment.BottomLeft;
            muteCheck.Location = new Point(160, 90);
            muteCheck.Margin = new Padding(2, 3, 2, 3);
            muteCheck.Name = "muteCheck";
            muteCheck.Size = new Size(75, 24);
            muteCheck.TabIndex = 14;
            muteCheck.Text = "Mute";
            muteCheck.TextAlign = ContentAlignment.MiddleCenter;
            muteCheck.UseVisualStyleBackColor = false;
            muteCheck.CheckedChanged += MuteCheckHandler;
            muteCheck.Paint += paint_checkBox;
            muteCheck.MouseDown += InvertCheckBoxIfFalse;
            muteCheck.MouseUp += InvertCheckBoxIfTrue;
            // 
            // volumeTextBox
            // 
            volumeTextBox.BackColor = Color.DimGray;
            volumeTextBox.BorderStyle = BorderStyle.None;
            volumeTextBox.Cursor = Cursors.IBeam;
            volumeTextBox.ForeColor = Color.AntiqueWhite;
            volumeTextBox.Location = new Point(244, 69);
            volumeTextBox.Margin = new Padding(2, 3, 2, 3);
            volumeTextBox.Name = "volumeTextBox";
            volumeTextBox.Size = new Size(30, 17);
            volumeTextBox.TabIndex = 15;
            volumeTextBox.Text = "100";
            volumeTextBox.TextAlign = HorizontalAlignment.Center;
            volumeTextBox.KeyDown += ChangeVolumeTextBox;
            volumeTextBox.Leave += ChangeVolumeTextBox;
            // 
            // volumeTrackBar
            // 
            volumeTrackBar.BackColor = Color.DimGray;
            volumeTrackBar.Location = new Point(278, 69);
            volumeTrackBar.Margin = new Padding(2, 3, 2, 3);
            volumeTrackBar.Maximum = 100;
            volumeTrackBar.Name = "volumeTrackBar";
            volumeTrackBar.Size = new Size(104, 45);
            volumeTrackBar.TabIndex = 16;
            volumeTrackBar.TickStyle = TickStyle.Both;
            volumeTrackBar.Scroll += ChangeVolumeTrackBar;
            // 
            // audioPlayer
            // 
            audioPlayer.Enabled = true;
            audioPlayer.Location = new Point(307, -5);
            audioPlayer.Margin = new Padding(2, 3, 2, 3);
            audioPlayer.Name = "audioPlayer";
            audioPlayer.OcxState = (AxHost.State)resources.GetObject("audioPlayer.OcxState");
            audioPlayer.Size = new Size(75, 23);
            audioPlayer.TabIndex = 17;
            audioPlayer.Visible = false;
            audioPlayer.PlayStateChange += WrapUpSong;
            // 
            // musicPlayerForm
            // 
            BackColor = Color.Black;
            ClientSize = new Size(384, 561);
            Controls.Add(audioPlayer);
            Controls.Add(volumeTrackBar);
            Controls.Add(volumeTextBox);
            Controls.Add(muteCheck);
            Controls.Add(musicDurationTrackBar);
            Controls.Add(findPlaylistButton);
            Controls.Add(shuffleCheck);
            Controls.Add(songNameLabel);
            Controls.Add(playlistDisplay);
            Controls.Add(skipSongButton);
            Controls.Add(restartSongButton);
            Controls.Add(lockToSongCheck);
            Controls.Add(musicDurationTextLabel);
            Controls.Add(playCheck);
            Font = new Font("Calibri", 10F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 3, 2, 3);
            Name = "musicPlayerForm";
            Text = "Music Playlist Player";
            ((ISupportInitialize)musicDurationTrackBar).EndInit();
            ((ISupportInitialize)volumeTrackBar).EndInit();
            ((ISupportInitialize)audioPlayer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox playCheck;
        private Label musicDurationTextLabel;
        private FolderBrowserDialog musicSearcher;
        private CheckBox lockToSongCheck;
        private Button restartSongButton;
        private Button skipSongButton;
        private ListBox playlistDisplay;
        private Label songNameLabel;
        private CheckBox shuffleCheck;
        private Button findPlaylistButton;
        private System.Windows.Forms.Timer songDurationUpdater;
        private TrackBar musicDurationTrackBar;
        private CheckBox muteCheck;
        private TextBox volumeTextBox;
        private TrackBar volumeTrackBar;
        private AxWMPLib.AxWindowsMediaPlayer audioPlayer;
    }
}
