// remade by Dan Quinsley! 9/1/2026
// That moment when you accidentally delete the current code version, and have to rebuild using a decompiler and an old version ('-')
using WMPLib;
using IWshRuntimeLibrary;
using System.Diagnostics;

namespace Music_Player
{
    public partial class musicPlayerForm : Form // The form
    {
        // Attributes

        private Color SteelBlueInvert = Color.FromArgb((int)byte.MaxValue - (int)Color.SteelBlue.R, (int)byte.MaxValue - (int)Color.SteelBlue.G, (int)byte.MaxValue - (int)Color.SteelBlue.B);
        private Color AntiqueWhiteInvert = Color.FromArgb((int)byte.MaxValue - (int)Color.AntiqueWhite.R, (int)byte.MaxValue - (int)Color.AntiqueWhite.G, (int)byte.MaxValue - (int)Color.AntiqueWhite.B);
        private Color IndigoInvert = Color.FromArgb((int)byte.MaxValue - (int)Color.Indigo.R, (int)byte.MaxValue - (int)Color.Indigo.G, (int)byte.MaxValue - (int)Color.Indigo.B);

        // Don't question the goliath, it is necessary (probably not but still).
        static public String[] ValidAudioTypes = { "asf", "wma", "wmv", "wm", "asx", "wax", "wvx", "wmx", "wpl", "dvr-ms", "wmd", "avi", "mpg", "mpeg", "mlv", "mp2", "mp3", "mpa", "mpe", "m3u", "mid", "midi", "rmi", "aif", "aifc", "aiff", "au", "snd", "wav", "cda", "ivf", "wmz", "wms", "mov", "m4a", "mp4", "m4v", "mp4v", "3g2", "3gp2", "3gp", "3gpp", "aac", "adt", "adts", "m2ts", "flac" };
        private String PlaylistName { get; set; } // Should only be set by the assign function
        private void assign_PlaylistName() // Assigns the correct value to PlaylistName
        {
            PlaylistName = fileManipulator.FindFolderName(Properties.Settings.Default.playlistFolderPath);
        }

        private List<Song> Songs { get; set; } // Should only be set by the assign function
        private void assign_Songs(out bool success) // Assigns songs based on what valid audio can be found in the playlist folder
        {
            success = true;
            Songs = new List<Song>();
            String playlistFolderPath = Properties.Settings.Default.playlistFolderPath; // Cuts down references
            String tempString; // For loops
            if (playlistFolderPath != null && playlistFolderPath != "")
            {
                // Finds all filepaths in a folder
                String[] filePaths;
                try
                {
                    filePaths = Directory.GetFiles
                    (
                        playlistFolderPath,
                        "*.*",
                        SearchOption.TopDirectoryOnly
                    );
                }
                catch (DirectoryNotFoundException e) // Should only ever trigger if for some reason the default setting value is wrong.
                {
                    success = false;
                    return;
                }

                List<String> songFilePaths = new List<String>(); // Stores filepaths that are media that is playable
                foreach (String filePath in filePaths) // Checks if a filepath is valid, and adds to songFilePaths if it is
                {
                    tempString = fileManipulator.ConvertPointer(filePath);
                    foreach (String validAudioType in musicPlayerForm.ValidAudioTypes)
                    {
                        if (tempString.EndsWith('.' + validAudioType))
                        {
                            songFilePaths.Add(tempString);
                        }
                    }
                }

                foreach (String songFilePath in songFilePaths) // Converts data in songFilePaths into actual songs
                {
                    Songs.Add(new Song(songFilePath));
                }
                if (Songs.Count > 0) // Alphabetizes the playlist. This order will be the default
                {
                    Songs = Songs.OrderBy(Song => Song.Name).ToList();
                }
                assign_songOrder(); // Needs to happen as it is based off Songs
                update_songNameLabel(); // Needs to happen to update to correspondingly new data
            }
        }

        private void assign_Songs() // Incase you don't care about success
        {
            assign_Songs(out bool success);
        }

        private int SongCounter { get; set; } // Counts how many songs have been played up to the maximum amount in a playlist - 1, reseting once reaching max. Used for using SongOrder.

