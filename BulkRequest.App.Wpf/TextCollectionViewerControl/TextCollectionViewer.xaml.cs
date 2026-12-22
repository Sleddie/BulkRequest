using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BulkRequest.App.Wpf
{
    public partial class TextCollectionViewer : UserControl
    {
        public TextCollectionViewer()
        {
            InitializeComponent();
        }

        [Browsable(false)]
        [Category("Data")]
        public IEnumerable<string>? Texts =>
            _textCollectionTabControl.Items
            .OfType<TextCollectionViewerTabItem>()
            .Select(x => x.Text);

        public void ClearTexts()
        {
            ClearValue(BackgroundProperty);
            _textCollectionTabControl.Items.Clear();
        }

        public void ClearTextsAsync() =>
            _textCollectionTabControl.Dispatcher.InvokeAsync(ClearTexts);

        public void AddNewText(string? anotherText, object? header = null)
        {
            if (string.IsNullOrWhiteSpace(anotherText))
                return;

            _textCollectionTabControl.Items.Add(new TextCollectionViewerTabItem()
            {
                HeaderContent = header ?? $"Вкладка №{_textCollectionTabControl.Items.Count + 1}",
                Text = anotherText
            });

            if (Application.Current.TryFindResource("BackgroundBrush") is Brush backgroundBrush)
                _textCollectionTabControl.Background = backgroundBrush;

            _textCollectionTabControl.SelectedIndex = 0;
        }

        public void AddNewTextAsync(string? anotherText, object? header = null)
        {
            if (string.IsNullOrWhiteSpace(anotherText))
                return;

            _textCollectionTabControl.Dispatcher.InvokeAsync(() =>
                AddNewText(anotherText, header));
        }

        public void SetTexts(IEnumerable<string> texts)
        {
            ClearTexts();

            foreach (string text in texts)
            {
                AddNewText(text);
            }
        }

        public void SetTextsAsync(IEnumerable<string> texts)
        {
            ClearTextsAsync();

            foreach (string text in texts)
            {
                AddNewTextAsync(text);
            }
        }
    }
}
