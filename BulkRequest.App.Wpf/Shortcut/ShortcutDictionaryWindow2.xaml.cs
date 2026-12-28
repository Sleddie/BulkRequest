using System.Windows;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    public partial class ShortcutDictionaryWindow2 : Window
    {
        public ShortcutDictionaryWindow2(Defement.Shortcuts.ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryBox.Dictionary = shortcuts;
        }
    }
}