        private int[] SongOrder { get; set; } // Should only be set by the assign function
        private void assign_songOrder() // Assigns correct value to SongOrder
        { // Assigns a series of index values to songOrder
            SongCounter = 0;
            SongOrder = new int[Songs.Count];
            if (shuffleCheck.Checked) // If it is shuffled. Makes each song play once in a completely new order.
            {
                int tempInt;
                Random random = new Random();
                List<int> availableIndices = new List<int>();
                for (int i = 0; i < SongOrder.Length; i++) // Makes a list of incrementing integers
                {
                    availableIndices.Add(i);
                }
                for (int i = 0; i < SongOrder.Length; i++) // Randomly assigns integers with each being unique. Makes it so a shuffle playlist goes through each song, and if unshuffled, just plays out as normal
                {
                    tempInt = random.Next(availableIndices.Count);
                    SongOrder[i] = availableIndices[tempInt];
                    availableIndices.RemoveAt(tempInt);
                }
            }
            else // If it is unshuffled. Makes each song play in original order.
            {
                for (int i = 0; i < SongOrder.Length; i++)
                {
                    SongOrder[i] = i;
                }
            }
            update_playlistDisplay(); // This needs to happen to correspond to new order
        }

        bool WrappingUp { get; set; } // Used to prevent repeated calls to WrappingUpSong function

        private double SongDuration { get; set; } // Used to record the current duration of a song. Is in milliseconds.
        private double MaxSongDuration { get; set; } // Should only be set by its assign function
        private void assign_MaxSongDuration() // Assigns correct value to MaxSongDuration
        {
            if (audioPlayer.currentMedia != null) // If there is a song.
            {
                MaxSongDuration = audioPlayer.currentMedia.duration * 1000;
            } else // If there is no song
            {
                MaxSongDuration = 0;  
            }
            assign_MaxSongDurationString(); // Needs to happen due to correspond to new data
        }
        private String MaxSongDurationString { get; set; } // Should only be set by its assign function. Used to record a display value for max duration of media
        private void assign_MaxSongDurationString() // Assigns correct value to MaxSongDurationString
        {
            MaxSongDurationString = TimeSpan.FromMilliseconds(MaxSongDuration).ToString(@"hh\:mm\:ss\.fff"); // hours / minutes / seconds . milliseconds
        }

        private bool IsShuffled { get; set; } // Records if the playlist has been shuffled. Used to make it so the shuffle doesn't swap songs immediately when used, or cause effect if accidentally clicked.

        private int unmutedVolume { get; set; } // Records what the volume was before a mute, so when unmuting, the volume is set to this.

        // Methods
        private async void selectSong(object sender, EventArgs e) // Used to select a song from the ListBox displaying the songs in a playlist
        {
            audioPlayer.Ctlcontrols.stop();
            SongCounter = playlistDisplay.SelectedIndex; // Yes, they are 1 to 1.
            await update_audioPlayer_URL(); // Changes the song
            ToggleAudioPlay(); // Triggers play if playCheck was already checked.
        }

        private void update_playlistDisplay() // Updates the display to look correct
        {
            playlistDisplay.Items.Clear(); // Clears old display
            for (int i = 0; i < SongOrder.Length; i++) // Makes new display
            {
                playlistDisplay.Items.Add(Songs[SongOrder[i]].Name);
            }
        }

        private void draw_playlistDisplay_item(object sender, DrawItemEventArgs e) // How it handles drawing each item in playlistDisplay. Used to highlight stuff
        {
            if (e.Index < 0) return;
            Color backColor = this.playlistDisplay.BackColor;
            Color foreColor = this.playlistDisplay.ForeColor;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected) // Highlights clicked on items
            {
                backColor = this.IndigoInvert;
                foreColor = this.AntiqueWhiteInvert;
            } else if (SongCounter == e.Index) // Highlights the current song
            {
                backColor = Color.SteelBlue;
            } 
            // Don't ask what these lines do. I just nooked them. They apparently draw the items with all the preestablished data.
            using (var bg = new SolidBrush(backColor))
                e.Graphics.FillRectangle(bg, e.Bounds);
            TextRenderer.DrawText
            (
                e.Graphics,
                playlistDisplay.Items[e.Index].ToString(),
                e.Font,
                e.Bounds,
                foreColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            );
            e.DrawFocusRectangle();
        }

