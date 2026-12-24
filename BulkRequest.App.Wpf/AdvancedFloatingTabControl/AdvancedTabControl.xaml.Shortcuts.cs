using System.Windows.Input;

namespace BulkRequest.App.Wpf.FloatingTab
{
    public partial class AdvancedTabControl : IShortcutsOwner
    {
        private ShortcutDictionary? _shortcuts;

        public ShortcutDictionary GetShortcuts() => _shortcuts ??= CreateShortcuts();

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts =
            [
                .. GetTabSwitchShortcut(),
                .. GetTabSwitchByIndexShortcuts(),
                .. GetTabOpenWindowByIndexShortcuts()
            ];
            return shortcuts;
        }

        private ShortcutDictionary GetTabSwitchShortcut()
        {
            ShortcutInfo nextTabSwitchShortcut = new()
            {
                Name = "NextTabSwitch",
                Description = "Переключение на следующую вкладку",
                Hotkey = new(Key.Tab, ModifierKeys.Control)
            };
            nextTabSwitchShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(true, s, e);

            ShortcutInfo previousTabSwitchShortcut = new()
            {
                Name = "PreviousTabSwitch",
                Description = "Переключение на предыдущую вкладку",
                Hotkey = new(Key.Tab, ModifierKeys.Control | ModifierKeys.Shift)
            };
            previousTabSwitchShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(false, s, e);

            ShortcutDictionary tabSwitchShortcuts =
            [
                nextTabSwitchShortcut,
                previousTabSwitchShortcut
            ];
            return tabSwitchShortcuts;
        }

        private ShortcutDictionary GetTabSwitchByIndexShortcuts()
        {
            ShortcutDictionary tabSwitchByIndexShortcuts = new();

            for (int keyIndex = 1; keyIndex <= 10; keyIndex++)
            {
                int tabIndex = keyIndex - 1;
                Key key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabSwitchbyIndexShortcut = new()
                {
                    Name = $"Tab{keyIndex}Switch",
                    Description = $"Переключение на вкладку №{keyIndex}",
                    Hotkey = new(key, ModifierKeys.Control)
                };
                tabSwitchbyIndexShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(tabIndex, s, e);
                tabSwitchByIndexShortcuts.Add(tabSwitchbyIndexShortcut);
            }

            return tabSwitchByIndexShortcuts;
        }

        private ShortcutDictionary GetTabOpenWindowByIndexShortcuts()
        {
            ShortcutDictionary tabOpenWindowByIndexShortcuts = new();

            for (int keyIndex = 1; keyIndex <= 10; keyIndex++)
            {
                int tabIndex = keyIndex - 1;
                Key key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabOpenWindowByIndexShortcut = new()
                {
                    Name = $"Tab{keyIndex}OpenWindow",
                    Description = $"Открытие вкладки №{keyIndex} в окне",
                    Hotkey = new(key, ModifierKeys.Control | ModifierKeys.Alt)
                };
                tabOpenWindowByIndexShortcut.Invoked += (s, e) => TabOpenWindowShortcut_Invoked(tabIndex, s, e);
                tabOpenWindowByIndexShortcuts.Add(tabOpenWindowByIndexShortcut);
            }

            return tabOpenWindowByIndexShortcuts;
        }

        private int DigitKeyToIndex(Key digitKey)
        {
            if (digitKey < Key.D0 || digitKey > Key.D9)
                throw new NotSupportedException();

            int digitMod = digitKey - Key.D0;
            int index = digitMod > 0 ? digitMod : digitMod + 10;
            return index;
        }

        private Key IndexToDigitKey(int index)
        {
            if (index < 0 || index > 10)
                throw new NotSupportedException();

            if (index == 10)
                index = 0;

            Key digitKey = Key.D0 + index;
            return digitKey;
        }

        private void TabSwitchShortcut_Invoked(bool toNext, object? sender, EventArgs e)
        {
            SwitchTab(toNext);
        }

        private void TabSwitchShortcut_Invoked(int tabIndex, object? sender, EventArgs e)
        {
            SwitchTab(tabIndex);
        }

        private void TabOpenWindowShortcut_Invoked(int tabIndex, object? sender, EventArgs e)
        {
            OpenTabInWindow(tabIndex);
        }
    }
}
