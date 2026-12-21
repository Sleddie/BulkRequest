using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BulkRequest.App.Wpf
{
    public static class RichTextBoxFix
    {
        public static void RichTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is not RichTextBox richTextBox)
                return;

            switch (e.Key)
            {
                case Key.Tab:
                    if (richTextBox.AcceptsTab)
                    {
                        e.Handled = true;
                        richTextBox.InsertText("\t");
                    }
                    break;
            }
        }

        public static void RichTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (sender is not RichTextBox richTextBox)
                return;

            if (richTextBox.IsKeyboardFocusWithin
                || !richTextBox.IsInactiveSelectionHighlightEnabled)
                return;

            richTextBox.CaretPosition = richTextBox.CaretPosition;
            App.WinkToElement(richTextBox);
        }

        public static void RichTextBox_ScrollChanged(
            object sender,
            ScrollChangedEventArgs e)
        {
            if (sender is not RichTextBox richTextBox)
                return;

            if (richTextBox.IsKeyboardFocusWithin
                || !richTextBox.IsInactiveSelectionHighlightEnabled)
                return;

            if (e.HorizontalChange == 0
                && e.VerticalChange == 0)
                return;

            App.WinkToElement(richTextBox);
        }

        public static void RichTextBox_PreviewDrop(object sender, DragEventArgs e)
        {
            if (sender is not RichTextBox richTextBox)
                return;

            richTextBox.Dispatcher.BeginInvoke(
                richTextBox.Document.Blocks.ClearForegroundIfTransparent,
                DispatcherPriority.Background);
        }

        extension(BlockCollection blockCollection)
        {
            public void ClearForegroundIfTransparent()
            {
                foreach (Block block in blockCollection)
                {
                    block.ClearForegroundIfTransparent();

                    if (block is Paragraph paragraph)
                    {
                        paragraph.Inlines.ClearForegroundIfTransparent();
                    }
                }
            }
        }

        extension(InlineCollection inlineCollection)
        {
            public void ClearForegroundIfTransparent()
            {
                foreach (Inline inline in inlineCollection)
                {
                    inline.ClearForegroundIfTransparent();

                    if (inline is Span span)
                    {
                        span.Inlines.ClearForegroundIfTransparent();
                    }
                }
            }
        }

        extension(TextElement textElement)
        {
            public void ClearValueIf(DependencyProperty property, Predicate<TextElement> condition)
            {
                if (condition(textElement))
                    textElement.ClearValue(property);
            }

            public void ClearBackgroundIf(Predicate<TextElement> condition) =>
                textElement.ClearValueIf(TextElement.BackgroundProperty, condition);

            public void ClearForegroundIf(Predicate<TextElement> condition) =>
                textElement.ClearValueIf(TextElement.ForegroundProperty, condition);

            public void ClearForegroundIfTransparent() =>
                textElement.ClearForegroundIf(t =>
                    t.Foreground is SolidColorBrush brush && brush.Color.A == 0);
        }
    }
}
