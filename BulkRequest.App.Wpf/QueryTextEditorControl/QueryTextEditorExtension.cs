using BulkRequest.AppDefaultImplementation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace BulkRequest.App.Wpf.QueryTextEditorControl
{
    public static class QueryTextEditorExtension
    {
        extension(TextPointer runEnd)
        {
            public void HighlightMarkWithColour(
            string mark,
            Brush highlightColor)
            {
                if (string.IsNullOrWhiteSpace(mark))
                {
                    return;
                }

                while (runEnd is not null)
                {
                    if (runEnd.GetPointerContext(LogicalDirection.Backward) is not TextPointerContext.Text)
                    {
                        runEnd = runEnd.GetNextContextPosition(LogicalDirection.Backward);
                        continue;
                    }

                    string runText = runEnd.GetTextInRun(LogicalDirection.Backward);
                    int highlightIndex = runText.LastIndexOf(mark);

                    if (highlightIndex < 0
                        || highlightIndex >= runText.Length)
                    {
                        runEnd = runEnd.GetNextContextPosition(LogicalDirection.Backward);
                        continue;
                    }

                    runEnd = runEnd.GetPositionAtOffset(
                        -(runText.Length - highlightIndex),
                        LogicalDirection.Forward);
                    TextPointer highlightRangeEnd = runEnd.GetPositionAtOffset(
                        mark.Length,
                        LogicalDirection.Forward);
                    TextRange highlightRange = new(
                        runEnd,
                        highlightRangeEnd);
                    highlightRange.ApplyPropertyValue(
                        TextBlock.BackgroundProperty,
                        highlightColor);
                }
            }

            public void HighlightPatternWithColour(
                HighlightRegexPattern pattern)
            {
                if (string.IsNullOrWhiteSpace(pattern.Pattern))
                {
                    return;
                }

                while (runEnd is not null)
                {
                    if (runEnd.GetPointerContext(LogicalDirection.Backward) is not TextPointerContext.Text)
                    {
                        runEnd = runEnd.GetNextContextPosition(LogicalDirection.Backward);
                        continue;
                    }

                    string runText = runEnd.GetTextInRun(LogicalDirection.Backward);
                    RegexMatchedWord matchedWord = pattern.GetLastMatchIn(runText);
                    int highlightIndex = matchedWord.Index;

                    if (highlightIndex < 0
                        || highlightIndex >= runText.Length)
                    {
                        runEnd = runEnd.GetNextContextPosition(LogicalDirection.Backward);
                        continue;
                    }

                    runEnd = runEnd.GetPositionAtOffset(
                        -(runText.Length - highlightIndex),
                        LogicalDirection.Forward);
                    TextPointer highlightRangeEnd = runEnd.GetPositionAtOffset(
                        matchedWord.Word.Length,
                        LogicalDirection.Forward);
                    TextRange highlightRange = new(
                        runEnd,
                        highlightRangeEnd);
                    highlightRange.ApplyPropertyValue(
                        TextBlock.BackgroundProperty,
                        new SolidColorBrush(pattern.Color));
                }
            }
        }

        extension(FlowDocument document)
        {
            public void HighlightMarksWithColour(
            params HighlightWord[] marks)
            {
                if (marks.Length == 0)
                {
                    return;
                }

                for (int i = 0; i < marks.Length; i++)
                {
                    HighlightWord markToHighlight = marks[i];
                    TextPointer runEnd = document.ContentEnd
                        .GetInsertionPosition(LogicalDirection.Backward);
                    runEnd.HighlightMarkWithColour(
                        markToHighlight.Word,
                        new SolidColorBrush(markToHighlight.Color));
                }
            }

            public void HighlightPatternsWithColour(
                params HighlightRegexPattern[] patterns)
            {
                if (patterns.Length == 0)
                {
                    return;
                }

                for (int i = 0; i < patterns.Length; i++)
                {
                    TextPointer runEnd = document.ContentEnd
                        .GetInsertionPosition(LogicalDirection.Backward);
                    HighlightRegexPattern pattern = patterns[i];
                    runEnd.HighlightPatternWithColour(
                        pattern);
                }
            }
        }

    }
}
