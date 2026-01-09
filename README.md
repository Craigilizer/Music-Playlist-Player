This is a cool funky music player that can play media types (including shortcuts that lead to media types) ending in... oh just look at the code I am not rewriting that:
static public String[] ValidAudioTypes = { "asf", "wma", "wmv", "wm", "asx", "wax", "wvx", "wmx", "wpl", "dvr-ms", "wmd", "avi", "mpg", "mpeg", "mlv", "mp2", "mp3", "mpa", "mpe", "m3u", "mid", "midi", "rmi", "aif", "aifc", "aiff", "au", "snd", "wav", "cda", "ivf", "wmz", "wms", "mov", "m4a", "mp4", "m4v", "mp4v", "3g2", "3gp2", "3gp", "3gpp", "aac", "adt", "adts", "m2ts", "flac" };

Anywho, this is the function of all the elements:
- Play Button: plays when pressed, and paused when unpressed
- Restart Button: restarts the song
- Mute Button: Mutes the audio, unmuting to previous audio if pressed again, or to max if you used another method
- Skip Button: Skips the song, goes to the next
- Lock Button: Makes the player stay locked to the same song. There is no loop button since it will always automatically do that since everyone likes that!
- Shuffle: Shuffles the alphabetized list into a version with randomized order, allowing randomness, but guarential that each song will play in a shuffled list
- Find Playlist: Opens file explorer, and the folder selected will be used as a playlist.
- Media TrackBar: Tracks duration of the song, and can be manipulated to change what point in the song it is
- Volume Textbox: Displays current volume and can be edited to change volume.
- Volume Trackbar: Displays current volume and can be edited to change volume.
- Playlist display: Displays current song, and can select songs through a double click.

Anyways, if you're reading this, thanks! Hope you enjoy it if for some reason you chose to use, or reference this! Oh it also saves folder, and volume between usages! Anyways, now goodbye!
