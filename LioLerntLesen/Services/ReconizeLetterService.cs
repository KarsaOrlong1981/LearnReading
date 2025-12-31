using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using System.Text.RegularExpressions;

namespace LioLerntLesen.Services
{
    public class ReconizeLetterService
    {
        private readonly SpeechRecognizer recognizer;

        public ReconizeLetterService(string key, string region)
        {
            var config = SpeechConfig.FromSubscription(key, region);
            config.SpeechRecognitionLanguage = "de-DE";

            var audio = AudioConfig.FromDefaultMicrophoneInput();
            recognizer = new SpeechRecognizer(config, audio);
        }

        public async Task StartAsync(Action<string> onFinal, Action<string> onIntermediate = null)
        {
            recognizer.Recognizing += (s, e) =>
            {
                onIntermediate?.Invoke(e.Result.Text);
            };

            recognizer.Recognized += (s, e) =>
            {
                if (e.Result.Reason == ResultReason.RecognizedSpeech)
                {
                    var normalized = NormalizeLetter(e.Result.Text);
                    onFinal?.Invoke(normalized);
                }
            };

            await recognizer.StartContinuousRecognitionAsync();
        }

        public async Task StopAsync()
        {
            await recognizer.StopContinuousRecognitionAsync();
        }

        // -----------------------------------------
        // KINDER-LAUT-NORMALISIERUNG
        // -----------------------------------------
        private string NormalizeLetter(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            input = input.ToLower().Trim();

            // Wiederholungen reduzieren: mmmm → m
            input = Regex.Replace(input, @"(.)\1+", "$1");

            // Fülllaute entfernen: emh → m, eemmm → m
            input = input.Replace("eh", "").Replace("e", "").Replace("h", "");

            // Typische Varianten für M
            if (input.Contains("m"))
                return "m";

            // Typische Varianten für N
            if (input.Contains("n"))
                return "n";

            // Weitere Buchstaben kannst du hier ergänzen
            return input;
        }
    }
}