        private async Task<bool> update_audioPlayer_URL() // Used to make the media player change to a new song
        {
            update_songNameLabel(); // Updates it to correspond
            update_playlistDisplay(); // Updates it to correspond
            if (Songs.Count > 0) // If there is a song
            {
                // This entire mess is dedicated to dealing with the bs of duration not changing value unless it is played.
                audioPlayer.URL = Songs[SongOrder[SongCounter]].filePath;
                RecordSongDuration();
                audioPlayer.settings.volume = 0; // Make it so you can't hear the shame
                audioPlayer.Ctlcontrols.play(); // This is fucking stupid, but to make the audioPlayer change its duration value it needs to hear a play call once! This needs to stay, along with the stop, otherwise you can't change the duration of a song until it is started!
                await Task.Delay(100);
                audioPlayer.Ctlcontrols.stop();
                audioPlayer.Ctlcontrols.currentPosition = 0;
                RecordSongDuration();
                audioPlayer.settings.volume = Properties.Settings.Default.volume; // Make it so you can't hear the good times
            } else // No song :(
            {
                audioPlayer.URL = null;
            }
            return true;
        }

        private void update_songNameLabel() // Updates songNameLabel to be correct
        {
            if (Songs.Count > 0) // Is song
            {
                songNameLabel.Text = '"' + Songs[SongOrder[SongCounter]].Name + "\" - \"" + PlaylistName + '"';
            } else // No song :(
            {
                songNameLabel.Text = "No Songs Found!";
            }
        }

        private void update_musicDurationTextLabel() // Updates musicDurationTextLabel to be correct
        {
            assign_MaxSongDuration(); // I know this looks like a waster, but fudging it into update_audioPlayer_URL does not work
            if (musicDurationTrackBar.Capture) // Changes to correspond to how the scroller is being adjusted
            {
                musicDurationTextLabel.Text = TimeSpan.FromMilliseconds(musicDurationTrackBar.Value).ToString(@"hh\:mm\:ss\.fff") + " / " + MaxSongDurationString;
            }
            else // Shows current duration time
            {
                musicDurationTextLabel.Text = TimeSpan.FromMilliseconds(SongDuration).ToString(@"hh\:mm\:ss\.fff") + " / " + MaxSongDurationString;
            }

        }

        /* If we ever want a progress bar
        private void update_musicDurationProgressBar() // Updates musicDurationProgressBar to be correct.
        {
            musicDurationProgressBar.Maximum = (int)MaxSongDuration; // Looks unneccessary but it is
            musicDurationProgressBar.Value = (int)Math.Min(SongDuration, MaxSongDuration);
        }
        */

        private void update_musicDurationTrackBar() // Updates musicDurationProgressBar to be correct
        {
            if (!musicDurationTrackBar.Capture) // If it isn't captured, will keep up with current song duration
            {
                musicDurationTrackBar.Maximum = (int)MaxSongDuration; // Looks unneccessary but it is
                musicDurationTrackBar.Value = (int)Math.Min(SongDuration, MaxSongDuration);
            }
        }

        private void RecordSongDuration() // Used to display time stuff
        {
            update_musicDurationTextLabel();
            // update_musicDurationProgressBar(); // Defunct
            update_musicDurationTrackBar();
        }

        private void RecordSongDuration(object sender, EventArgs e) // Used for recording the current duration of a song
        {
            SongDuration = audioPlayer.Ctlcontrols.currentPosition * 1000; // currentPosition is in seconds. Bruh...
            RecordSongDuration();
        }

