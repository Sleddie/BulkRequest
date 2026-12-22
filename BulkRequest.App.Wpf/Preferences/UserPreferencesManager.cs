using System.IO;
using System.Text.Json;

namespace BulkRequest.App.Wpf.Preferences
{
    public static class UserPreferencesManager
    {
        private const string UserSettingsFileName = "preferences.json";

        private static string PreferencesCatalogPath => App.AppSettingsCatalog;
        private static string PreferencesFilePath =>
            Path.Combine(PreferencesCatalogPath, UserSettingsFileName);

        private static JsonSerializerOptions SettingsSerializerOptions { get; } =
            new() { WriteIndented = true };

        public static bool IsInitial { get; private set; } = true;

        public static UserPreferences UserSettings { get; private set; } = new();

        public static string GetPreferencesCatalogPath()
        {
            try
            {
                CreatePreferencesCatalogIfNotExists();
                return PreferencesCatalogPath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При создании каталога пользовательских настроек " +
                    $"приложения произошла ошибка:{Environment.NewLine}" +
                    $"{ex.Message}");
                return "";
            }
        }

        public static void Load() => UserSettings = LoadUserPreferences();

        public static async Task LoadAsync(CancellationToken cancellationToken = default) =>
            UserSettings = await LoadUserPreferencesAsync(cancellationToken);

        public static async void SaveAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                GetPreferencesCatalogPath();
                await using FileStream userPreferencesFileStream =
                    File.Create(PreferencesFilePath);
                await JsonSerializer.SerializeAsync(
                    userPreferencesFileStream,
                    UserSettings,
                    SettingsSerializerOptions,
                    cancellationToken);
                IsInitial = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При сохранении пользовательских настроек " +
                    $"произошла ошибка:{Environment.NewLine}" +
                    $"{ex.Message}");
            }
        }

        private static void CreatePreferencesCatalogIfNotExists()
        {
            if (!Directory.Exists(PreferencesCatalogPath))
            {
                Directory.CreateDirectory(PreferencesCatalogPath);
            }
        }

        private static UserPreferences LoadUserPreferences()
        {
            try
            {
                GetPreferencesCatalogPath();
                string preferencesFilePath = PreferencesFilePath;

                if (!File.Exists(preferencesFilePath))
                    return new();

                string userPreferencesJson = File.ReadAllText(PreferencesFilePath);
                UserPreferences? loadedPreferences =
                    JsonSerializer.Deserialize<UserPreferences>(userPreferencesJson);
                IsInitial = loadedPreferences is null;
                return loadedPreferences ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При загрузке пользовательских настроек " +
                    $"произошла ошибка:{Environment.NewLine}" +
                    $"{ex.Message}");
                return new();
            }
        }

        private static async Task<UserPreferences> LoadUserPreferencesAsync(CancellationToken cancellationToken)
        {
            try
            {
                GetPreferencesCatalogPath();
                string preferencesFilePath = PreferencesFilePath;

                if (!File.Exists(preferencesFilePath))
                    return new();

                await using FileStream userPreferencesFileStream =
                    File.OpenRead(PreferencesFilePath);
                UserPreferences? loadedPreferences =
                    await JsonSerializer.DeserializeAsync<UserPreferences>(
                        userPreferencesFileStream,
                        SettingsSerializerOptions,
                        cancellationToken);
                IsInitial = loadedPreferences is null;
                return loadedPreferences ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При загрузке пользовательских настроек " +
                    $"произошла ошибка:{Environment.NewLine}" +
                    $"{ex.Message}");
                return new();
            }
        }
    }
}
