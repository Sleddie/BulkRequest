using System.Windows.Controls;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Controls.Wpf.DialogControl.ShortcutDictionaryControl instead.")]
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