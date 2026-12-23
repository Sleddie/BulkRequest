using BulkRequest.Config;
using CodaQue.Connect.Config;
using CodaQue.Request;
using System.Text.Json;

namespace BulkRequest.Connect
{
    public class ConnectionConfiguration
    {
        private const string ConfigFileName = "database.config.json";

        private static readonly string? s_configFilePath = GetConfigPath();
        private static readonly Lazy<Dictionary<string, ServersGroupInfo>> s_configuration =
            new(() =>
            {
                GetFullConfig(
                    s_configFilePath,
                    out Dictionary<string, ServersGroupInfo>? config,
                    out _);
                return config ?? [];
            });

        private static Dictionary<string, ServersGroupInfo> Configuration =>
            s_configuration.Value;

        public static ICollection<string> ServersGroups { get => Configuration.Keys; }

        public static void SetUsernamePassword(
            string username,
            string password) =>
            ConnectionBuilder.SetUsernamePassword(username, password);

        public static ICollection<ServerInfo> Servers(string serversGroupName)
        {
            if (!GetGroupConfig(serversGroupName, out ServersGroupInfo? serversGroup, out _) ||
                serversGroup == null)
            {
                return [];
            }

            return [.. serversGroup.Servers.Values];
        }

        public static ICollection<string> Databases(
            string serversGroupName,
            IEnumerable<ServerInfo>? servers = null)
        {
            if (!GetGroupConfig(
                serversGroupName,
                out ServersGroupInfo? serversGroup,
                out _)
                || serversGroup is null)
            {
                return [];
            }

            if (servers == null
                || serversGroup.Servers.Values.All((s) =>
                servers.Contains(s, new ServerInfoComparer())))
            {
                return serversGroup.Databases.Keys;
            }

            List<string> databases = [];

            foreach (ServerInfo server in servers)
            {
                if (!serversGroup.Servers.TryGetValue(
                    server.ToString(),
                    out ServerDatabasesInfo? serverDatabases)
                    || serverDatabases is null)
                {
                    continue;
                }

                databases.AddRange(serverDatabases.DatabasesWithSchemas.Keys);
            }

            return databases;
        }

        #region GetDatabasesInfo

        public static ICollection<DatabaseInfo>? GetDatabasesInfo(
            ConnectionParams connectionParams,
            IMessageUnit? messageUnit = null)
        {
            if (!connectionParams.IsValid(messageUnit))
            {
                return null;
            }

            try
            {
                bool databasesObtained;
                ICollection<DatabaseInfo>? databasesInfo;
                string errorMessage;

                switch (connectionParams.Mode)
                {
                    case ConnectionMode.Schema:
                    case ConnectionMode.Database:
                        databasesObtained = GetDatabasesInfo(
                            connectionParams.Group,
                            connectionParams.Databases,
                            out databasesInfo,
                            out errorMessage);
                        break;
                    case ConnectionMode.Server:
                        databasesObtained = GetDatabasesInfo(
                            connectionParams.Group,
                            connectionParams.Servers,
                            out databasesInfo,
                            out errorMessage);
                        break;
                    case ConnectionMode.Bulk:
                        databasesObtained = GetDatabasesInfo(
                            connectionParams.Group,
                            out databasesInfo,
                            out errorMessage);
                        break;
                    default:
                        databasesObtained = false;
                        databasesInfo = null;
                        errorMessage = $"Некорректный режим подключения!{Environment.NewLine}";
                        break;
                }

                if (!databasesObtained)
                {
                    messageUnit?.Message = errorMessage;
                    return null;
                }

                messageUnit?.Message =
                    $"Получен перечень баз данных: {databasesInfo?.Count ?? 0}.{Environment.NewLine}";
                return databasesInfo;
            }
            catch (Exception ex)
            {
                messageUnit?.Message =
                    "При получении перечня баз данных произошла ошибка: " +
                    $"{Environment.NewLine}{ex.Message}.{Environment.NewLine}";
                return null;
            }
        }

