using Defement.Shortcuts;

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
            ShortcutInfo unionAllShortcut = new(
                "UnionAll",
                "Создание UNION ALL запросов",
                new(InputKey.Q, InputModifierKey.Control));
            unionAllShortcut.Invoked += GenerateQueriesShortcut_Invoked;
            return unionAllShortcut;
        }

        private ShortcutInfo GetLaunchShortcut()
        {
            ShortcutInfo launchShortcut = new(
                "Launch",
                "Запуск выполнения",
                new(InputKey.R, InputModifierKey.Control));
            launchShortcut.Invoked += LaunchShortcut_Invoked;
            return launchShortcut;
        }

        private ShortcutInfo GetCancelShortcut()
        {
            ShortcutInfo cancelShortcut = new(
                "Cancel",
                "Прерывание выполнения",
                new(InputKey.R, InputModifierKey.Control | InputModifierKey.Shift));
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
