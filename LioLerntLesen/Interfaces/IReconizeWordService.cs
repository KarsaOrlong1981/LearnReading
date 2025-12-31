
namespace LioLerntLesen.Interfaces
{
    public interface IReconizeWordService
    {
        event EventHandler<string> PartialResultReceived;
        event EventHandler<string> FinalResultReceived;

        Task<bool> StartListeningAsync(CancellationToken token = default);
        Task StopListeningAsync();

        bool IsCorrectLetter(string expected, string recognized);
        bool IsCorrectWord(string expected, string recognized);
        bool IsCorrectSentence(string expected, string recognized, double minMatchRatio = 0.9);
    }
}
