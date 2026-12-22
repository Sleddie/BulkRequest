using System.Windows.Media;
using System.Text.RegularExpressions;

namespace BulkRequest.App.Wpf.QueryText
{
    public record HighlightRegexPattern(string Pattern, Color Color)
    {
        public RegexMatchedWord GetMatchIn(string sourceString)
        {
            return Regex.Match(sourceString, Pattern)
                .GetWord();
        }

        public RegexMatchedWord GetLastMatchIn(string sourceString)
        {
            IEnumerable<RegexMatchedWord> orderedWords = GetMatchesIn(sourceString)
                .OrderByDescending(w => w.Index);

            if (!orderedWords.Any())
            {
                return RegexMatchedWord.Default;
            }

            return orderedWords.First();
        }

        private IEnumerable<RegexMatchedWord> GetMatchesIn(string sourceString)
        {
            return Regex.Matches(sourceString, Pattern)
                .Select(m => m.GetWord());
        }
    }
}
