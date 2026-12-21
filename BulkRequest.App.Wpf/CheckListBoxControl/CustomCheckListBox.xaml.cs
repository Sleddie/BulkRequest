using BulkRequest.App.Wpf.CheckListBoxControl;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
{
    public partial class CustomCheckListBox : UserControl
    {
        private IEnumerable? _itemsSource;
        private readonly ObservableCollection<CustomCheckListBoxItem> _items;

        public CustomCheckListBox()
        {
            IsHandlersEnabled = false;
            InitializeComponent();
            _items = new();
            _listBox.ItemsSource = _items;
            IsHandlersEnabled = true;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string CheckAllBoxLabel
        {
            get => _checkAllBoxLabel.Content.ToString() ?? "";
            set => _checkAllBoxLabel.Content = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        [Browsable(true)]
        [Category("Appearance")]
        public bool UseCheckBoxes
        {
            get => (bool)GetValue(UseCheckBoxesProperty);
            set
            {
                SetValue(UseCheckBoxesProperty, value);
                SetUseCheckBoxes();
            }
        }

        [Browsable(true)]
        [Category("Data")]
        public IEnumerable? ItemsSource
        {
            get => _itemsSource;
            set => UpdateItemsSource(value, false, false);
        }

        [Browsable(true)]
        [Category("Data")]
        public ReadOnlyCollection<CustomCheckListBoxItem> Items =>
            _items.AsReadOnly();

        [Browsable(true)]
        [Category("Data")]
        public bool? IsCheckedAll
        {
            get
            {
                if (UseCheckBoxes)
                {
                    return _checkAllBox.IsChecked;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (UseCheckBoxes)
                {
                    _checkAllBox.IsChecked = value;
                }
            }
        }

        [Browsable(false)]
        [Category("Data")]
        public object? SelectedItem =>
            (_listBox.SelectedItem as CustomCheckListBoxItem)?.SourceItem;

        [Browsable(false)]
        [Category("Data")]
        public IEnumerable<object>? SelectedItems
        {
            get
            {
                if (!UseCheckBoxes)
                {
                    return SelectedItem is null
                        ? null
                        : [SelectedItem];
                }

                return Items.Where(item => item.IsChecked)
                    .Select(item => item.SourceItem);
            }
        }

        private bool IsHandlersEnabled { get; set; }

        public void UpdateItemsSource(
            IEnumerable? newSource,
            bool defaultIsChecked,
            bool clear,
            SourceItemEquals<object>? equals = null)
        {
            _itemsSource = newSource;

            if (newSource is null)
            {
                ClearItems();
                return;
            }

            IEnumerable<object> objectsSource = newSource.Cast<object>();
            bool isEmpty = !objectsSource.Any();

            if (clear || isEmpty)
                ClearItems();

            if (isEmpty)
                return;

            if (clear)
            {
                foreach (object itemNewSource in objectsSource)
                {
                    AddItemFromSource(
                        itemNewSource,
                        defaultIsChecked: defaultIsChecked);
                }
            }
            else
            {
                equals ??= (s, t) => s?.ToString() == t?.ToString();
                int insertIndex = 0;

                foreach (object itemNewSource in objectsSource)
                {
                    var foundItem = _items
                        .FirstOrDefault(t => equals(itemNewSource, t.SourceItem));

                    if (foundItem is not null)
                    {
                        insertIndex = _items.IndexOf(foundItem) + 1;
                        continue;
                    }

                    foundItem = NewItemFromSource(
                        itemNewSource,
                        defaultIsChecked: defaultIsChecked);
                    _items.Insert(insertIndex, foundItem);
                    insertIndex++;
                }

                var itemsToRemove = _items.ExceptBy(
                    objectsSource,
                    t => t.SourceItem,
                    new CustomCheckListBoxItemComparer<object>(equals))
                    .ToList();

                if (itemsToRemove is not null && itemsToRemove.Count != 0)
                {
                    foreach (var itemToRemove in itemsToRemove)
                    {
                        _items.Remove(itemToRemove);
                    }
                }
            }

            SetUseCheckBoxes();
            SetCheckAllBoxState();
        }

        public void UpdateItemsSource(
            IEnumerable? newSource,
            bool defaultIsChecked = false) =>
            UpdateItemsSource(newSource, defaultIsChecked, false);

        public void SetNewItemsSource(
            IEnumerable? newSource,
            bool defaultIsChecked = false) =>
            UpdateItemsSource(newSource, defaultIsChecked, true);

        private void ClearItems() => _items.Clear();

        private CustomCheckListBoxItem NewItemFromSource(
            object sourceItem,
            bool defaultIsChecked = false)
        {
            CustomCheckListBoxItem listBoxItem = new(sourceItem);
            listBoxItem.CheckBox.Checked += ListBoxItem_CheckedChanged;
            listBoxItem.CheckBox.Unchecked += ListBoxItem_CheckedChanged;
            listBoxItem.IsChecked = defaultIsChecked;
            return listBoxItem;
        }

        private void AddItemFromSource(
            object sourceItem,
            bool defaultIsChecked = false) =>
            _items.Add(NewItemFromSource(
                sourceItem,
                defaultIsChecked: defaultIsChecked));

        private void SetUseCheckBoxes()
        {
            _checkAllBox.Visibility = UseCheckBoxes
                ? Visibility.Visible
                : Visibility.Collapsed;

            foreach (CustomCheckListBoxItem listBoxItem in Items)
            {
                listBoxItem.CheckBox.Visibility = UseCheckBoxes
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        private void CheckAllListBoxItems(bool? isChecked)
        {
            if (!IsHandlersEnabled
                || !UseCheckBoxes
                || isChecked is null)
            {
                return;
            }

            IsHandlersEnabled = false;

            foreach (CustomCheckListBoxItem listBoxItem in Items)
            {
                listBoxItem.IsChecked = isChecked.Value;
            }

            IsHandlersEnabled = true;
        }

        private void SetCheckAllBoxState()
        {
            if (!IsHandlersEnabled
                || !UseCheckBoxes)
            {
                return;
            }

            IsHandlersEnabled = false;

            int itemCount = Items.Count();
            int checkedCount = Items.Count(i => i.IsChecked);
            IsCheckedAll = checkedCount == 0
                ? false
                : checkedCount == itemCount
                    ? true
                    : null;

            IsHandlersEnabled = true;
        }

        [Description("Происходит после выделения элемента.")]
        public event SelectionChangedEventHandler? SelectedItemChanged;

        [Description("Происходит после изменения состояния флага у элемента.")]
        public event RoutedEventHandler? CheckedItemsChanged;

        private void OnSelectedItemChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
            {
                return;
            }

            SelectedItemChanged?.Invoke(sender, e);
        }

        private void OnCheckedItemsChanged(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
            {
                return;
            }

            CheckedItemsChanged?.Invoke(sender, e);
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnSelectedItemChanged(sender, e);
        }

        private void CheckAllBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            CheckAllListBoxItems(IsCheckedAll);
            OnCheckedItemsChanged(sender, e);
        }

        private void ListBoxItem_CheckedChanged(object sender, RoutedEventArgs e)
        {
            SetCheckAllBoxState();
            OnCheckedItemsChanged(sender, e);
        }
    }
}
