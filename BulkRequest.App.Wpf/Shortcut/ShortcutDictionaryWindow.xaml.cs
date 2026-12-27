using System.Windows;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    public partial class ShortcutDictionaryWindow : Window
    {
        public ShortcutDictionaryWindow(ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryBox.Dictionary = shortcuts;
        }
    }
}
