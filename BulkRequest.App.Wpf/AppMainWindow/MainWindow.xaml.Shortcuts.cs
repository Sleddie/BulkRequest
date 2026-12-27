using Defement.Shortcuts;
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
            if (!InputKeyShortcut.TryCreate(
                key.ToInputKey(),
                modifiers.ToInputModifierKey(),
                out InputKeyShortcut? hotkey)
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
            ShortcutInfo helpShortcut = new(
                "Help",
                "Справка",
                new(InputKey.F1, InputModifierKey.None));
            helpShortcut.Invoked += HelpShortcut_Invoked;
            return helpShortcut;
        }

        private ShortcutInfo GetSwitchThemeShortcut()
        {
            ShortcutInfo switchThemeShortcut = new(
                "SwitchTheme",
                "Переключение цветовой темы",
                new(InputKey.OemTilde, InputModifierKey.Control));
            switchThemeShortcut.Invoked += SwitchThemeShortcut_Invoked; ;
            return switchThemeShortcut;
        }

        private ShortcutInfo GetClose1Shortcut()
        {
            ShortcutInfo closeShortcut = new(
                "Close",
                "Закрытие приложения",
                new(InputKey.W, InputModifierKey.Control));
            closeShortcut.Invoked += Close1Shortcut_Invoked;
            return closeShortcut;
        }

        private ShortcutInfo GetClose2Shortcut()
        {
            ShortcutInfo appCloseShortcut = new(
                "Close0",
                "Закрытие приложения",
                new(InputKey.F4, InputModifierKey.Alt));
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
