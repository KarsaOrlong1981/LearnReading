using LioLerntLesen.Models;

namespace LioLerntLesen.Helpers
{
    public static class AlphabetOptionsManager
    {
        public static List<Options> CreateSentenceOptions()
        {
            var list = new List<Options>();

            for (char c = 'A'; c <= 'Z'; c++)
            {
                string key = $"StarCount_{c}";
                int starCount = Preferences.Get(key, 0);

                list.Add(new Options
                {
                    Option = c.ToString(),
                    StarCount = starCount
                });
            }

            return list;
        }

        public static List<Options> CreateWordOptions()
        {
            var list = new List<Options>();

            for (char c = 'A'; c <= 'Z'; c++)
            {
                string key = $"StarCountWord_{c}";
                int starCount = Preferences.Get(key, 0);

                list.Add(new Options
                {
                    Option = c.ToString(),
                    StarCount = starCount
                });
            }

            return list;
        }

        public static void SaveStarCount(char letter, int starCount, bool isSentence = true)
        {
            string key = isSentence ? $"StarCount_{letter}" : $"StarCountWord_{letter}";
            Preferences.Set(key, starCount);
        }
    }
}
