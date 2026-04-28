using Godot;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class MusicPlayer : AudioStreamPlayer
{
	private Dictionary<string, AudioStream> songs = new();
	private List<string> playlist = new();
	private int currentIndex = 0;
	private bool isTransitioning = false;
	
	[Signal]
	public delegate void SongChangedEventHandler(string songName);


	public override void _Ready()
	{
		// Load songs
		songs["Default"] = GD.Load<AudioStream>("res://assets/music/Vaniville_Town.mp3");
		songs["Chill"]   = GD.Load<AudioStream>("res://assets/music/Littleroot_Town.mp3");
		songs["Action"]   = GD.Load<AudioStream>("res://assets/music/Pewter_City.mp3");

		// Initialize playlist
		playlist.Add("Default");
		playlist.Add("Chill");
		playlist.Add("Action");

		// Auto-cycle songs
		Finished += OnSongFinished;

		// Play initial song
		PlaySong(playlist[currentIndex]);
	}

	public async void PlaySong(string songName)
	{
		if (isTransitioning || !songs.ContainsKey(songName)) return;
		if (Stream == songs[songName] && Playing) return;
		isTransitioning = true;

		// 🔻 SLOW FADE OUT
		var fadeOut = CreateTween();
		fadeOut.TweenProperty(this, "volume_db", -40, 1.0);
		await ToSignal(fadeOut, Tween.SignalName.Finished);

		// 🎵 SWITCH SONG
		Stream = songs[songName];
		Play();
		EmitSignal(SignalName.SongChanged, songName);

		// 🔺 FAST FADE IN
		var fadeIn = CreateTween();
		fadeIn.TweenProperty(this, "volume_db", 0, 0.25);

		await ToSignal(fadeIn, Tween.SignalName.Finished);
		isTransitioning = false;
	}

	public void NextSong()
	{
		currentIndex = (currentIndex + 1) % playlist.Count;
		PlaySong(playlist[currentIndex]);
	}

	private void OnSongFinished()
	{
		NextSong();
	}
}
