using BulkRequest.App.Wpf.Preferences;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;

namespace BulkRequest.App.Wpf
{
    public partial class App : Application
    {
        private static Assembly? AppAssembly =>
            Assembly.GetEntryAssembly();

        private static AssemblyName? AppAssemblyName =>
            AppAssembly?.GetName();

        public static string AppName =>
            AppAssemblyName?.Name ?? "BulkRequest.App.Wpf";
        
        public static string AppSettingsCatalog =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                AppName.Replace('.', Path.DirectorySeparatorChar));

        public static Version AppVersion =>
            AppAssemblyName?.Version ?? new(5, 0);

        public static string AppVersionInfo =>
            AppAssembly?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion?.Split('+')[0] ?? AppVersion.ToString();

        public static string AppCopyright =>
            AppAssembly?.GetCustomAttribute<AssemblyCopyrightAttribute>()?
            .Copyright ?? "";

        public static bool GetDynamicResource<TResource>(string resourceName, out TResource? resource)
        {
            if (Current.TryFindResource(resourceName) is TResource targetResource)
            {
                resource = targetResource;
                return true;
            }
            else
            {
                resource = default;
                return false;
            }
        }

        public static TResource GetStaticResource<TResource>(string resourceName)
            where TResource : class =>
            (TResource)Current.FindResource(resourceName);

        public static void WinkToElement(UIElement uiElement)
        {
            IInputElement? focusedElement = Keyboard.FocusedElement;
            uiElement.Focus();
            focusedElement?.Focus();
        }

        private static string GetAppShortHash()
        {
            if (AppAssembly is null)
                return "";

            string appFileFullName = AppAssembly.Location;
            using SHA256 sha256 = SHA256.Create();
            using FileStream appFileStream = File.OpenRead(appFileFullName);
            byte[] fullHashBytes = sha256.ComputeHash(appFileStream);
            return Convert.ToHexString(fullHashBytes)[..16];
        }

        private static string GetAppProcessId() =>
            $"{GetAppShortHash()}_v{AppVersion.ToString(2)}";

        private static string GetAppProcessMutexName() =>
            $"Local//BulkRequest.{GetAppProcessId()}";

        public App()
        {
            CultureInfo ruCulture = new("ru-RU");
            Thread.CurrentThread.CurrentCulture = ruCulture;
            Thread.CurrentThread.CurrentUICulture = ruCulture;
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(ruCulture.IetfLanguageTag)));
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            UserPreferencesManager.Load();

            if (e.Args.Length > 0)
            {
                UserPreferencesManager.UserSettings.LaunchArgs = new(e.Args);
            }

            MainWindow appWindow = new(UserPreferencesManager.UserSettings.LaunchArgs);
            appWindow.Show();
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            UserPreferencesManager.SaveAsync();
        }
    }
}
