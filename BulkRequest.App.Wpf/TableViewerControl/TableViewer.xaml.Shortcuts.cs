using Defement.Shortcuts;

namespace BulkRequest.App.Wpf
{
    public partial class TableViewer : IShortcutsOwner
    {
        private ShortcutDictionary? _shortcuts;

        public ShortcutDictionary GetShortcuts() => _shortcuts ??= CreateShortcuts();

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts =
            [
                GetExportShortcut()
            ];
            return shortcuts;
        }

        private ShortcutInfo GetExportShortcut()
        {
            ShortcutInfo exportShortcut = new(
                "Export",
                "Экспорт результатов запроса",
                new(InputKey.E, InputModifierKey.Control));
            exportShortcut.Invoked += ExportShortcut_Invoked;
            return exportShortcut;
        }

        private void ExportShortcut_Invoked(object? sender, EventArgs e)
        {
            Export();
        }
    }
}
