using System.Windows;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Controls.Wpf.DialogWindow.ShortcutDictionaryWindow instead.")]
    public partial class ShortcutDictionaryWindow : Window
    {
        public ShortcutDictionaryWindow(ShortcutDictionary shortcuts)
        {
            InitializeComponent();
            _shortcutDictionaryBox.Dictionary = shortcuts;
        }
    }
}