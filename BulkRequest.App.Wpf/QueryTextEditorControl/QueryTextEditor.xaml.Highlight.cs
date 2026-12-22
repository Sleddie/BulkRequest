using BulkRequest.App.Wpf.QueryText;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Documents;
using System.Windows.Media;

namespace BulkRequest.App.Wpf
{
    partial class QueryTextEditor
    {
        public const int UIDelay = 400;

        private static ReadOnlyDictionary<string, Color> HighlightColors =
            LoadHighlightColors();

        private static ReadOnlyDictionary<string, Color> LoadHighlightColors()
        {
            Dictionary<string, Color> colors = [];

            if (App.GetDynamicResource("DatabaseMarkColor", out Color? databaseMarkColor)
                && databaseMarkColor.HasValue)
            {
                colors.Add(nameof(DatabaseMark), databaseMarkColor.Value);
            }

            if (App.GetDynamicResource("KernelSchemaMarkColor", out Color? kernelSchemaMarkColor)
                && kernelSchemaMarkColor.HasValue)
            {
                colors.Add(nameof(KernelMark), kernelSchemaMarkColor.Value);
            }

            if (App.GetDynamicResource("LocalSchemaMarkColor", out Color? localSchemaMarkColor)
                && localSchemaMarkColor.HasValue)
            {
                colors.Add(nameof(SchemaMark), localSchemaMarkColor.Value);
            }

            if (App.GetDynamicResource("YearMarkColor", out Color? yearMarkColor)
                && yearMarkColor.HasValue)
            {
                colors.Add(nameof(YearMark), yearMarkColor.Value);
            }

            if (App.GetDynamicResource("MonthMarkColor", out Color? monthMarkColor)
                && monthMarkColor.HasValue)
            {
                colors.Add(nameof(MonthMark), monthMarkColor.Value);
            }

            return new(colors);
        }

        private static void ReloadHighlightColors() =>
            HighlightColors = LoadHighlightColors();

        private static Color GetHighlightColor(string key)
        {
            if (HighlightColors.TryGetValue(key, out Color targetColor))
                return targetColor;
            else
                return Colors.Transparent;
        }

        private long StopWatchStart { get; set; }

        private void HighlightCurrentParagraph()
        {
            IsHandlersEnabled = false;
            Paragraph? currentParagraph = TextControl.CaretPosition.Paragraph;

            foreach (Block block in TextControl.Document.Blocks)
            {
                if (block is not Paragraph paragraph)
                    continue;

                paragraph.ClearBackgroundIf(t => t.Background is not null);
            }

            if (currentParagraph is not null)
            {
                if (App.GetDynamicResource(
                    "HighlightBackgroundBrush",
                    out SolidColorBrush? highlightBrush)
                    && highlightBrush is not null)
                {
                    currentParagraph.Background = highlightBrush;
                }
            }

            IsHandlersEnabled = true;
        }

        private void HighlightAllMarks()
        {
            ReloadHighlightColors();
            TextControl.Document.HighlightMarksWithColour(
                    new HighlightWord(DatabaseMark, GetHighlightColor(nameof(DatabaseMark))),
                    new HighlightWord(KernelMark, GetHighlightColor(nameof(KernelMark))),
                    new HighlightWord(SchemaMark, GetHighlightColor(nameof(SchemaMark))));
            TextControl.Document.HighlightPatternsWithColour(
                    new HighlightRegexPattern(
                        YearMarkRegexPattern,
                        GetHighlightColor(nameof(YearMark))),
                    new HighlightRegexPattern(
                        MonthMarkRegexPattern,
                        GetHighlightColor(nameof(MonthMark))));
        }

        private void ApplyTextFormat()
        {
            using IDisposable changeBlock = TextControl.DeclareChangeBlock();
            OriginalTextRange.ClearAllProperties();
            /// HighlightSyntax();
            HighlightAllMarks();
        }

        private async Task ApplyTextFormatAsync()
        {
            StopWatchStart = Stopwatch.GetTimestamp();
            await Task.Delay(UIDelay + 100);
            double realDelay = Stopwatch.GetElapsedTime(StopWatchStart).TotalMilliseconds;

            if (!IsHandlersEnabled
                || realDelay < UIDelay)
            {
                return;
            }

            IsHandlersEnabled = false;
            await TextControl.Dispatcher.InvokeAsync(ApplyTextFormat);
            IsHandlersEnabled = true;
        }

        private void TextFormatApplyingInvoke() =>
            _ = ApplyTextFormatAsync();
    }
}
