using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace BulkRequest.App.Wpf.Themes
{
    public static class ThemeManager
    {
        private static int _themeIndex = 0;
        private static readonly List<ResourceDictionary> _themes = LoadThemes();

        private static string UserThemesCatalogPath =>
            Path.Combine(App.AppSettingsCatalog, "Themes");

        public static ResourceDictionary Resources => Application.Current.Resources;
        public static Collection<ResourceDictionary> ResourcesDictionaries =>
            Resources.MergedDictionaries;

        public static ResourceDictionary CurrentTheme => Themes[_themeIndex];

        public static IReadOnlyList<ResourceDictionary> Themes => _themes;

        public static string GetUserThemesCatalogPath()
        {
            try
            {
                CreateUserThemesCatalogIfNotExists();
                return UserThemesCatalogPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При создании каталога пользовательских тем " +
                    $"приложения произошла ошибка:{Environment.NewLine}" +
                    $"{ex.Message}");
                return "";
            }
        }

        private static void CreateUserThemesCatalogIfNotExists()
        {
            if (!Directory.Exists(UserThemesCatalogPath))
            {
                Directory.CreateDirectory(UserThemesCatalogPath);
            }
        }

        public static void SwitchTheme()
        {
            if (!Themes.Any())
                return;

            int targetThemeIndex = GetNextIndex();
            ResourceDictionary targetTheme = Themes[targetThemeIndex];

            ThemeChangingEventArgs cancelArgs = new()
            {
                NewThemeUri = targetTheme.Source,
                PreviousThemeUri = CurrentTheme.Source
            };
            OnBeforeThemeChanged(cancelArgs);

            if (cancelArgs.Cancel)
                return;

            _themeIndex = targetThemeIndex;
            ApplyCurrentTheme();
        }

        private static int GetNextIndex() =>
            Themes.Count > 0
            ? _themeIndex >= Themes.Count - 1
                ? 0
                : _themeIndex + 1
            : 0;

        public static void SetThemeBySourcePath(string sourcePath)
        {
            if (!Themes.Any()
                || string.IsNullOrWhiteSpace(sourcePath))
                return;

            Uri targetThemeUri = new(sourcePath, UriKind.RelativeOrAbsolute);
            int targetThemeIndex = 0;
            ResourceDictionary targetTheme;

            do
            {
                targetTheme = Themes[targetThemeIndex];

                if (CompareByUri(targetTheme, targetThemeUri))
                    break;

                targetThemeIndex++;
            } while (targetThemeIndex < Themes.Count);

            ThemeChangingEventArgs cancelArgs = new()
            {
                NewThemeUri = targetTheme.Source,
                PreviousThemeUri = CurrentTheme.Source
            };
            OnBeforeThemeChanged(cancelArgs);

            if (cancelArgs.Cancel)
                return;

            _themeIndex = targetThemeIndex >= 0 && targetThemeIndex < Themes.Count
                ? targetThemeIndex
                : 0;

            ApplyCurrentTheme();
        }

        private static void ApplyCurrentTheme()
        {
            if (_themeIndex < 0 || _themeIndex >= _themes.Count)
                return;

            ClearThemes();
            ResourcesDictionaries.Add(CurrentTheme);
            OnThemeChanged(new() { NewThemeUri = CurrentTheme.Source });
        }

        private static void ClearThemes()
        {
            foreach (ResourceDictionary theme in Themes)
            {
                RemoveByUri(ResourcesDictionaries, theme.Source);
            }
        }

        private static void RemoveByUri(
            Collection<ResourceDictionary> resources,
            Uri uri)
        {
            for (int i = 0; i < resources.Count; i++)
            {
                ResourceDictionary resource = resources[i];

                if (CompareByUri(resource, uri))
                    resources.RemoveAt(i);
                else
                    RemoveByUri(resource.MergedDictionaries, uri);
            }
        }

        private static bool CompareByUri(ResourceDictionary resource, Uri uri) =>
            Uri.Compare(
                resource.Source,
                uri,
                UriComponents.AbsoluteUri,
                UriFormat.SafeUnescaped,
                StringComparison.OrdinalIgnoreCase) == 0;

        private static List<ResourceDictionary> LoadThemes()
        {
            List<ResourceDictionary> themes =
            [
                new() { Source = new("/Themes/LightTheme.xaml", UriKind.Relative) },
                new() { Source = new("/Themes/DarkTheme.xaml", UriKind.Relative) }
            ];
            return LoadUserThemes(themes);
        }

        private static List<ResourceDictionary> LoadUserThemes(List<ResourceDictionary> themes)
        {
            themes.AddRange(Directory.GetFiles(
                    GetUserThemesCatalogPath(),
                    "*Theme.xaml",
                    SearchOption.TopDirectoryOnly)
                .Select(name => new ResourceDictionary()
                {
                    Source = new(name, UriKind.Absolute)
                }));
            return themes;
        }

        public static event Action<ThemeChangingEventArgs>? BeforeThemeChanged;
        public static event Action<ThemeChangedEventArgs>? ThemeChanged;

        private static void OnBeforeThemeChanged(ThemeChangingEventArgs e) =>
            BeforeThemeChanged?.Invoke(e);

        private static void OnThemeChanged(ThemeChangedEventArgs e) =>
            ThemeChanged?.Invoke(e);

        public class ThemeChangedEventArgs : EventArgs
        {
            public required Uri NewThemeUri { get; init; }
        }

        public class ThemeChangingEventArgs : ThemeChangedEventArgs
        {
            public required Uri PreviousThemeUri { get; init; }
            public bool Cancel { get; set; }
        }
    }
}
