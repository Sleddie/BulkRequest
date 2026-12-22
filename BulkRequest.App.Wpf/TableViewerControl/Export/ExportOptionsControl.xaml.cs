using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf.TableView
{
    public partial class ExportOptionsControl : UserControl
    {
        public ExportOptionsControl()
        {
            InitializeComponent();
            Options = new();
            DataContext = this;
        }

        [Browsable(true)]
        [Category("Config")]
        public ExportOptions Options { get; set; }

        public void SetOptions(ExportOptions source, bool copy = true)
        {
            if (copy)
                Options.SetOptions(source);
            else
                Options = source;
        }

        [Description("Происходит после нажатия кнопки \"Применить\".")]
        public event RoutedEventHandler? AcceptButtonClick;

        private void OnAcceptButtonClick(object sender, RoutedEventArgs e) =>
            AcceptButtonClick?.Invoke(sender, e);

        private void OpenSaveFileDialogButton_Click(object sender, RoutedEventArgs e) =>
            Options.SetFilePath();

        private void AcceptButton_Click(object sender, RoutedEventArgs e)
        {
            OnAcceptButtonClick(this, e);
        }
    }
}
