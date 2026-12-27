using Defement.Shortcuts;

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
            ShortcutInfo clearTextShortcut = new(
                "ClearText",
                "Очистить текст запроса",
                new(InputKey.N, InputModifierKey.Control));
            clearTextShortcut.Invoked += ClearTextShortcut_Invoked;
            return clearTextShortcut;
        }

        private ShortcutInfo GetOpenFileShortcut()
        {
            ShortcutInfo openFileShortcut = new(
                "OpenFile",
                "Открыть текст запроса",
                new(InputKey.O, InputModifierKey.Control));
            openFileShortcut.Invoked += OpenFileShortcut_Invoked;
            return openFileShortcut;
        }

        private ShortcutInfo GetSaveFileShortcut()
        {
            ShortcutInfo saveFileShortcut = new(
                "SaveFile",
                "Сохранить текст запроса",
                new(InputKey.S, InputModifierKey.Control));
            saveFileShortcut.Invoked += SaveFileShortcut_Invoked;
            return saveFileShortcut;
        }

        private ShortcutInfo GetSaveNewFileShortcut()
        {
            ShortcutInfo saveNewFileShortcut = new(
                "SaveNewFile",
                "Сохранить текст запроса в новый файл",
                new(InputKey.S, InputModifierKey.Control | InputModifierKey.Shift));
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
