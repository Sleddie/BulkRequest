using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public class AdvancedTabItem : TabItem
    {
        public AdvancedTabItem()
            : base()
        {
            IsHandlersEnabled = false;
            SetDefaultHandlers();
            //SetContextMenu();
            ResetFlags();
            ParentControl = Parent as AdvancedTabControl;
            IsHandlersEnabled = true;
        }

        [Browsable(false)]
        [Category("Config")]
        internal AdvancedTabControl? ParentControl { get; set; }

        [Browsable(true)]
        [Category("Appearance")]
        public string HeaderText
        {
            get
            {
                if (Header is ContentControl headerContent)
                    return headerContent.Content.ToString() ?? "";
                else if (Header is TextBlock headerTextBlock)
                    return headerTextBlock.Text.ToString();
                else if (Header is TextBox headerTextBoxHeader)
                    return headerTextBoxHeader.Text.ToString();
                else
                    return Header.ToString() ?? "";
            }
            set
            {
                Header = new Label() { Content = value };
            }
        }

        private bool IsHandlersEnabled { get; set; }
        private bool ToOpenWindow { get; set; }

        private void SetDefaultHandlers()
        {
            PreviewMouseLeftButtonDown += TabItem_PreviewMouseLeftButtonDown;
            MouseLeftButtonUp += TabItem_MouseLeftButtonUp;
            MouseEnter += TabItem_MouseEnter;
            PreviewMouseDown += TabItemOpenWindow_PreviewMouseDown;
            MouseUp += TabItem_MouseUp;
        }

        private void SetContextMenu()
        {
            MenuItem openWindowMenuItem = new()
            {
                Header = "Открыть в окне"
            };
            openWindowMenuItem.Click += TabItemOpenWindowItem_Click;

            ContextMenu = new();
            ContextMenu.Items.Add(openWindowMenuItem);
        }

        private void ResetFlags()
        {
            ToOpenWindow = false;
        }

        public void SetToOpenWindow()
        {
            if (ParentControl is null)
                return;

            foreach (AdvancedTabItem tab in ParentControl.Items)
            {
                tab.ToOpenWindow = tab == this;
            }
        }

        public void OpenWindow()
        {
            if (!ToOpenWindow)
                return;

            ToOpenWindow = false;

            if (ParentControl is null
                || !ParentControl.Items.Contains(this))
                return;

            IsHandlersEnabled = false;
            Window mainWindow = Window.GetWindow(ParentControl);
            Window moduleWindow = new()
            {
                Content = Content,
                Title = HeaderText,
                Owner = mainWindow,
                Tag = Tag
            };

            if (App.GetDynamicResource("DefaultWindowStyle", out Style? windowDefaultStyle))
                moduleWindow.Style = windowDefaultStyle;

            if (moduleWindow.Content is UserControl userControl
                && App.GetDynamicResource("UserControlWindowStyle", out Style? userControlWindowDefaultStyle))
                userControl.Style = userControlWindowDefaultStyle;

            moduleWindow.PreviewKeyDown += ModuleWindow_PreviewKeyDown;
            moduleWindow.KeyUp += ModuleWindow_KeyUp;
            moduleWindow.Closing += ModuleWindow_Closing;
            ParentControl.Items.Remove(this);
            moduleWindow.Show();
            IsHandlersEnabled = true;
        }

        private void MouseButtonAction(MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            switch (e.ChangedButton)
            {
                case MouseButton.Middle:
                    OpenWindow();
                    break;
            }
        }

        private void TabItemOpenWindowItem_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            if (sender is not MenuItem openWindowItem
                || openWindowItem.Parent is not ContextMenu tabItemContextMenu
                || tabItemContextMenu.PlacementTarget != this)
                return;

            SetToOpenWindow();
            OpenWindow();
        }

        private void TabItemOpenWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled
                || e.ChangedButton is not MouseButton.Middle)
                return;

            SetToOpenWindow();
        }

        private void TabItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (ParentControl is null)
                return;

            MouseButtonAction(e);
        }

        private void ModuleWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!IsHandlersEnabled
                || sender is not Window moduleWindow
                || moduleWindow.Owner is not MainWindow appMainWindow)
                return;

            e.Handled = appMainWindow.CheckShortcut(e.Key, Keyboard.Modifiers);
        }

        private void ModuleWindow_KeyUp(object sender, KeyEventArgs e)
        {
            if (!IsHandlersEnabled
                || sender is not Window moduleWindow
                || moduleWindow.Owner is not MainWindow appMainWindow)
                return;

            appMainWindow.InvokeCurrentShortcut();
        }

        private void ModuleWindow_Closing(object? sender, CancelEventArgs e)
        {
            if (!IsHandlersEnabled
                || ParentControl is null
                || sender is not Window moduleWindow)
                return;

            IsHandlersEnabled = false;
            AdvancedTabItem tab = new()
            {
                Content = moduleWindow.Content,
                HeaderText = moduleWindow.Title,
                Tag = moduleWindow.Tag
            };

            if (tab.Content is UserControl userControl
                && App.GetDynamicResource("UserControlStyle", out Style? userControlDefaultStyle))
                userControl.Style = userControlDefaultStyle;

            ParentControl.Items.Add(tab);
            tab.Focus();
            ParentControl.Focus();
            IsHandlersEnabled = true;
        }

        private void TabItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ParentControl is null)
                return;

            if (!IsHandlersEnabled)
            {
                ParentControl.HoldingTab = null;
                return;
            }

            if (!ParentControl.Items.Contains(this))
                return;

            ParentControl.HoldingTab = this;
            ParentControl.HoldingTab.Focus();
        }

        private void TabItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!IsHandlersEnabled
                || ParentControl is null
                || ParentControl.HoldingTab is null
                || !ParentControl.Items.Contains(this))
                return;

            ParentControl.HoldingTab = null;
        }

        private void TabItem_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsHandlersEnabled
                || ParentControl is null)
                return;

            if (e.LeftButton is MouseButtonState.Released)
            {
                ParentControl.HoldingTab = null;
            }

            if (ParentControl.HoldingTab is null
                || !ParentControl.Items.Contains(this))
                return;

            IsHandlersEnabled = false;
            TabItem holdingTab = ParentControl.HoldingTab;
            int newIndex = ParentControl.Items.IndexOf(this);
            ParentControl.Items.Remove(holdingTab);
            int tabCount = ParentControl.Items.Count;

            if (!ParentControl.Items.Contains(holdingTab))
            {
                if (newIndex >= 0
                    && newIndex < tabCount)
                {
                    ParentControl.Items.Insert(newIndex, holdingTab);
                }
                else if (newIndex >= tabCount)
                {
                    ParentControl.Items.Add(holdingTab);
                }
                else
                {
                    ParentControl.Items.Insert(0, holdingTab);
                }
            }

            holdingTab.Focus();
            ParentControl.Focus();
            IsHandlersEnabled = true;
        }
    }
}
