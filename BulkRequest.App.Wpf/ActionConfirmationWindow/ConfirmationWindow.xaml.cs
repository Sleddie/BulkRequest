using System.ComponentModel;
using System.Windows;

namespace BulkRequest.App.Wpf.Confirm
{
    [Obsolete("Use Defement.Controls.Wpf.DialogWindow.ConfirmationWindow instead.")]
    public partial class ConfirmationWindow : Window
    {
        public ConfirmationWindow()
        {
            InitializeComponent();
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string Caption
        {
            get => _captionTextBlock.Text;
            set => _captionTextBlock.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public required string Question
        {
            get => _questionTextBlock.Text;
            set => _questionTextBlock.Text = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string YesButton
        {
            get => _yesButton.Content.ToString() ?? "";
            set => _yesButton.Content = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string NoButton
        {
            get => _noButton.Content.ToString() ?? "";
            set => _noButton.Content = value;
        }

        [Browsable(true)]
        [Category("Config")]
        public bool WithCancelButton
        {
            get => _cancelButtonColumn.Width.Value > 0;
            set => _cancelButtonColumn.Width = new(value ? 1 : 0, GridUnitType.Star);
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string CancelButton
        {
            get => _cancelButton.Content.ToString() ?? "";
            set => _cancelButton.Content = value;
        }

        [Browsable(false)]
        [Category("Data")]
        [DefaultValue(ConfirmationStatus.Cancel)]
        public ConfirmationStatus Result { get; private set; }

        private void CloseWithResult(ConfirmationStatus resultStatus)
        {
            Result = resultStatus;
            DialogResult = resultStatus switch
            {
                ConfirmationStatus.No => false,
                ConfirmationStatus.Yes => true,
                _ => null
            };
            Close();
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.Yes);
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.No);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithResult(ConfirmationStatus.Cancel);
        }
    }
}