        private async void FindSaveFolder(object sender, EventArgs e) // Opens a folderBrowserDialog, and saves the address of the folder selected to Properties.Settings.Default.playlistFolderPath for if user closes and reopens.
        {
            if (musicSearcher.ShowDialog() == DialogResult.OK)
            {
                Properties.Settings.Default.playlistFolderPath = musicSearcher.SelectedPath;
                Properties.Settings.Default.Save();
                // Everything past is due response to new data
                assign_PlaylistName();
                assign_Songs();
                await update_audioPlayer_URL();
                ToggleAudioPlay();
            }
        }

        private void ToggleAudioPlay() // Starts, or stops playing audio based on the value of playCheck
        {
            if (Songs.Count > 0) // Checks if there is even a song to play
            {
                if (playCheck.Checked) // If play is ok
                {
                    audioPlayer.Ctlcontrols.currentPosition = SongDuration / 1000;
                    audioPlayer.Ctlcontrols.play();
                }
                else // If play is not ok
                {
                    SongDuration = audioPlayer.Ctlcontrols.currentPosition * 1000;
                    audioPlayer.Ctlcontrols.pause();
                }
            }
        }

        private void toggleAudioPlay(object sender, EventArgs e) // if playCheck changes :|
        {
            this.InvertCheckBoxIfState(sender, e);
            ToggleAudioPlay();
        }

        private async void WrapUpSong(bool ignoreLock = false) // Makes the shift to the next song
        {
            if (!WrappingUp) // To prevent retriggers when already in the process
            {
                SongDuration = 0;
                RecordSongDuration(); // Display back at start
                WrappingUp = true;
                if (lockToSongCheck.Checked && !ignoreLock) // Ignore lock is just used for skipping, to make it look less bad than just manipulating lockToSongCheck. Makes it keep playing the same song forever and ever, and even after that.
                {
                    await Task.Delay(100);
                    ToggleAudioPlay();
                }
                else // If no lock
                {
                    if (IsShuffled ^ shuffleCheck.Checked) // Shuffles the playlist if unshuffled, and unshuffles if shuffled.
                    {
                        IsShuffled = shuffleCheck.Checked;
                        assign_songOrder();
                        SongCounter = 0;
                    }
                    else // Iterates through the playlist
                    {
                        SongCounter++;
                        if (SongCounter >= SongOrder.Length)
                        {
                            assign_songOrder();
                            SongCounter = 0;
                        }
                    }
                    await update_audioPlayer_URL(); // Ofcourse
                    ToggleAudioPlay(); // to start playing if playCheck is checked.
                }
                WrappingUp = false;
            }
        }

        private void WrapUpSong(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e) // Used for handling the end of a song
        {
            if ((WMPPlayState)e.newState == WMPPlayState.wmppsMediaEnded) WrapUpSong();
        }

        private void restartSongHere(double newSongDuration) // Restarts the song at a certain place. Can be used to change duration!
        {
            audioPlayer.Ctlcontrols.stop();
            SongDuration = newSongDuration;
            audioPlayer.Ctlcontrols.currentPosition = SongDuration / 1000; // currentPosition in seconds moment
            RecordSongDuration(); // Records
            ToggleAudioPlay(); // Restarts play if playCheck is happy
        }

        private void restartSongHere(object sender, EventArgs e) // Used by trackbar
        {
            restartSongHere(musicDurationTrackBar.Value);
        }

        private void RestartSong(object sender, EventArgs e) // Used by restart button to restart
        {
            restartSongHere(0);
        }

        private void SkipSong(object sender, EventArgs e) // Skips the song to the next
        {
            WrapUpSong(true);
        }

        private void ChangeVolume(int newVolume) // bruh, read. It changes volume! Also indirectly controls mute.
        {
            if (newVolume <= 0) // If below zero (subnautica), makes 0.
            {
                Properties.Settings.Default.volume = 0;
                muteCheck.Checked = true;
            }
            else if (newVolume >= 100) // If you're a rocket ship on the way to mars, it makes it too the moon at 100 volume
            {
                Properties.Settings.Default.volume = 100;
                Properties.Settings.Default.Save();
                muteCheck.Checked = false;
            }
            else // If it's just right!
            {
                Properties.Settings.Default.volume = newVolume;
                Properties.Settings.Default.Save();
                muteCheck.Checked = false;
            }
            volumeTextBox.Text = Properties.Settings.Default.volume.ToString(); // Updates text display
            volumeTrackBar.Value = Properties.Settings.Default.volume; // Updates bar
            audioPlayer.settings.volume = Properties.Settings.Default.volume; // Updates the volume
        }

