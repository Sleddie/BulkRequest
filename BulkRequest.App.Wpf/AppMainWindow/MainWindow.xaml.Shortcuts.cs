using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class MainWindow : IShortcutsOwner
    {
        private ShortcutDictionary? _shortcuts;

        public ShortcutInfo? CurrentShortcut { get; private set; }

        public ShortcutDictionary GetShortcuts()
        {
            ShortcutDictionary appShortcuts =
            [
                .. _requestSettingsEditor.GetShortcuts(),
                .. _queryTextEditor.GetShortcuts(),
                .. _tableViewer.GetShortcuts(),
                //.. _mainTabControl.GetShortcuts(),
                .. _shortcuts ??= CreateShortcuts()
            ];

            return appShortcuts;
        }

        public bool CheckShortcut(Key key, ModifierKeys modifiers)
        {
            if (!ShortcutInfo.TryCreateHotkey(
                key,
                modifiers,
                out KeyGesture? hotkey)
                || hotkey is null)
                return false;

            bool shortcutFound = GetShortcuts().TryGetValue(hotkey, out ShortcutInfo? shortcutInfo);
            CurrentShortcut = shortcutInfo;
            return shortcutFound;
        }

        public void InvokeCurrentShortcut()
        {
            if (CurrentShortcut is null)
                return;

            CurrentShortcut.Invoke();
            CurrentShortcut = null;
        }

        public void InvokeOnHotkey(Key key, ModifierKeys modifiers)
        {
            if (!CheckShortcut(key, modifiers))
                return;

            InvokeCurrentShortcut();
        }

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts =
            [
                GetHelpShortcut(),
                GetSwitchThemeShortcut(),
                GetClose1Shortcut(),
                GetClose2Shortcut()
            ];
            return shortcuts;
        }

        private ShortcutInfo GetHelpShortcut()
        {
            ShortcutInfo helpShortcut = new()
            {
                Name = "Help",
                Description = "Справка",
                Hotkey = new(Key.F1)
            };
            helpShortcut.Invoked += HelpShortcut_Invoked;
            return helpShortcut;
        }

        private ShortcutInfo GetSwitchThemeShortcut()
        {
            ShortcutInfo switchThemeShortcut = new()
            {
                Name = "SwitchTheme",
                Description = "Переключение цветовой темы",
                Hotkey = new(Key.OemTilde, ModifierKeys.Control)
            };
            switchThemeShortcut.Invoked += SwitchThemeShortcut_Invoked; ;
            return switchThemeShortcut;
        }

        private ShortcutInfo GetClose1Shortcut()
        {
            ShortcutInfo closeShortcut = new()
            {
                Name = "Close",
                Description = "Закрытие приложения",
                Hotkey = new(Key.W, ModifierKeys.Control)
            };
            closeShortcut.Invoked += Close1Shortcut_Invoked;
            return closeShortcut;
        }

        private ShortcutInfo GetClose2Shortcut()
        {
            ShortcutInfo appCloseShortcut = new()
            {
                Name = "Close0",
                Description = "Закрытие приложения",
                Hotkey = new(Key.F4, ModifierKeys.Alt)
            };
            return appCloseShortcut;
        }

        private void HelpShortcut_Invoked(object? sender, EventArgs e) =>
            OpenHelpWindow();

        private void SwitchThemeShortcut_Invoked(object? sender, EventArgs e) =>
            SwitchTheme();

        private void Close1Shortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            Close();
        }
    }
}
