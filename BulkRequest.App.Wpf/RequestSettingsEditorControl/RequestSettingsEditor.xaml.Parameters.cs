using BulkRequest.Command;
using BulkRequest.Connect;
using EcoSQL.Connect.Config;
using System.ComponentModel;

namespace BulkRequest.App.Wpf
{
    public partial class RequestSettingsEditor
    {
        [Browsable(false)]
        [Category("Data")]
        public ConnectionParams? Parameters
        {
            get
            {
                try
                {
                    string? group = _serversGroupsComboBox.SelectedItem?.ToString();
                    ServerInfo[]? servers = SelectedServers;
                    string[]? databases = SelectedDatabases;
                    string[]? schemas = SelectedSchemas;

                    if (ConnectionMode is ConnectionMode.None
                        || string.IsNullOrWhiteSpace(group))
                        return null;

                    ConnectionMode modeToUse = ConnectionMode;

                    if (modeToUse is ConnectionMode.Schema
                        && _schemasCheckListBox.IsCheckedAll is true)
                    {
                        modeToUse = ConnectionMode.Single;
                    }

                    if (modeToUse is ConnectionMode.Single //or ConnectionMode.SingleMany
                        && _databasesCheckListBox.IsCheckedAll is true)
                    {
                        modeToUse = ConnectionMode.Server;
                    }

                    if (modeToUse is ConnectionMode.Server //or ConnectionMode.ServerMany
                        && _serversCheckListBox.IsCheckedAll is true)
                    {
                        modeToUse = ConnectionMode.Group;
                    }

                    switch (modeToUse)
                    {
                        case ConnectionMode.Schema:
                        case ConnectionMode.Single:
                        //case ConnectionMode.SingleMany:
                            if (databases is null
                                || databases.Length == 0)
                            {
                                return null;
                            }

                            return new ConnectionParams()
                            {
                                Mode = modeToUse,
                                Group = group,
                                Servers = servers ?? [],
                                Databases = databases,
                                Schemas = schemas ?? []
                            };
                        case ConnectionMode.Server:
                        //case ConnectionMode.ServerMany:
                            if (servers is null
                                || servers.Length == 0)
                            {
                                return null;
                            }

                            return new ConnectionParams()
                            {
                                Mode = modeToUse,
                                Group = group,
                                Servers = servers
                            };
                        case ConnectionMode.Group:
                            return new ConnectionParams()
                            {
                                Mode = modeToUse,
                                Group = group
                            };
                        default:
                            return null;
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        [Browsable(true)]
        [Category("Data")]
        public ConnectionMode ConnectionMode
        {
            get;
            set
            {
                field = value;
                SetConnectionMode(field);
            }
        }

        [Browsable(true)]
        [Category("Data")]
        public string? SelectedGroup
        {
            get => _serversGroupsComboBox.SelectedItem as string;
            set => _serversGroupsComboBox.SelectedItem = value;
        }

        protected ServerInfo[]? SelectedServers
        {
            get
            {
                if (!_serversCheckListBox.IsEnabled)
                    return null;

                if (!_serversCheckListBox.UseCheckBoxes)
                {
                    return _serversCheckListBox.SelectedItem is ServerInfo selectedServer
                        ? [selectedServer]
                        : null;
                }

                if (_serversCheckListBox.SelectedItems is null)
                    return null;

                return [.. _serversCheckListBox.SelectedItems.OfType<ServerInfo>()];
            }
        }

        protected string[]? SelectedDatabases
        {
            get
            {
                if (!_databasesCheckListBox.IsEnabled)
                    return null;

                if (!_databasesCheckListBox.UseCheckBoxes)
                {
                    string? selectedDatabase = _databasesCheckListBox.SelectedItem?.ToString();

                    return selectedDatabase is null
                        ? null
                        : [selectedDatabase];
                }

                if (_databasesCheckListBox.SelectedItems is null)
                    return null;

                return [.. _databasesCheckListBox.SelectedItems.OfType<string>()];
            }
        }

        protected string[]? SelectedSchemas
        {
            get
            {
                if (!_schemasCheckListBox.IsEnabled)
                    return null;

                if (!_schemasCheckListBox.UseCheckBoxes)
                {
                    string? selectedSchema = _schemasCheckListBox.SelectedItem?.ToString();

                    return selectedSchema is null
                        ? null
                        : [selectedSchema];
                }

                if (_schemasCheckListBox.SelectedItems is null)
                    return null;

                return [.. _schemasCheckListBox.SelectedItems.OfType<string>()];
            }
        }

        [Browsable(true)]
        [Category("Data")]
        public string Login
        {
            get => _loginTextBox.Text;
            set => _loginTextBox.Text = value;
        }

        private string Password
        {
            get => _passwordTextBox.Password;
            set => _passwordTextBox.Password = value;
        }

        public void SetPassword(string newPassword) =>
            Password = newPassword;

        private void SetConnectionMode(ConnectionMode connectionMode)
        {
            if (!IsHandlersEnabled)
                return;

            IsHandlersEnabled = false;
            _connectionModeComboBox.SelectedValue =
                (ConnectionModeItem)connectionMode;
            IsHandlersEnabled = true;

            UpdateServersGroupsCollection();
            UpdateServersCollection(true);
            UpdateDatabasesCollection(true);
            UpdateSchemasCollection(true);
        }

        private void UpdateServersGroupsCollection()
        {
            if (!IsHandlersEnabled)
                return;

            _serversGroupsGroupBox.IsEnabled = ConnectionMode is not ConnectionMode.None;

            if (!_serversGroupsGroupBox.IsEnabled)
            {
                _serversGroupsComboBox.ItemsSource = null;
                return;
            }

            _serversGroupsComboBox.ItemsSource =
                ConnectionConfiguration.ServersGroups
                .Prepend("");
        }

        private void UpdateServersCollection(bool clear = false)
        {
            if (!IsHandlersEnabled)
                return;

            bool isGroupSelected = !string.IsNullOrWhiteSpace(SelectedGroup);
            bool toSelectServer = ConnectionMode is ConnectionMode.Server
                //or ConnectionMode.ServerMany
                && isGroupSelected;
            _serversGroupBox.IsEnabled =
                ConnectionMode is not ConnectionMode.None
                and not ConnectionMode.Group
                && isGroupSelected;

            if (_serversCheckListBox is null)
                return;

            IsHandlersEnabled = false;

            if (isGroupSelected)
            {
                _serversCheckListBox.UpdateItemsSource(
                    ConnectionConfiguration.Servers(SelectedGroup!),
                    !toSelectServer,
                    clear || !_serversGroupBox.IsEnabled);
            }
            else
            {
                _serversCheckListBox.ItemsSource = null;
            }

            _serversCheckListBox.UseCheckBoxes =
                ConnectionMode is not ConnectionMode.None;

            IsHandlersEnabled = true;
        }

        private void UpdateDatabasesCollection(bool clear = false)
        {
            if (!IsHandlersEnabled)
                return;

            bool isGroupSelected = !string.IsNullOrWhiteSpace(SelectedGroup);
            _databasesGroupBox.IsEnabled =
                ConnectionMode is ConnectionMode.Schema
                or ConnectionMode.Single
                //or ConnectionMode.SingleMany
                && isGroupSelected;

            if (_databasesCheckListBox is null)
                return;

            IsHandlersEnabled = false;

            if (isGroupSelected)
            {
                _databasesCheckListBox.UpdateItemsSource(
                    ConnectionConfiguration.Databases(
                        SelectedGroup!,
                        SelectedServers),
                    !_databasesGroupBox.IsEnabled,
                    clear || !_databasesGroupBox.IsEnabled);
            }
            else
            {
                _databasesCheckListBox.ItemsSource = null;
            }

            _databasesCheckListBox.UseCheckBoxes =
                ConnectionMode is ConnectionMode.Schema
                or ConnectionMode.Single;
                //or ConnectionMode.SingleMany

            IsHandlersEnabled = true;
        }

        private void UpdateSchemasCollection(bool clear = false)
        {
            if (!IsHandlersEnabled)
                return;

            bool isAnyDatabaseSelected = !string.IsNullOrWhiteSpace(SelectedGroup)
                && SelectedDatabases?.Length > 0;
            _schemasGroupBox.IsEnabled = ConnectionMode is ConnectionMode.Schema
                && isAnyDatabaseSelected;

            if (_schemasCheckListBox is null)
                return;

            IsHandlersEnabled = false;

            if (isAnyDatabaseSelected)
            {
                _schemasCheckListBox.UpdateItemsSource(
                    QueryBuilder.Schemas(SelectedDatabases),
                    _schemasGroupBox.IsEnabled,
                    clear || !_schemasGroupBox.IsEnabled);
            }
            else
            {
                _schemasCheckListBox.ItemsSource = null;
            }

            _schemasCheckListBox.UseCheckBoxes =
                ConnectionMode is ConnectionMode.Schema;

            IsHandlersEnabled = true;
        }
    }
}
