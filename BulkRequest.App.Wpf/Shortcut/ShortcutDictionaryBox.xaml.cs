using System.Windows.Controls;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Controls.Wpf.DialogControl.ShortcutDictionaryControl instead.")]
    public partial class ShortcutDictionaryBox : UserControl
    {
        public ShortcutDictionaryBox()
        {
            InitializeComponent();
        }

        public ShortcutDictionary? Dictionary
        {
            get;
            set
            {
                field = value;
                _shortcutDictionaryListView.ItemsSource = field?.Values;
            }
        }
    }
}