using BulkRequest.Connect;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
{
    public partial class RequestSettingsEditor : UserControl
    {
        public RequestSettingsEditor()
        {
            IsHandlersEnabled = false;
            InitializeComponent();
            IsHandlersEnabled = true;
            UpdateServersGroupsCollection();
            UpdateServersCollection(true);
            UpdateDatabasesCollection(true);
            UpdateSchemasCollection(true);
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string Header
        {
            get => _requestSettingsLabel.Content.ToString() ?? "";
            set => _requestSettingsLabel.Content = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string GenerateQueriesButtonText
        {
            get => _unionAllQueriesGenerateButtonLabel.Content.ToString() ?? "";
            set => _unionAllQueriesGenerateButtonLabel.Content = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        protected string LaunchButtonText
        {
            get => _requestLaunchButtonLabel.Content.ToString() ?? "";
            set => _requestLaunchButtonLabel.Content = value;
        }

        [Browsable(true)]
        [Category("Appearance")]
        public string ExecuteAllText { get; set; } = "Выполн_ить";

        [Browsable(true)]
        [Category("Appearance")]
        public string ExecuteSelectionText { get; set; } = "Выполн_ить фрагмент";

        protected bool IsHandlersEnabled { get; set; }

        private void ConnectionModeComboBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            _connectionModeComboBox.ItemsSource =
                ConnectionModeItemCollection.GetConnectionModes();
        }

        private void ConnectionModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            ConnectionMode =
                _connectionModeComboBox.SelectedValue as ConnectionModeItem
                ?? ConnectionMode.None;
        }

        private void ServersGroupsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateServersCollection();
            UpdateDatabasesCollection();
            UpdateSchemasCollection();
        }

        private void ServersCheckListBox_SelectedItemChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateDatabasesCollection();
            UpdateSchemasCollection();
        }

        private void ServersCheckListBox_CheckedItemsChanged(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateDatabasesCollection();
            UpdateSchemasCollection();
        }

        private void DatabasesCheckListBox_SelectedItemChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateSchemasCollection();
        }

        private void DatabasesCheckListBox_CheckedItemsChanged(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateSchemasCollection();
        }

        private void GenerateQueriesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultGenerateQueries();
            OnGenerateQueriesButtonClick(sender, e);
        }

        private void RequestLaunchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultLaunch();
            OnLaunchButtonClick(sender, e);
        }

        private void RequestCancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            DefaultCancel();
            OnCancelButtonClick(sender, e);
        }

        private void RequestSettingsEditor_TextSelectionChanged(object sender, RoutedEventArgs e)
        {
            if (!IsHandlersEnabled)
                return;

            UpdateLaunchButtonText();
        }
    }
}
