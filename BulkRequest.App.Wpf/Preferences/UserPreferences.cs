using BulkRequest.App.Wpf.Themes;

namespace BulkRequest.App.Wpf.Preferences
{
    public class UserPreferences
    {
        public BulkRequestArgs LaunchArgs { get; set; } = new BulkRequestArgs();

        public string SelectedTheme
        {
            get => ThemeManager.CurrentTheme.Source.OriginalString;
            set => ThemeManager.SetThemeBySourcePath(value);
        }
    }
}
