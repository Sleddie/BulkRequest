using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class App
    {
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not Window window)
                return;

            switch (e.Key)
            {
                case Key.Escape:
                    if (window.Owner is null)
                        return;

                    window.Close();
                    break;
            }
        }

        private void RichTextBox_PreviewKeyDown(object sender, KeyEventArgs e) =>
            RichTextBoxFix.RichTextBox_PreviewKeyDown(sender, e);

        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e) =>
            RichTextBoxFix.RichTextBox_TextChanged(sender, e);

        private void RichTextBox_ScrollChanged(
            object sender,
            ScrollChangedEventArgs e) =>
            RichTextBoxFix.RichTextBox_ScrollChanged(sender, e);

        private void RichTextBox_PreviewDrop(object sender, DragEventArgs e) =>
            RichTextBoxFix.RichTextBox_PreviewDrop(sender, e);
    }
}
