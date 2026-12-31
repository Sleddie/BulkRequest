using System.Windows;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Controls.Wpf.DialogWindow.ShortcutDictionaryWindow instead.")]
    public partial class ShortcutDictionaryWindow2 : Window
    {
        public ShortcutDictionaryWindow2(Defement.Shortcuts.ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryBox.Dictionary = shortcuts;
        }
    }
}