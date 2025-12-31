using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Media;
using LioLerntLesen.Helpers;
using LioLerntLesen.Interfaces;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace LioLerntLesen.Services
{
    public class ReconizeWordService : IReconizeWordService
    {
        private readonly ISpeechToText _speech = SpeechToText.Default;

        public event EventHandler<string>? PartialResultReceived;
        public event EventHandler<string>? FinalResultReceived;

        public async Task<bool> StartListeningAsync(CancellationToken token = default)
        {
            var granted = await _speech.RequestPermissions(token);

            if (!granted)
            {
                await Toast.Make("Mikrofon-Berechtigung fehlt").Show();
                return false;
            }

            _speech.RecognitionResultUpdated += OnPartial;
            _speech.RecognitionResultCompleted += OnFinal;

            await _speech.StartListenAsync(
                new SpeechToTextOptions
                {
                    Culture = new CultureInfo("de-DE"),
                    ShouldReportPartialResults = true
                },
                token
            );

            return true;
        }

        public async Task StopListeningAsync()
        {
            await _speech.StopListenAsync();

            _speech.RecognitionResultUpdated -= OnPartial;
            _speech.RecognitionResultCompleted -= OnFinal;
        }

        private void OnPartial(object? sender, SpeechToTextRecognitionResultUpdatedEventArgs e)
        {
            PartialResultReceived?.Invoke(this, e.RecognitionResult);
        }

        private void OnFinal(object? sender, SpeechToTextRecognitionResultCompletedEventArgs e)
        {
            if (e != null && e.RecognitionResult != null && !string.IsNullOrEmpty(e.RecognitionResult.Text))
                FinalResultReceived?.Invoke(this, e.RecognitionResult.Text);
        }

        public bool IsCorrectLetter(string expected, string recognized)
        {
            expected = expected.ToUpperInvariant();
            recognized = recognized.Trim().ToLowerInvariant();

            if (!LetterRecognitionMap.Variants.TryGetValue(expected, out var variants))
                return false;

            return variants.Any(v => v.Equals(recognized, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsCorrectWord(string expected, string recognized)
        {
            return expected.Trim().Equals(recognized.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public bool IsCorrectSentence(string expected, string recognized, double minMatchRatio = 0.9)
        {
            if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(recognized))
                return false;

            var normExpected = NormalizeText(expected);
            var normRecognized = NormalizeText(recognized);

            // exakte Gleichheit nach Normalisierung
            if (string.Equals(normExpected, normRecognized, StringComparison.OrdinalIgnoreCase))
                return true;

            // Wort-basierter Abgleich: wieviel der erwarteten Wörter kommen im erkannten Text vor?
            var expectedTokens = Tokenize(normExpected);
            var recognizedTokens = Tokenize(normRecognized);

            if (expectedTokens.Length == 0)
                return false;

            double ratio = GetWordMatchRatio(expectedTokens, recognizedTokens);
            return ratio >= Math.Clamp(minMatchRatio, 0.0, 1.0);
        }

        private static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Trim und Kleinschreibung
            string s = input.Trim().ToLowerInvariant();

            // Diakritika entfernen
            var normalized = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            s = sb.ToString().Normalize(NormalizationForm.FormC);

            // Interpunktion / Symbole entfernen (behalte Buchstaben, Zahlen und Whitespaces)
            var filtered = new StringBuilder(s.Length);
            foreach (var ch in s)
            {
                if (char.IsLetterOrDigit(ch) || char.IsWhiteSpace(ch))
                    filtered.Append(ch);
            }

            s = filtered.ToString();

            // Mehrfach-Spaces auf single
            s = Regex.Replace(s, @"\s+", " ").Trim();

            return s;
        }

        private static string[] Tokenize(string normalized)
        {
            if (string.IsNullOrEmpty(normalized))
                return Array.Empty<string>();

            return normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        private static double GetWordMatchRatio(string[] expectedTokens, string[] recognizedTokens)
        {
            if (expectedTokens.Length == 0)
                return 0.0;

            var recognizedSet = new HashSet<string>(recognizedTokens, StringComparer.OrdinalIgnoreCase);
            int matches = expectedTokens.Count(t => recognizedSet.Contains(t));
            return (double)matches / expectedTokens.Length;
        }
    }
}
