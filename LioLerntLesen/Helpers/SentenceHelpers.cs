
namespace LioLerntLesen.Helpers
{
    public sealed class SentenceSelectionOptions
    {
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Klasse1;
        /// <summary>
        /// Zusätzliche Substrings, die ausgeschlossen werden sollen (z. B. "ä", "ch").
        /// </summary>
        public IReadOnlyList<string> AdditionalExcludedSubstrings { get; set; } = Array.Empty<string>();
        /// <summary>
        /// Falls true und nach Filterung keine Sätze mehr übrig sind, wird auf die unveränderte Liste zurückgefallen.
        /// </summary>
        public bool UseFallbackIfFilteredEmpty { get; set; } = true;
    }

    internal static class SentenceFilterHelper
    {
        public static IReadOnlyList<string> GetDefaultExclusions(DifficultyLevel difficulty)
        {
            return difficulty switch
            {
                DifficultyLevel.Klasse1 => new[] { "ä", "ö", "ü", "ß", "ch", "sch", "sp", "st", "ph" },
                DifficultyLevel.Klasse2 => new[] { "ä", "ö", "ü", "ch", "sch" },
                DifficultyLevel.Klasse3 => new[] { "ä", "ö", "ü" },
                DifficultyLevel.Klasse4 => Array.Empty<string>(),
                _ => Array.Empty<string>()
            };
        }

        public static bool ContainsExcludedSubstring(string source, IReadOnlyCollection<string> excluded)
        {
            if (string.IsNullOrEmpty(source) || excluded == null || excluded.Count == 0)
                return false;

            var lower = source.ToLowerInvariant();

            foreach (var ex in excluded)
            {
                if (string.IsNullOrEmpty(ex))
                    continue;

                if (lower.IndexOf(ex.ToLowerInvariant(), StringComparison.Ordinal) >= 0)
                    return true;
            }

            return false;
        }
    }
}
