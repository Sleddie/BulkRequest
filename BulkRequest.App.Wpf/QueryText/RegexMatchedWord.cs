using System.Text.RegularExpressions;

namespace BulkRequest.App.Wpf.QueryText
{
    public record RegexMatchedWord(string Word, int Index)
    {
        public RegexMatchedWord(Match match)
            : this(match.Value, match.Index) { }

        public static RegexMatchedWord Default => new("", -1);
    }

    public static class MatchExtension
    {
        public static RegexMatchedWord GetWord(this Match match) =>
            new(match);
    }
}
