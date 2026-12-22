using System.ComponentModel;
using System.Windows;

namespace BulkRequest.App.Wpf.TableView
{
    public partial class ExportOptionsWindow : Window
    {
        public ExportOptionsWindow()
        {
            InitializeComponent();
        }

        public ExportOptionsWindow(ExportOptionsControl settingsControl, bool copySettings)
            : this(settingsControl.Options, copySettings) { }

        public ExportOptionsWindow(ExportOptions settings, bool copySettings)
            : this()
        {
            MaincControl.SetOptions(settings, copySettings);
        }

        [Browsable(false)]
        [Category("Config")]
        public ExportOptionsControl MaincControl => _optionsControl;

        [Browsable(false)]
        public bool? IsAccepted { get; private set; }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (MaincControl.Options.IsInitial)
                MaincControl.Options.SetFilePath();
        }

        private void Options_AcceptButtonClick(object sender, RoutedEventArgs e)
        {
            IsAccepted = true;
            Hide();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            IsAccepted = false;
            e.Cancel = true;
            Hide();
        }
    }
}
