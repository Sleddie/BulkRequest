using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BulkRequest.App.Wpf
{
    public partial class LogViewer : UserControl
    {
        public LogViewer()
        {
            InitializeComponent();
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string Header
        {
            get => _logLabel.Content.ToString() ?? "";
            set => _logLabel.Content = value;
        }

        private bool NewMessageAdded { get; set; }

        public void AppendText(string newMessage)
        {
            string logNewRecord = $"{DateTime.Now} - {newMessage}{Environment.NewLine}";
            Console.Write(logNewRecord);
            _logTextBox.AppendText(logNewRecord);
        }

        private void ScrollToEnd()
        {
            NewMessageAdded = false;

            Dispatcher.BeginInvoke(
                _logTextBox.ScrollToEnd,
                DispatcherPriority.Loaded);
        }

        private void LogTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            NewMessageAdded = true;

            if (IsVisible)
            {
                ScrollToEnd();
            }
        }

        private void LogTextBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible && NewMessageAdded)
            {
                ScrollToEnd();
            }
        }
    }
}
