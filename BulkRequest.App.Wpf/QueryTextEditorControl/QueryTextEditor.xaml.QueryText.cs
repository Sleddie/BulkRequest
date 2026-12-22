using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace BulkRequest.App.Wpf
{
    public partial class QueryTextEditor
    {
        private static string ReplaceDateMarkRegexPatternInQuery(
            string text,
            string markRegexPattern,
            DateTime value)
        {
            StringBuilder preprocessedTextBuilder = new(text);

            foreach (Match match in Regex.Matches(text, markRegexPattern))
            {
                preprocessedTextBuilder.Remove(match.Index, match.Length);
                string valueString = GetDateValueByMatch(match, value);
                preprocessedTextBuilder.Insert(match.Index, valueString);
            }

            return preprocessedTextBuilder.ToString();
        }

        protected TextRange OriginalTextRange => new(
            TextControl.Document.ContentStart,
            TextControl.Document.ContentEnd);

        [Browsable(true)]
        [Category("Data")]
        public string OriginalText
        {
            get => OriginalTextRange.Text;
            set => OriginalTextRange.Text = value;
        }

        [Browsable(false)]
        [Category("Data")]
        public string SelectedOriginalText => TextControl.Selection.Text;

        public void ClearQueryText()
        {
            if (!CheckIfFileSaved())
                return;

            CurrentTextFilePath = null;
            OriginalText = "";
        }

        public string GetQueryText() => GetPreprocessedText(OriginalText);

        public string GetSelectedText() => GetPreprocessedText(SelectedOriginalText);

        public string GetPreprocessedText(string queryText)
        {
            string preprocessedText = queryText;
            preprocessedText = ReplaceDateMarkRegexPatternInQuery(
                preprocessedText,
                MonthMarkRegexPattern,
                CurrentDate);
            preprocessedText = ReplaceDateMarkRegexPatternInQuery(
                preprocessedText,
                YearMarkRegexPattern,
                CurrentDate);
            return preprocessedText;
        }

        [Description("Происходит после изменения текста.")]
        public event TextChangedEventHandler? TextChanged;

        [Description("Происходит после выделения текста или сброса выделения.")]
        public event RoutedEventHandler? TextSelectionChanged;

        private void OnTextChanged(object sender, TextChangedEventArgs e) =>
            TextChanged?.Invoke(sender, e);

        private void OnTextSelectionChanged(object sender, RoutedEventArgs e) =>
            TextSelectionChanged?.Invoke(sender, e);
    }
}
