using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LioLerntLesen.Base;
using LioLerntLesen.Helpers;
using LioLerntLesen.Interfaces;
using Plugin.Maui.Audio;
using System.Diagnostics;

namespace LioLerntLesen.ViewModels
{
    [QueryProperty(nameof(Letter), "letter")]
    [QueryProperty(nameof(Mode), "mode")]
    public partial class WordChallangeViewModel : BaseViewModel, IAsyncDisposable 
    {
        private IAudioPlayer? player;
        private readonly IReconizeWordService _speech;
        private readonly IShellNavigationService _nav;
        private readonly SemaphoreSlim _finalRecognitionSemaphore = new(1, 1);
        private readonly SemaphoreSlim _listenSemaphore = new(1, 1);
        private IReadOnlyList<string> _words = [];
        private int _currentIndex = 0;
        private int _attemptsLeft = 3;
        private int _correctCount = 0;
        private bool _isSentenceChallenge = false;
        private bool _disposed = false;

        [ObservableProperty]
        private bool showSuccessEmote;

        [ObservableProperty]
        private bool showFailEmote;

        [ObservableProperty] private string letter;
        [ObservableProperty] private string mode;

        [ObservableProperty]
        private string currentWord = string.Empty;

        [ObservableProperty]
        private string recognizedText = string.Empty;

        [ObservableProperty]
        private bool showFinalResults;

        [ObservableProperty]
        private bool isListening;

        [ObservableProperty] private int starCount;
        [ObservableProperty] private bool showCryEmote;
        [ObservableProperty] private bool showFacePalmEmote;
        [ObservableProperty] private bool showSplonkyEmote;
        [ObservableProperty] private bool showHandsUpEmote;
        [ObservableProperty]
        private DifficultyLevel selectedDifficulty = DifficultyLevel.Klasse1;

        partial void OnLetterChanged(string value) => LoadChallenge();
        partial void OnModeChanged(string value) => LoadChallenge();

        public WordChallangeViewModel()
        {
            _speech = IPlatformApplication.Current?.Services.GetService<IReconizeWordService>()!;
            _nav = IPlatformApplication.Current?.Services.GetService<IShellNavigationService>()!;

            _speech?.FinalResultReceived += OnFinalRecognized;
        }

        private void LoadChallenge()
        {
            if (string.IsNullOrEmpty(Letter) || string.IsNullOrEmpty(Mode))
                return;

            Debug.WriteLine($"Mode: {Mode}, Letter: {Letter}");
            if (Mode == "word")
            {
                StartWordChallenge(Letter);
            }
            else if (Mode == "sentence")
            {
                StartSentenceChallenge(Letter);
            }
        }

        private void StartWordChallenge(string letter)
        {
            _currentIndex = 0;
            _correctCount = 0;
            _attemptsLeft = 3;

            var options = new SentenceSelectionOptions
            {
                Difficulty = SelectedDifficulty
                // AdditionalExcludedSubstrings = new[] { "ä", "ö" }
            };

            _words = SimpleWordRepository.GetRandomWords(letter[0], 10, options);
            CurrentWord = _words[_currentIndex];
        }

        private void StartSentenceChallenge(string letter)
        {
            _isSentenceChallenge = true;

            _currentIndex = 0;
            _correctCount = 0;
            _attemptsLeft = 3;

            var options = new SentenceSelectionOptions
            {
                Difficulty = SelectedDifficulty
                // AdditionalExcludedSubstrings = new[] { "ä", "ö" }
            };

            _words = SimpleSentenceRepository.GetRandomSentences(letter[0], 10, options);
            CurrentWord = _words.Count > 0 ? _words[_currentIndex] : string.Empty;
        }

