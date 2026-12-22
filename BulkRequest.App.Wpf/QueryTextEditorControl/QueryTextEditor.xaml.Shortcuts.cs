using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class QueryTextEditor : IShortcutsOwner
    {
        private ShortcutDictionary? _shortcuts;

        public ShortcutDictionary GetShortcuts() => _shortcuts ??= CreateShortcuts();

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts =
            [
                GetClearTextShortcut(),
                GetOpenFileShortcut(),
                GetSaveFileShortcut(),
                GetSaveNewFileShortcut()
            ];
            return shortcuts;
        }

        private ShortcutInfo GetClearTextShortcut()
        {
            ShortcutInfo clearTextShortcut = new()
            {
                Name = "ClearText",
                Description = "Очистить текст запроса",
                Hotkey = new(Key.N, ModifierKeys.Control)
            };
            clearTextShortcut.Invoked += ClearTextShortcut_Invoked;
            return clearTextShortcut;
        }

        private ShortcutInfo GetOpenFileShortcut()
        {
            ShortcutInfo openFileShortcut = new()
            {
                Name = "OpenFile",
                Description = "Открыть текст запроса",
                Hotkey = new(Key.O, ModifierKeys.Control)
            };
            openFileShortcut.Invoked += OpenFileShortcut_Invoked;
            return openFileShortcut;
        }

        private ShortcutInfo GetSaveFileShortcut()
        {
            ShortcutInfo saveFileShortcut = new()
            {
                Name = "SaveFile",
                Description = "Сохранить текст запроса",
                Hotkey = new(Key.S, ModifierKeys.Control)
            };
            saveFileShortcut.Invoked += SaveFileShortcut_Invoked;
            return saveFileShortcut;
        }

        private ShortcutInfo GetSaveNewFileShortcut()
        {
            ShortcutInfo saveNewFileShortcut = new()
            {
                Name = "SaveNewFile",
                Description = "Сохранить текст запроса в новый файл",
                Hotkey = new(Key.S, ModifierKeys.Control | ModifierKeys.Shift)
            };
            saveNewFileShortcut.Invoked += SaveNewFileShortcut_Invoked;
            return saveNewFileShortcut;
        }

        private void ClearTextShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            ClearQueryText();
        }

        private void OpenFileShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            OpenQueryFile();
        }

        private void SaveFileShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SaveQueryFile(false);
        }

        private void SaveNewFileShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SaveQueryFile(true);
        }
    }
}
