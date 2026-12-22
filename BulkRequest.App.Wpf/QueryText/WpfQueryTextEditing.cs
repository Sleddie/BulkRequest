using BulkRequest.App.Base;
using System.Windows.Controls;
using System.Windows.Documents;

namespace BulkRequest.App.Wpf.QueryText
{
    public class WpfQueryTextEditing : QueryTextEditing
    {
        public WpfQueryTextEditing(QueryTextEditor control)
        {
            IsHandlersEnabled = false;
            Control = control;
            Control.TextControl.TextChanged += TextChanged;
            IsHandlersEnabled = true;
            CheckAllMarks();
        }

        public override string Text
        {
            get
            {
                return QueryTextRange.Text;
            }
            set
            {
                QueryTextRange.Text = value ?? "";
            }
        }
        private QueryTextEditor Control { get; set; }
        private FlowDocument TextDocument
        {
            get => Control.TextControl.Document;
        }
        private TextRange QueryTextRange
        {
            get
            {
                return new(
                    TextDocument.ContentStart,
                    TextDocument.ContentEnd);
            }
        }

        protected override void HighlightMarksInTextControl()
        {
            Control.Dispatcher
                .InvokeAsync(QueryTextRange.ClearAllProperties);
            //Control.Dispatcher
            //    .InvokeAsync(() =>
            //    TextDocument.HighlightWordsWithColour(Marks));
        }

        protected virtual void TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            CheckAllMarks();
        }
    }
}
