using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace BulkRequest.App.Wpf
{
    public static class GeneralExtensions
    {
        extension(IDataObject data)
        {
            public bool IsText() =>
                data.GetDataPresent(DataFormats.UnicodeText)
                || data.GetDataPresent(DataFormats.Text);

            public bool IsFormattedText() =>
                data.GetDataPresent(DataFormats.Rtf);

            public bool IsHtml() =>
                data.GetDataPresent(DataFormats.Html);

            public bool IsFile() =>
                data.GetDataPresent(DataFormats.FileDrop);
        }

        extension(RichTextBox richTextBox)
        {
            public void InsertText(string text)
            {
                if (!richTextBox.Selection.IsEmpty)
                {
                    richTextBox.Selection.Text = "";
                }

                TextPointer caretPosition = richTextBox.CaretPosition;
                caretPosition.InsertTextInRun(text);

                if (caretPosition.LogicalDirection is LogicalDirection.Backward)
                {
                    richTextBox.CaretPosition = caretPosition.GetPositionAtOffset(
                        text.Length,
                        LogicalDirection.Forward) ?? caretPosition;
                }
            }
        }
    }
}
