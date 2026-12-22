using System.Windows.Controls;
using System.Windows.Documents;

namespace BulkRequest.App.Wpf
{
    public class TextCollectionViewerTabItem : TabItem
    {
        public TextCollectionViewerTabItem()
        {
            TextControl = new() { IsReadOnly = true };
            Content = TextControl;
        }

        public required object HeaderContent
        {
            get => Header;
            set => Header = value;
        }

        public required string Text
        {
            get
            {
                TextRange TextRange = new(
                    TextControl.Document.ContentStart,
                    TextControl.Document.ContentEnd);
                return TextRange.Text;
            }
            init
            {
                _ = new TextRange(
                    TextControl.Document.ContentStart,
                    TextControl.Document.ContentEnd)
                {
                    Text = value
                };
            }
        }

        internal RichTextBox TextControl { get; private init; }
    }
}
