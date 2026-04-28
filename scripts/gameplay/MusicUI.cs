using Godot;

public partial class MusicUI : Panel
{
	[Export]
	public NodePath MusicPlayerPath = "../../AudioStreamPlayer";
	
	private MusicPlayer musicPlayer;
	private Label nowPlayingLabel;
	private Control controlsContainer;
	private Button minimizeButton;
	private bool isMinimized = false;

	public override void _Ready()
	{
		musicPlayer = GetNode<MusicPlayer>(MusicPlayerPath);
		nowPlayingLabel = GetNode<Label>("MarginContainer/VBoxContainer/Header/NowPlaying");
		controlsContainer = GetNode<Control>("MarginContainer/VBoxContainer/Controls");
		minimizeButton = GetNode<Button>("MarginContainer/VBoxContainer/Header/MinimizeButton");

		// Connect buttons
		GetNode<Button>("MarginContainer/VBoxContainer/Controls/Default").Pressed += () => musicPlayer.PlaySong("Default");
		GetNode<Button>("MarginContainer/VBoxContainer/Controls/Chill").Pressed += () => musicPlayer.PlaySong("Chill");
		GetNode<Button>("MarginContainer/VBoxContainer/Controls/Action").Pressed += () => musicPlayer.PlaySong("Action");

		// Minimize logic
		minimizeButton.Pressed += ToggleMinimize;

		// Update label on song change
		musicPlayer.SongChanged += (songName) => {
			nowPlayingLabel.Text = $"Now Playing: {songName}";
		};
	}

	private void ToggleMinimize()
	{
		isMinimized = !isMinimized;
		controlsContainer.Visible = !isMinimized;
		minimizeButton.Text = isMinimized ? "+" : "-";
		
		// Adjust panel height
		CustomMinimumSize = isMinimized ? new Vector2(300, 60) : new Vector2(300, 200);
		Size = CustomMinimumSize;
	}
}
