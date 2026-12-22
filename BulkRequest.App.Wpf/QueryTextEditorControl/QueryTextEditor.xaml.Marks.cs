using BulkRequest.Command;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace BulkRequest.App.Wpf
{
    public partial class QueryTextEditor
    {
        private const string MonthMarkChar = "m";
        private const char MonthFormatChar = 'M';
        private const string YearMarkChar = "y";
        private const char YearFormatChar = 'y';
        private const string MarkGroup = "mark";
        private const string FormatGroup = "format";

        private static string GetFormattedMark(string markNoFormat) =>
            string.IsNullOrWhiteSpace(markNoFormat)
            ? ""
            : $"[{markNoFormat}]";

        private static int GetDateValue(DateTime value, string markChar) =>
            markChar switch
            {
                MonthMarkChar => value.Month,
                YearMarkChar => value.Year,
                _ => throw new ArgumentException($"Неизвестная метка: {markChar}")
            };

        private static char GetRequiredFormatChar(string markChar) =>
            markChar switch
            {
                MonthMarkChar => MonthFormatChar,
                YearMarkChar => YearFormatChar,
                _ => throw new ArgumentException($"Неизвестная метка: {markChar}")
            };

        private static string GetFormatRegexPattern(string markChar)
        {
            char formatChar = GetRequiredFormatChar(markChar);
            return markChar switch
            {
                MonthMarkChar => $"(?<{FormatGroup}>{formatChar}{{1,4}})",
                YearMarkChar => $"(?<{FormatGroup}>{formatChar}{{1,5}})",
                _ => throw new ArgumentException($"Неизвестная метка: {markChar}")
            };
        }

        private static string GetMarkRegexPattern(string markChar) =>
            $@"\[(?<{MarkGroup}>{markChar})(?::{GetFormatRegexPattern(markChar)})?\]";

        private static string GetDateValueByMatch(Match markFromText, DateTime value)
        {
            string mark = markFromText.Groups[MarkGroup].Value;
            Group? format = markFromText.Groups[FormatGroup];

            if (format is null || !format.Success)
            {
                return GetDateValue(value, mark).ToString();
            }

            //char requiredFormatChar = GetRequiredFormatChar(mark);
            string formatRegexPattern = GetFormatRegexPattern(mark);
            string formatString = format.Value;
            StringBuilder resultValueBuilder = new(formatString);
            MatchCollection subInputs =
                Regex.Matches(formatString, formatRegexPattern);

            foreach (Match subInput in subInputs)
            {
                resultValueBuilder.Remove(subInput.Index, subInput.Length);
                resultValueBuilder.Insert(
                    subInput.Index,
                    value.ToString(subInput.Value));
            }

            return resultValueBuilder.ToString();
        }

        [Browsable(false)]
        [Category("Appearance")]
        public string DatabaseMark => QueryBuilder.DatabaseMark;

        [Browsable(false)]
        [Category("Appearance")]
        public string SchemaMark => QueryBuilder.SchemaMark;

        [Browsable(false)]
        [Category("Appearance")]
        public string KernelMark => QueryBuilder.KernelMark;

        [Browsable(true)]
        [Category("Data")]
        public DateTime CurrentDate
        {
            get
            {
                if (_currentDatePicker.SelectedDate.HasValue)
                {
                    return _currentDatePicker.SelectedDate.Value;
                }

                DateTime today = DateTime.Today;
                _currentDatePicker.SelectedDate = today;
                return today;
            }
            set => _currentDatePicker.SelectedDate = value;
        }

        [Browsable(false)]
        [Category("Appearance")]
        public string MonthMark => GetFormattedMark(MonthMarkNoFormat);

        private string MonthMarkNoFormat => MonthMarkChar;

        private string MonthMarkRegexPattern => GetMarkRegexPattern(MonthMarkChar);

        [Browsable(false)]
        [Category("Appearance")]
        public string YearMark => GetFormattedMark(YearMarkNoFormat);

        private string YearMarkNoFormat => YearMarkChar;

        private string YearMarkRegexPattern => GetMarkRegexPattern(YearMarkChar);

        private void CheckDefaultMarks()
        {
            _databaseMarkTextBox.Text = DatabaseMark;
            _localBankMarkTextBox.Text = SchemaMark;
            _centralBankMarkTextBox.Text = KernelMark;
            _currentDatePicker.SelectedDate = DateTime.Today;
            _monthMarkTextBox.Text = MonthMark;
            _yearMarkTextBox.Text = YearMark;
        }
    }
}
