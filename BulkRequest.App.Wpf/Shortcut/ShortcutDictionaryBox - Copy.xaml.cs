using Defement.Shortcuts;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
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