        private void ChangeVolumeTextBox() // Changes volume based off the textbox, or corrects it if invalid characters are present. Exists to handle different types of args
        {
            muteCheck.Checked = false;
            int newVolume;
            bool convertIntSuccess = int.TryParse(volumeTextBox.Text, out newVolume);
            if (convertIntSuccess) // If the user was a good boy
            {
                ChangeVolume(newVolume);
            }
            else // Naughty Naughty!!! Punishment reversion!
            {
                volumeTextBox.Text = Properties.Settings.Default.volume.ToString();
            }
        }

        private void ChangeVolumeTextBox(object sender, KeyEventArgs e) // For enters in the textbox
        {
            if (e.KeyCode == Keys.Enter)
            {
                ChangeVolumeTextBox();
            }
        }

        private void ChangeVolumeTextBox(object sender, EventArgs e) // For unfocuses from the textbox
        {
            ChangeVolumeTextBox();
        }

        private void ChangeVolumeTrackBar(object sender, EventArgs e) // Changes volume when the scroll is released
        {
            ChangeVolume(volumeTrackBar.Value);
        }

        private void MuteCheckHandler(object sender, EventArgs e) // Handles muteCheck changing values
        {
            InvertCheckBox(sender, e);
            if (muteCheck.Checked) // If checked, mutes volume, and saves unmuted.
            {
                unmutedVolume = Properties.Settings.Default.volume;
                ChangeVolume(0);
            } else
            {
                if (unmutedVolume == 0) // If unmuted was 0, likely from means outside of le muteCheck, puts it back to max
                {
                    ChangeVolume(100);
                } else // If muteCheck was pressed, and unpressed!
                {
                    ChangeVolume(unmutedVolume);
                }
            }
        }

        private void InvertCheckBoxIfState(object sender, EventArgs e, bool state = false) // Inverts checkbox if its checked state is the same as "state"
        {
            if (((CheckBox)sender).Checked == state) InvertCheckBox(sender, e);
        }

        private void InvertCheckBoxIfFalse(object sender, EventArgs e) // Exists so it can be called by objects on the form
        {
            this.InvertCheckBoxIfState(sender, e);
        }

        private void InvertCheckBoxIfTrue(object sender, EventArgs e) // Exists so it can be called by objects on the form
        {
            this.InvertCheckBoxIfState(sender, e, true);
        }

        private void InvertCheckBox(object sender, EventArgs e) // Inverts checkbox backcolor, and forecolor
        {
            CheckBox checkBox = (CheckBox)sender;
            checkBox.BackColor = Color.FromArgb((int)byte.MaxValue - (int)checkBox.BackColor.R, (int)byte.MaxValue - (int)checkBox.BackColor.G, (int)byte.MaxValue - (int)checkBox.BackColor.B);
            checkBox.ForeColor = Color.FromArgb((int)byte.MaxValue - (int)checkBox.ForeColor.R, (int)byte.MaxValue - (int)checkBox.ForeColor.G, (int)byte.MaxValue - (int)checkBox.ForeColor.B);
        }

