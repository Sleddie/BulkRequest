using Defement.Shortcuts;
using System.Windows;

namespace BulkRequest.App.Wpf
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