        [RelayCommand]
        private async Task StartListening()
        {
            if (IsListening)
            {
                await StopListening();
            }

            try
            {
                bool started = false;
                try
                {
                    started = await _speech.StartListeningAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"StartListeningAsync failed: {ex}");
                }

                IsListening = started;

                if (!started)
                {
                    Debug.WriteLine("StartListening: StartListeningAsync returned false or failed.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"StartListening unexpected error: {ex}");
                IsListening = false;
            }
        }

        [RelayCommand]
        private async Task StopListening()
        {
            await _listenSemaphore.WaitAsync();
            try
            {
                if (!IsListening)
                    return;

                try
                {
                    await _speech.StopListeningAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"StopListeningAsync failed: {ex}");
                }
                finally
                {
                    IsListening = false;
                }
            }
            finally
            {
                _listenSemaphore.Release();
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await _nav.GoBack();
        }

        private async void OnFinalRecognized(object? sender, string recognized)
        {
            await _finalRecognitionSemaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                try
                {
                    await HandleFinalReconized(recognized).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"HandleFinalReconized failed: {ex}");
                }
            }
            finally
            {
                _finalRecognitionSemaphore.Release();
            }
        }

        private async Task HandleFinalReconized(string recognized)
        {
            await StopListening();

            RecognizedText = recognized;

            bool correct = _isSentenceChallenge ? _speech.IsCorrectSentence(CurrentWord, recognized) : _speech.IsCorrectWord(CurrentWord, recognized);

            if (correct)
            {
                _correctCount++;
                ShowSuccess();
                await Task.Delay(1500);
                await NextWord();
            }
            else
            {
                _attemptsLeft--;
                ShowFail();
                await Task.Delay(1500);
                ShowFailEmote = false;

                if (_attemptsLeft <= 0)
                {
                    await Task.Delay(1500);
                    await NextWord();
                }
            }
        }

        private void ShowSuccess()
        {
            ShowSuccessEmote = true;
            ShowFailEmote = false;
        }

        private void ShowFail()
        {
            ShowFailEmote = true;
            ShowSuccessEmote = false;
        }

        private async Task NextWord()
        {
            ShowSuccessEmote = false;
            ShowFailEmote = false;

            _attemptsLeft = 3;
            _currentIndex++;

            if (_currentIndex >= _words.Count)
            {
                await FinishChallenge();
                return;
            }

            CurrentWord = _words[_currentIndex];
        }

        private async Task FinishChallenge()
        {
            await StopListening();
            int stars = CalculateStars(_correctCount, _words.Count);
            AlphabetOptionsManager.SaveStarCount(Letter[0], stars, isSentence: _isSentenceChallenge);
            switch (stars)
            {
                case 5:
                    ShowHandsUpEmote = true;
                    await PlaySUIIIIIIIIIIIII();
                    break;
                case 4:
                    ShowSplonkyEmote = true;
                    break;
                case 3:
                    ShowFacePalmEmote = true;
                    break;
                case 2:
                case 1:
                    ShowCryEmote = true;
                    break;
                default:
                    ShowCryEmote = true;
                    break;
            }
            StarCount = stars;
            ShowFinalResults = true;
        }

        private static int CalculateStars(int correct, int total)
        {
            double ratio = (double)correct / total;

            if (ratio >= 0.95) return 5;
            if (ratio >= 0.75) return 4;
            if (ratio >= 0.6) return 3;
            if (ratio >= 0.4) return 2;
            if (ratio >= 0.2) return 1;
            return 0;
        }

        private async Task PlaySUIIIIIIIIIIIII()
        {
            try
            {
                var stream = await FileSystem.OpenAppPackageFileAsync("suiii.mp3");
                player = AudioManager.Current.CreatePlayer(stream);
                player.Volume = 1.0;
                player.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error playing audio: {ex.Message}");
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            _disposed = true;

            try
            {
                if (_speech != null)
                    _speech.FinalResultReceived -= OnFinalRecognized;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error unsubscribing speech event: {ex}");
            }

            try
            {
                try
                {
                    await StopListening().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error stopping listening during dispose: {ex}");
                }
            }
            finally
            {
                try { _finalRecognitionSemaphore.Dispose(); } catch { }
                try { _listenSemaphore.Dispose(); } catch { }
                try 
                { 
                    player?.Stop();
                    player?.Dispose(); 
                    player = null;
                } catch { }
            }
        }
    }
}
