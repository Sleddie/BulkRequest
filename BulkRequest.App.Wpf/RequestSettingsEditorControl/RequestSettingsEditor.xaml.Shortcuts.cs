using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class RequestSettingsEditor : IShortcutsOwner
    {
        private ShortcutDictionary? _shortcuts;

        public ShortcutDictionary GetShortcuts() => _shortcuts ??= CreateShortcuts();

        private ShortcutDictionary CreateShortcuts()
        {
            ShortcutDictionary shortcuts =
            [
                GetGenerateQueriesShortcut(),
                GetLaunchShortcut(),
                GetCancelShortcut()
            ];
            return shortcuts;
        }

        private ShortcutInfo GetGenerateQueriesShortcut()
        {
            ShortcutInfo unionAllShortcut = new()
            {
                Name = "UnionAll",
                Description = "Создание UNION ALL запросов",
                Hotkey = new(Key.Q, ModifierKeys.Control)
            };
            unionAllShortcut.Invoked += GenerateQueriesShortcut_Invoked;
            return unionAllShortcut;
        }

        private ShortcutInfo GetLaunchShortcut()
        {
            ShortcutInfo launchShortcut = new()
            {
                Name = "Launch",
                Description = "Запуск выполнения",
                Hotkey = new(Key.R, ModifierKeys.Control)
            };
            launchShortcut.Invoked += LaunchShortcut_Invoked;
            return launchShortcut;
        }

        private ShortcutInfo GetCancelShortcut()
        {
            ShortcutInfo cancelShortcut = new()
            {
                Name = "Cancel",
                Description = "Прерывание выполнения",
                Hotkey = new(Key.R, ModifierKeys.Control | ModifierKeys.Shift)
            };
            cancelShortcut.Invoked += CancelShortcut_Invoked;
            return cancelShortcut;
        }

        private void GenerateQueriesShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultGenerateQueries();
        }

        private void LaunchShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultLaunch();
        }

        private void CancelShortcut_Invoked(object? sender, EventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultCancel();
        }
    }
}
