using Plugin.Maui.Audio;
using System.Diagnostics;

namespace LioLerntLesen;

public partial class RonaldoPage : ContentPage
{
	private IAudioPlayer? player;
    private readonly Queue<string> playlist = new();

    public RonaldoPage()
	{
		InitializeComponent();
        _ = PlaySequence();
    }

    async Task PlaySequence()
    {
        try
        {
            playlist.Clear();
            playlist.Enqueue("suiii.mp3");
            playlist.Enqueue("suiii_song.mp3");

            await PlayNext();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error playing audio: {ex.Message}");
        }
    }

    async Task PlayNext()
    {
        if (playlist.Count == 0)
            return;

        var next = playlist.Dequeue();

        var stream = await FileSystem.OpenAppPackageFileAsync(next);
        player = AudioManager.Current.CreatePlayer(stream);
        player.Volume = 1.0;
        player.Play();

        player.PlaybackEnded += async (s, e) =>
        {
            await PlayNext();
        };
    }

    private void CleanupPlayer()
    {
        if (player != null)
        {
            try
            {
                player.Stop();
            }
            catch { /* egal */ }

            player.Dispose();
            player = null;
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CleanupPlayer();
    }
}