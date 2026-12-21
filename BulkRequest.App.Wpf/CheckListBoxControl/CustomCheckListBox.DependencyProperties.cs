using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
{
    public partial class CustomCheckListBox
    {
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register(
                nameof(Orientation),
                typeof(Orientation),
                typeof(CustomCheckListBox),
                new PropertyMetadata(Orientation.Horizontal));

        public static readonly DependencyProperty UseCheckBoxesProperty =
            DependencyProperty.Register(
                nameof(UseCheckBoxes),
                typeof(bool),
                typeof(CustomCheckListBox),
                new PropertyMetadata(false));
    }
}