        private void paint_checkBox(object sender, PaintEventArgs e) // Paints a checkBox, so we don't have to deal with the auto bs
        {
            CheckBox checkBox = (CheckBox)sender;
            Color backColor = checkBox.BackColor;
            Color foreColor = checkBox.ForeColor;
            using (SolidBrush solidBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle((Brush)solidBrush, checkBox.ClientRectangle);
            Rectangle rectangle = new Rectangle(0, (checkBox.Height - 14) / 2, 14, 14);
            TextRenderer.DrawText
            (
                (IDeviceContext)e.Graphics,
                checkBox.Text,
                checkBox.Font,
                new Point((checkBox.Width - TextRenderer.MeasureText(checkBox.Text, checkBox.Font).Width) / 2,
                (checkBox.Height - checkBox.Font.Height) / 2),
                foreColor
            );
        }

        private void InvertButton(object sender, EventArgs e) // Inverts button backcolor, and forecolor
        {
            Button button = (Button)sender;
            button.BackColor = Color.FromArgb((int)byte.MaxValue - (int)button.BackColor.R, (int)byte.MaxValue - (int)button.BackColor.G, (int)byte.MaxValue - (int)button.BackColor.B);
            button.ForeColor = Color.FromArgb((int)byte.MaxValue - (int)button.ForeColor.R, (int)byte.MaxValue - (int)button.ForeColor.G, (int)byte.MaxValue - (int)button.ForeColor.B);
        }

        private void paint_button(object sender, PaintEventArgs e) // Paints a button, so we don't have to deal with the auto bs
        {
            Button button = (Button)sender;
            Color backColor = button.BackColor;
            Color foreColor = button.ForeColor;
            using (SolidBrush solidBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle((Brush)solidBrush, button.ClientRectangle);
            Rectangle rectangle = new Rectangle(0, (button.Height - 14) / 2, 14, 14);
            TextRenderer.DrawText
            (
                (IDeviceContext)e.Graphics,
                button.Text,
                button.Font,
                new Point((button.Width - TextRenderer.MeasureText(button.Text, button.Font).Width) / 2,
                (button.Height - button.Font.Height) / 2),
                foreColor
            );
        }

        // Constructors
        public musicPlayerForm() // Handles all that stuff like a goodboy!
        {
            InitializeComponent();
            // This makes it so it doesn't need to be retyped if the array ever changes.
            musicSearcher.Description += " (" + ValidAudioTypes[0];
            for (int i = 1; i < ValidAudioTypes.Length; i++)
            {
                musicSearcher.Description += ", "+ ValidAudioTypes[i];
            }
            musicSearcher.Description += ')';
            Songs = new List<Song>();
            SongOrder = new int[Songs.Count];
            SongCounter = 0;
            WrappingUp = false;
            SongDuration = 0;
            MaxSongDuration = 0;
            MaxSongDurationString = "";
            IsShuffled = false;
            if (Properties.Settings.Default.playlistFolderPath != null)
            {
                assign_Songs(out bool success); // Incase the default is not right
                if (success)
                {
                    assign_PlaylistName();
                    update_audioPlayer_URL();
                }
            }
            ChangeVolume(Properties.Settings.Default.volume);
        }
    };

    class Song // Holds info on the filePath, and name. It's a simple lad.
    {
        // Attributes
        public String Name { get; set; } // Should only be set by FilePath's setter
        public String filePath;
        public String FilePath
        {
            get
            {
                return filePath;
            }
            set
            {
                filePath = value;
                Name = fileManipulator.FindFileName(filePath); // Sets name
            }
        }

        // Methods

        // Constructors
        public Song(String filePath)
        {
            FilePath = filePath;
        }
    };

    class fileManipulator // It's used to manipulate files in shared ways >:).
    {
        private static WshShell shell = new WshShell();
        public static String FindFolderName(String folderPath) // Finds name of folder from path
        {
            for (int i = folderPath.Length - 1; i >= 0; i--)
            {
                if (folderPath[i] == '\\')
                {
                    return folderPath.Substring(i + 1);
                }
            }
            return folderPath;
        }
        public static String FindFileName(String filePath) // Finds name of file from path
        {
            String output = FindFolderName(filePath);
            for (int i = output.Length - 1; i >= 0; i--)
            {
                if (output[i] == '.')
                {
                    return output.Substring(0, i);
                }
            }
            return output;
        }
        public static String ConvertPointer(String filePath) // Converts shortcuts into filepaths to their targets, and if they aren't a shortcut, returns the original filepath.
        {
            if (filePath.EndsWith(".lnk")) return ((IWshShortcut)shell.CreateShortcut(filePath)).TargetPath; // If it is a shortcut
            else return filePath; // If it isn't
        }
    }
}