        /// <summary>Для режимов <see cref="ConnectionMode.Schema"/>
        /// или <see cref="ConnectionMode.Database"/>.</summary>
        internal static bool GetDatabasesInfo(
            string groupName,
            string[] databasesNames,
            out ICollection<DatabaseInfo> databasesInfo,
            out string errorMessage)
        {
            if (databasesNames.Length == 0)
            {
                databasesInfo = [];
                errorMessage = "Пустой перечень баз данных!";
                return false;
            }

            if (!GetGroupConfig(
                groupName,
                out ServersGroupInfo? groupConfig,
                out errorMessage)
                || groupConfig == null)
            {
                databasesInfo = [];
                return false;
            }

            databasesInfo = [];
            errorMessage = "";

            foreach (string dbName in databasesNames)
            {
                if (!groupConfig.Databases.TryGetValue(
                    dbName,
                    out DatabaseSchemasInfo? foundDb))
                {
                    continue;
                }

                databasesInfo.Add(foundDb);
            }

            return databasesInfo.Count > 0;
        }

        /// <summary>Для режима <see cref="ConnectionMode.Server"/>.</summary>
        internal static bool GetDatabasesInfo(
            string groupName,
            ServerInfo[] servers,
            out ICollection<DatabaseInfo> databasesInfo,
            out string errorMessage)
        {
            if (servers.Length == 0)
            {
                databasesInfo = [];
                errorMessage = "Пустой перечень серверов!";
                return false;
            }

            if (!GetGroupConfig(
                groupName,
                out ServersGroupInfo? groupConfig,
                out errorMessage)
                || groupConfig == null)
            {
                databasesInfo = [];
                return false;
            }

            List<DatabaseInfo> databases = [];
            errorMessage = "";

            foreach (ServerInfo server in servers)
            {
                if (!groupConfig.Servers.TryGetValue(
                    server.ToString(),
                    out ServerDatabasesInfo? targetServer)
                    || targetServer == null)
                {
                    errorMessage += $"Сервер [{server}] не найден!{Environment.NewLine}";
                    continue;
                }

                databases.AddRange(targetServer.DatabasesWithSchemas.Values);
            }

            databasesInfo = databases;
            return databasesInfo.Count > 0;
        }

        /// <summary>Для режима <see cref="ConnectionMode.Bulk"/>.</summary>
        internal static bool GetDatabasesInfo(
            string groupName,
            out ICollection<DatabaseInfo> databasesInfo,
            out string errorMessage)
        {
            if (!GetGroupConfig(
                groupName,
                out ServersGroupInfo? groupConfig,
                out errorMessage)
                || groupConfig == null)
            {
                databasesInfo = [];
                return false;
            }

            databasesInfo = groupConfig.Databases.Values
                .Cast<DatabaseInfo>()
                .ToList();
            return databasesInfo.Count > 0;
        }

        #endregion

        #region GetConfig

        private static string? GetConfigPath()
        {
            try
            {
                string configFileDirectory = AppContext.BaseDirectory;
                string configFilePath = Path.Combine(
                    configFileDirectory,
                    ConfigFileName);
                return configFilePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "При получении пути config-файла произошла ошибка: " +
                    $"{Environment.NewLine}{ex.Message}");
                return null;
            }
        }

        private static bool GetFullConfig(
            string? configFileName,
            out Dictionary<string, ServersGroupInfo>? connectionConfig,
            out string errorMessage)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configFileName))
                {
                    connectionConfig = null;
                    errorMessage = "Пустой путь к конфигурационному файлу!";
                    return false;
                }

                string configJsonString = File.ReadAllText(configFileName);
                connectionConfig = JsonSerializer
                    .Deserialize<Dictionary<string, ServersGroupInfo>>(configJsonString);
                errorMessage = "";
                return connectionConfig != null;
            }
            catch (Exception ex)
            {
                connectionConfig = null;
                errorMessage = ex.Message;
                return false;
            }
        }

        internal static bool GetGroupConfig(
            string groupName,
            out ServersGroupInfo? groupConfig,
            out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(groupName))
            {
                groupConfig = null;
                errorMessage = "Пустое имя группы серверов (test или prom)!";
                return false;
            }

            if (Configuration == null
                || Configuration.Count == 0)
            {
                groupConfig = null;
                errorMessage = "Получена пустая конфигурация подключения!";
                return false;
            }

            bool groupFound =
                Configuration.TryGetValue(
                    groupName,
                    out groupConfig)
                || groupConfig != null;

            if (groupFound)
            {
                errorMessage = "";
            }
            else
            {
                errorMessage = "Группа серверов не найдена!";
            }

            return groupFound;
        }

        #endregion
    }
}
