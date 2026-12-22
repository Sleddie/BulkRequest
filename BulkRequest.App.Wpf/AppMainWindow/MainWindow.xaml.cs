using BulkRequest.App.Wpf.Preferences;
using BulkRequest.App.Wpf.TableView;
using BulkRequest.App.Wpf.TextCollectionView;
using BulkRequest.App.Wpf.Themes;
using Defement.Controls.Wpf.DialogWindow;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly QueryCollectionUnit _queryUnit;
        private readonly TableViewerUnit _resultUnit;

        public MainWindow(BulkRequestArgs? args = null)
        {
            IsHandlersEnabled = false;
            InitializeComponent();

            Title += $" {App.AppVersionInfo}";

            _queryUnit = new()
            {
                OutputControl = _generatedQueriesCollectionViewer
            };
            _queryUnit.MessageChanged += ResultUnit_MessageChanged;

            _resultUnit = new()
            {
                OutputControl = _tableViewer
            };
            _resultUnit.MessageChanged += ResultUnit_MessageChanged;

            _requestSettingsEditor.QueryTextControl = _queryTextEditor;
            _requestSettingsEditor.QueryUnit = _queryUnit;
            _requestSettingsEditor.ResultUnit = _resultUnit;
            _tableViewer.ResultUnit = _resultUnit;

            SetArgs(args);
            IsHandlersEnabled = true;
        }

        private bool IsHandlersEnabled { get; set; }

        private void SetArgs(BulkRequestArgs? args)
        {
            if (args is null)
            {
                return;
            }

            /// Query text file
            string? queryTextFile = args.QueryTextFile;

            if (UserPreferencesManager.IsInitial
                && string.IsNullOrWhiteSpace(queryTextFile)
                && (args.Args is null || args.Args.Length == 0))
            {
                queryTextFile = "demo.sql";
            }

            if (!string.IsNullOrWhiteSpace(queryTextFile))
            {
                _requestSettingsEditor.QueryTextControl?.CurrentTextFilePath = queryTextFile;
                _requestSettingsEditor.QueryTextControl?.OpenAndReadQuery();
            }

            /// Login
            if (!string.IsNullOrWhiteSpace(args.Login))
            {
                _requestSettingsEditor.Login = args.Login;
            }

            /// Password
            if (!string.IsNullOrWhiteSpace(args.Password))
            {
                _requestSettingsEditor.SetPassword(args.Password);
            }

            /// Connection parameters

            /// ConnectionMode convert from string
            if (!string.IsNullOrWhiteSpace(args.ConnectionModeName))
            {
                _requestSettingsEditor.ConnectionMode = args.ConnectionMode;
            }

            /// Other parameters in strict order
            if (!string.IsNullOrWhiteSpace(args.ServerGroupName))
            {
                _requestSettingsEditor.SelectedGroup = args.ServerGroupName;
            }
        }

        public void ResultUnit_MessageChanged(string? newMessage)
        {
            if (!IsHandlersEnabled)
                return;

            _logViewer.Dispatcher.InvokeAsync(() =>
                _logViewer.AppendText(newMessage ?? ""));
        }

        private void SetCopyrightText()
        {
            string[] copyrightLines = App.AppCopyright.Split(';');
            string formattedCopyright = "";

            for (int i = 0; i < copyrightLines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(copyrightLines[i]))
                    continue;

                if (!string.IsNullOrEmpty(formattedCopyright))
                    formattedCopyright += Environment.NewLine;

                formattedCopyright += copyrightLines[i].Trim();
            }

            _copyrightPopupTextBlock.Text = formattedCopyright;
        }

        private void ClosePopup()
        {
            if (!IsHandlersEnabled)
                return;

            if (!_copyrightPopup.IsMouseOver
                && !_copyrightIconBorder.IsMouseOver)
            {
                _copyrightPopup.IsOpen = false;
            }
        }

        private void OpenHelpWindow()
        {
            if (!IsHandlersEnabled)
                return;

            ShortcutDictionaryWindow shortcutsWindow = new(GetShortcuts())
            {
                Owner = Window.GetWindow(this)
            };
            shortcutsWindow.ShowDialog();
        }

        private void SwitchTheme()
        {
            if (!IsHandlersEnabled)
                return;

            ThemeManager.SwitchTheme();
        }

        private void CopyrightIcon_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            _copyrightPopup.IsOpen = true;
        }

        private void CopyrightIcon_MouseLeave(object sender, MouseEventArgs e)
        {
            ClosePopup();
        }

        private void IconCopyrightPopup_MouseLeave(object sender, MouseEventArgs e)
        {
            ClosePopup();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            OpenHelpWindow();
        }

        private void ThemeSwitchButton_Click(object sender, RoutedEventArgs e)
        {
            SwitchTheme();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            SetCopyrightText();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            e.Handled = CheckShortcut(e.Key, Keyboard.Modifiers);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            InvokeCurrentShortcut();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            if (!_queryTextEditor.CheckIfFileSaved())
            {
                e.Cancel = true;
                return;
            }

            ConfirmationWindow confirmationWindow = new()
            {
                Question = "Хотите завершить работу?",
                Caption = "Закрытие приложения"
            };

            if (confirmationWindow.ShowDialog() != true)
            {
                e.Cancel = true;
            }
        }
    }
}
