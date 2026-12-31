using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf.FloatingTab
{
    [Obsolete("Use Defement.Controls.Wpf.AdvancedControl.AdvancedTabControl instead.")]
    public partial class AdvancedTabControl : TabControl
    {
        [Browsable(false)]
        internal TabItem? HoldingTab { get; set; }

        public bool SwitchTab(bool next)
        {
            int tabsCount = Items.Count;

            if (SelectedIndex < 0)
            {
                if (tabsCount > 0)
                    SelectedIndex = 0;

                return false;
            }

            if (next)
            {
                if (SelectedIndex < tabsCount - 1)
                    SelectedIndex++;
                else
                    SelectedIndex = 0;
            }
            else
            {
                if (SelectedIndex > 0)
                    SelectedIndex--;
                else
                    SelectedIndex = tabsCount - 1;
            }

            return true;
        }

        public bool SwitchTab(int index)
        {
            if (index >= Items.Count)
                return false;

            SelectedIndex = index;
            return true;
        }

        public bool OpenTabInWindow(int index)
        {
            if (!SwitchTab(index))
                return false;

            if (SelectedItem is not AdvancedTabItem tabItem)
                return false;

            tabItem.SetToOpenWindow();
            tabItem.OpenWindow();
            return true;
        }

        protected override DependencyObject GetContainerForItemOverride()
            => new AdvancedTabItem() { ParentControl = this };

        protected override bool IsItemItsOwnContainerOverride(object item)
            => item is AdvancedTabItem;

        protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
        {
            try
            {
                base.OnItemsChanged(e);
            }
            catch (Exception) { }

            foreach (AdvancedTabItem tab in Items)
            {
                tab.ParentControl = this;
            }
        }
    }
}