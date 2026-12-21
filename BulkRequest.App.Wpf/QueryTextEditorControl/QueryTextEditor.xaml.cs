using BulkRequest.App.Wpf.Themes;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class QueryTextEditor : UserControl
    {
        public QueryTextEditor()
        {
            IsHandlersEnabled = false;
            InitializeComponent();
            DisableDefaultFormatCommands();
            CheckCurrentFilePath();
            CheckDefaultMarks();
            TextFormatApplyingInvoke();
            IsHandlersEnabled = true;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string Header
        {
            get => _queryTextLabel.Content.ToString() ?? "";
            set => _queryTextLabel.Content = value;
        }

        [Browsable(false)]
        [Category("Config")]
        public RichTextBox TextControl =>
            _queryTextRichTextBox;

        [Browsable(true)]
        [Category("Appearance")]
        public string SettingsHeader
        {
            get => _querySettingsLabel.Content.ToString() ?? "";
            set => _querySettingsLabel.Content = value;
        }

        private bool IsHandlersEnabled { get; set; }

        private void DisableDefaultFormatCommands()
        {
            IEnumerable<RoutedUICommand> formatCommands =
            [
                EditingCommands.AlignCenter,
                EditingCommands.AlignJustify,
                EditingCommands.AlignLeft,
                EditingCommands.AlignRight,
                EditingCommands.ToggleBullets,
                EditingCommands.ToggleNumbering,
                EditingCommands.ToggleBold,
                EditingCommands.ToggleItalic,
                EditingCommands.ToggleUnderline,
                EditingCommands.TabForward,
                EditingCommands.TabBackward,
                EditingCommands.IncreaseFontSize,
                EditingCommands.DecreaseFontSize,
                EditingCommands.IncreaseIndentation,
                EditingCommands.DecreaseIndentation,
                EditingCommands.ToggleSuperscript,
                EditingCommands.ToggleSubscript
            ];

            foreach (var command in formatCommands)
            {
                CommandBinding commandBinding = new(command);
                commandBinding.CanExecute += (s, e) => e.Handled = true;
                commandBinding.Executed += (s, e) => e.Handled = true;
                _queryTextRichTextBox.CommandBindings.Add(commandBinding);
            }
        }

        private void UpdateOverscrollPadding()
        {
            double textControlViewportHeight = TextControl.ViewportHeight;
            double textControlOverscrollPadding = textControlViewportHeight / 3;

            if (textControlOverscrollPadding < 0)
                return;

            TextControl.Document.PagePadding = new()
            {
                Top = textControlOverscrollPadding,
                Bottom = textControlOverscrollPadding
            };
        }

        private void ScrollToFirstLine()
        {
            TextControl.ScrollToVerticalOffset(TextControl.Document.PagePadding.Top);
        }

        private void QueryTextRichTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            ThemeManager.ThemeChanged += ThemeManager_ThemeChanged;

            if (!IsHandlersEnabled)
                return;

            UpdateOverscrollPadding();
            ScrollToFirstLine();
        }

        private void QueryTextRichTextBox_Unloaded(object sender, RoutedEventArgs e)
        {
            ThemeManager.ThemeChanged -= ThemeManager_ThemeChanged;
        }

        private void QueryTextRichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            IsSaved = IsCurrentFileNameEmpty && string.IsNullOrWhiteSpace(OriginalText);
            UpdateOverscrollPadding();
            TextFormatApplyingInvoke();
            OnTextChanged(sender, e);
        }

        private void QueryTextRichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            HighlightCurrentParagraph();
            OnTextSelectionChanged(sender, e);
        }

        private void QueryTextRichTextBox_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateOverscrollPadding();
        }

        private void QueryTextRichTextBox_TextPaste(object sender, ExecutedRoutedEventArgs e)
        {
            if (!IsHandlersEnabled
                || sender is not RichTextBox targetRichTextBox)
                return;

            if (!Clipboard.ContainsText())
                return;

            string text = Clipboard.GetText();
            targetRichTextBox.InsertText(text);
            e.Handled = true;
        }

        private void QueryTextRichTextBox_Undo(object sender, ExecutedRoutedEventArgs e)
        {
            if (!IsHandlersEnabled
                || sender is not RichTextBox targetRichTextBox)
                return;

            while (targetRichTextBox.CanUndo)
            {
                IsHandlersEnabled = false;
                string textBefore = OriginalText;
                targetRichTextBox.Undo();
                string textAfter = OriginalText;
                IsHandlersEnabled = true;

                if (textAfter != textBefore)
                    break;
            }

            e.Handled = true;
        }

        private void QueryTextRichTextBox_Redo(object sender, ExecutedRoutedEventArgs e)
        {
            if (!IsHandlersEnabled
                || sender is not RichTextBox targetRichTextBox)
                return;

            while (targetRichTextBox.CanRedo)
            {
                IsHandlersEnabled = false;
                string textBefore = OriginalText;
                targetRichTextBox.Redo();
                string textAfter = OriginalText;
                IsHandlersEnabled = true;

                if (textAfter != textBefore)
                    break;
            }

            e.Handled = true;
        }

        private void QueryTextRichTextBox_PreviewDragEnter(object sender, DragEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            bool isText = e.Data.IsText();
            bool isHtml = e.Data.IsHtml();
            bool isFile = e.Data.IsFile();

            if (!isText && !isFile)
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
                return;
            }

            if (isHtml || isFile)
            {
                e.Effects = DragDropEffects.Copy;
            }

            if (isFile)
            {
                _queryTextRichTextBox.Visibility = Visibility.Hidden;
                e.Handled = true;
            }
        }

        private void QueryTextRichTextBox_PreviewDrop(object sender, DragEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            bool isHtml = e.Data.IsHtml();
            bool isFile = e.Data.IsFile();

            e.Handled = isHtml || isFile;

            if (e.Handled)
            {
                e.Effects = DragDropEffects.Copy;
            }

            if (isFile)
            {
                _queryTextRichTextBox.Visibility = Visibility.Visible;

                if (e.Data.GetData(DataFormats.FileDrop) is not string[] files
                    || files.Length < 1
                    || string.IsNullOrWhiteSpace(files[0]))
                {
                    e.Effects = DragDropEffects.None;
                    return;
                }

                CurrentTextFilePath = files[0];
                OpenAndReadQuery();
            }
            else if (isHtml)
            {
                if (sender is not RichTextBox targetRichTextBox)
                {
                    return;
                }

                TextPointer insertPosition = targetRichTextBox.GetPositionFromPoint(e.GetPosition(targetRichTextBox), true);

                if (insertPosition is not null)
                {
                    targetRichTextBox.CaretPosition = insertPosition;
                }

                string insertingText = e.Data.GetData(DataFormats.UnicodeText) as string ?? "";
                targetRichTextBox.CaretPosition.InsertTextInRun(insertingText);
            }
        }

        private void Border_PreviewDragLeave(object sender, DragEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            _queryTextRichTextBox.Visibility = Visibility.Visible;
        }

        #region Menu

        private void CreateQueryTextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            ClearQueryText();
            OnCreateQueryTextClick(this, e);
        }

        private void OpenQueryTextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            OpenQueryFile();
            OnOpenQueryFileClick(this, e);
        }

        private void SaveQueryTextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SaveQueryFile(false);
            OnUpdateQueryFileClick(this, e);
        }

        private void SaveAsQueryTextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SaveQueryFile(true);
            OnSaveQueryNewFileClick(this, e);
        }

        private void SaveXmlQueryTextButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            string? fileName = PromptFileToSaveXaml();
            SaveQueryXaml(fileName);
        }

        #endregion

        private void ThemeManager_ThemeChanged(ThemeManager.ThemeChangedEventArgs obj)
        {
            if (!IsHandlersEnabled)
                return;

            HighlightCurrentParagraph();
            TextFormatApplyingInvoke();
        }
    }
}
