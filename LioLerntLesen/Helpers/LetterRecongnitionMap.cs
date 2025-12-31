
namespace LioLerntLesen.Helpers
{
    public static class LetterRecognitionMap
    {
        public static readonly Dictionary<string, string[]> Variants = new()
        {
            { "A", new[] { "a", "ah", "aa", "aah", "aaa", "aahh" } },

            { "B", new[] { "b", "beh", "be", "buh", "bä" } },

            { "C", new[] { "c", "ceh", "zeh", "ts", "tss", "z" } },

            { "D", new[] { "d", "deh", "dä", "duh" } },

            { "E", new[] { "e", "eh", "ee", "eee", "ehh" } },

            // ⭐ F – Kinder sagen oft "fff", "pfh", "fffff"
            { "F", new[] { "f", "eff", "fff", "ffff", "pf", "pfh", "pfhh", "ph", "phh" } },

            { "G", new[] { "g", "geh", "gä", "guh" } },

            { "H", new[] { "h", "ha", "haa", "hah", "hhh" } },

            { "I", new[] { "i", "ih", "ii", "iii", "ieh" } },

            { "J", new[] { "j", "jot", "yot" } },

            { "K", new[] { "k", "kah", "kaa", "krah", "kkk" } },

            { "L", new[] { "l", "ell", "lll"} },

            // ⭐ M – Kinder sagen oft "mmm", "mmmm", "mhm"
            { "M", new[] { "m", "emm", "mmm", "mmmm", "mhm", "mmh" } },

            // ⭐ N – ähnlich wie M
            { "N", new[] { "n", "enn", "nnn", "nnnn", "nh"} },

            { "O", new[] { "o", "oh", "oo", "ooo", "ohh" } },

            { "P", new[] { "p", "peh", "puh", "ppp" } },

            { "Q", new[] { "q", "kuh", "kuu", "kju" } },

            { "R", new[] { "r", "err", "rrr", "rrrr", "rrah" } },

            { "S", new[] { "s", "ess", "sss", "ssss", "z", "ß" } },

            { "T", new[] { "t", "teh", "tuh", "ttt" } },

            { "U", new[] { "u", "uh", "uuu", "uhh" } },

            { "V", new[] { "v", "fau", "vau", "fffau" } },

            { "W", new[] { "w", "weh", "weh", "wuh" } },

            { "X", new[] { "x", "iks", "ix", "ks" } },

            { "Y", new[] { "y", "ypsilon", "ü", "üpsilon" } },

            { "Z", new[] { "z", "zett", "ts", "tss", "zz", "zzz" } },
        };
    }
}
