using Defement.Shortcuts;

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
            ShortcutInfo nextTabSwitchShortcut = new(
                "NextTabSwitch",
                "Переключение на следующую вкладку",
                new(InputKey.Tab, InputModifierKey.Control));
            nextTabSwitchShortcut.Invoked += (s, e) => TabSwitchShortcut_Invoked(true, s, e);

            ShortcutInfo previousTabSwitchShortcut = new(
                "PreviousTabSwitch",
                "Переключение на предыдущую вкладку",
                new(InputKey.Tab, InputModifierKey.Control | InputModifierKey.Shift));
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
                InputKey key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabSwitchbyIndexShortcut = new(
                    $"Tab{keyIndex}Switch",
                    $"Переключение на вкладку №{keyIndex}",
                    new(key, InputModifierKey.Control));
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
                InputKey key = IndexToDigitKey(keyIndex);
                ShortcutInfo tabOpenWindowByIndexShortcut = new(
                    $"Tab{keyIndex}OpenWindow",
                    $"Открытие вкладки №{keyIndex} в окне",
                    new(key, InputModifierKey.Control | InputModifierKey.Alt));
                tabOpenWindowByIndexShortcut.Invoked += (s, e) => TabOpenWindowShortcut_Invoked(tabIndex, s, e);
                tabOpenWindowByIndexShortcuts.Add(tabOpenWindowByIndexShortcut);
            }

            return tabOpenWindowByIndexShortcuts;
        }

        private int DigitKeyToIndex(InputKey digitKey)
        {
            if (digitKey < InputKey.D0 || digitKey > InputKey.D9)
                throw new NotSupportedException();

            int digitMod = digitKey - InputKey.D0;
            int index = digitMod > 0 ? digitMod : digitMod + 10;
            return index;
        }

        private InputKey IndexToDigitKey(int index)
        {
            if (index < 0 || index > 10)
                throw new NotSupportedException();

            if (index == 10)
                index = 0;

            InputKey digitKey = InputKey.D0 + index;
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
