using System.Windows.Controls;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    public partial class ShortcutDictionaryBox2 : UserControl
    {
        public ShortcutDictionaryBox2()
        {
            InitializeComponent();
        }

        public Defement.Shortcuts.ShortcutDictionary? Dictionary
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
