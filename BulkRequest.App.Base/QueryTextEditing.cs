using BulkRequest.Command;
using Defement.FilesAndDirectories;
using System.Diagnostics;

namespace BulkRequest.App.Base
{
    public abstract class QueryTextEditing : IQueryTextEditing
    {
        private const int UIDelay = 400;

        public abstract string Text { get; set; }
        public string SchemaMark => QueryBuilder.SchemaMark;
        public string KernelMark => QueryBuilder.KernelMark;
        public string MonthMark => "[m]";
        public string YearMark => "[y]";
        protected long StopwatchStart { get; set; }
        protected bool IsHandlersEnabled { get; set; }
        protected virtual string? CurrentTextFileName { get; set; }

        protected virtual void OpenAndReadTextFile() =>
            Text = FileExplore.OpenAndReadText(CurrentTextFileName);

        protected virtual void CheckAllMarks()
        {
            StopwatchStart = Stopwatch.GetTimestamp();
            HightlightAllMarksAsync();
        }

        protected virtual async Task HightlightAllMarksAsync()
        {
            await Task.Delay(UIDelay + 100);
            double realDelay = Stopwatch.GetElapsedTime(StopwatchStart)
                .TotalMilliseconds;

            if (!IsHandlersEnabled
                || realDelay < UIDelay)
            {
                return;
            }

            IsHandlersEnabled = false;
            HighlightMarksInTextControl();
            IsHandlersEnabled = true;
        }

        protected abstract void HighlightMarksInTextControl();
    }

    public interface IQueryTextEditing
    {
        string Text { get; set; }
        string KernelMark { get; }
        string SchemaMark { get; }
        string MonthMark { get; }
        string YearMark { get; }
    }
}
