using System.Windows.Controls;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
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
