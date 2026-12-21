using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BulkRequest.App.Wpf.CheckListBoxControl
{
    public class CustomCheckListBoxItem<TSourceItem> : ListBoxItem
    {
        public CustomCheckListBoxItem(TSourceItem sourceItem)
        {
            SourceItem = sourceItem;

            Item.Orientation = Orientation.Horizontal;

            CheckBox.VerticalContentAlignment = VerticalAlignment.Center;
            Item.Children.Add(CheckBox);

            Label.Padding = new(2, 0, 4, 0);
            Label.VerticalContentAlignment = VerticalAlignment.Center;
            Label.Content = SourceItem;
            Item.Children.Add(Label);

            Content = Item;
            MouseLeftButtonUp += Item_PreviewMouseLeftButtonUp;
        }

        public TSourceItem SourceItem { get; init; }
        public bool IsChecked
        {
            get => CheckBox.IsChecked ??= true;
            set => CheckBox.IsChecked = value;
        }
        internal StackPanel Item { get; private init; } = new();
        internal CheckBox CheckBox { get; private init; } = new();
        internal Label Label { get; private init; } = new();

        private void Item_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (e.Handled)
                return;

            IsChecked = !IsChecked;
            e.Handled = true;
        }
    }

    public class CustomCheckListBoxItem(object sourceItem)
        : CustomCheckListBoxItem<object>(sourceItem) { }

    public delegate bool SourceItemEquals<TSourceItem>(TSourceItem first, TSourceItem second);

    public class CustomCheckListBoxItemComparer<TSourceItem>(SourceItemEquals<TSourceItem> equals) : IEqualityComparer<TSourceItem>
    {
        private SourceItemEquals<TSourceItem> _equals = equals;

        public bool Equals(TSourceItem? x, TSourceItem? y) =>
            x is not null && y is not null
            ? _equals(x, y)
            : x is null && y is null;

        public int GetHashCode([DisallowNull] TSourceItem obj) => obj.GetHashCode();
    }
}
