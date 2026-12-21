using BulkRequest.Command;
using EcoSQL.Connect.Config;
using EcoSQL.Request;

namespace BulkRequest.Connect
{
    internal static class ConnectionBuilder
    {
        /// <summary>Формат строки подключения.
        /// У подготовленной строки поля <see cref="Username"/> и <see cref="Password"/> остаются незаполненными.</summary>
        public const string ConnectionStringFormat =
            "Host={2}:{3};Database={4};Username={0};Password={1}";

        private static string? Username { get; set; }
        private static string? Password { get; set; }
        private static string[]? LoginParams
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Username)
                    || string.IsNullOrWhiteSpace(Password))
                {
                    return null;
                }

                return [Username, Password];
            }
        }

        public static void SetUsernamePassword(
            string username,
            string password)
        {
            Username = username;
            Password = password;
        }

        #region GetConnectionString

        #region Universal

        public static ICollection<SchemasConnectionInfo>? GetConnectionStringsInfo(
            ConnectionParams connectionParams,
            IMessageUnit? messageUnit = null)
        {
            if (!connectionParams.IsValid(messageUnit))
            {
                return null;
            }

            try
            {
                bool connectionStringBuilt;
                ICollection<SchemasConnectionInfo>? connectionStrings;
                string errorMessage;

                switch (connectionParams.Mode)
                {
                    case ConnectionMode.Schema:
                    case ConnectionMode.Database:
                        connectionStringBuilt = GetConnectionStrings(
                            connectionParams.Group,
                            connectionParams.Databases,
                            connectionParams.Schemas,
                            out connectionStrings,
                            out errorMessage);
                        break;
                    case ConnectionMode.Server:
                        connectionStringBuilt = GetAllDatabasesConnectionStrings(
                            connectionParams.Group,
                            connectionParams.Servers,
                            out connectionStrings,
                            out errorMessage);
                        break;
                    case ConnectionMode.Bulk:
                        connectionStringBuilt = GetAllServersConnectionStrings(
                            connectionParams.Group,
                            out connectionStrings,
                            out errorMessage);
                        break;
                    default:
                        connectionStringBuilt = false;
                        connectionStrings = null;
                        errorMessage = $"Некорректный режим создания подключения!{Environment.NewLine}";
                        break;
                }

                if (!connectionStringBuilt)
                {
                    messageUnit?.Message = errorMessage;
                    return null;
                }

                messageUnit?.Message =
                    $"Сгенерирован перечень подключений: {connectionStrings?.Count ?? 0}.{Environment.NewLine}";
                return connectionStrings;
            }
            catch (Exception ex)
            {
                messageUnit?.Message =
                    "При генерации строк подключения произошла ошибка: " +
                    $"{Environment.NewLine}{ex.Message}.{Environment.NewLine}";
                return null;
            }
        }

        #endregion

        #region Specific

        /// <summary>Для режимов <see cref="ConnectionMode.Schema"/>
        /// или <see cref="ConnectionMode.Database"/>.</summary>
        internal static bool GetConnectionStrings(
            string groupName,
            string[] databasesNames,
            string[] schemasNames,
            out ICollection<SchemasConnectionInfo> connectionStrings,
            out string errorMessage)
        {
            if (!ConnectionConfiguration.GetDatabasesInfo(
                groupName,
                databasesNames,
                out ICollection<DatabaseInfo> targetDbCollection,
                out errorMessage))
            {
                connectionStrings = [];
                return false;
            }

            connectionStrings = [];

            foreach (DatabaseInfo targetDb in targetDbCollection)
            {
                string connectionString = FillConnectionString(
                    targetDb,
                    out errorMessage);

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    continue;
                }

                connectionStrings.Add(new SchemasConnectionInfo(
                    targetDb,
                    schemasNames.Length > 0
                    ? QueryBuilder.Schemas(targetDb, schemasNames)
                    : null)
                { ConnectionString = connectionString });
            }

            return connectionStrings.Count > 0;
        }

        /// <summary>Для режимов <see cref="ConnectionMode.Server"/>.</summary>
        internal static bool GetAllDatabasesConnectionStrings(
            string groupName,
            ServerInfo[] serversInfo,
            out ICollection<SchemasConnectionInfo> connectionStrings,
            out string errorMessage)
        {
            if (!ConnectionConfiguration.GetDatabasesInfo(
                groupName,
                serversInfo,
                out ICollection<DatabaseInfo> databasesInfo,
                out errorMessage))
            {
                connectionStrings = [];
                return false;
            }

            connectionStrings = FillConnectionsInfo(
                databasesInfo,
                out errorMessage);
            return connectionStrings.Count > 0;
        }

        /// <summary>Для режима <see cref="ConnectionMode.Bulk"/>.</summary>
        internal static bool GetAllServersConnectionStrings(
            string groupName,
            out ICollection<SchemasConnectionInfo> connectionStrings,
            out string errorMessage)
        {
            if (!ConnectionConfiguration.GetDatabasesInfo(
                groupName,
                out ICollection<DatabaseInfo> databasesInfo,
                out errorMessage))
            {
                connectionStrings = [];
                return false;
            }

            connectionStrings = FillConnectionsInfo(
                databasesInfo,
                out errorMessage);
            return connectionStrings.Count > 0;
        }

        #endregion

        #endregion

        #region private

        #region FillConnectionString

        private static string FillConnectionString(
            string host,
            int port,
            string database,
            string username,
            string password)
        {
            return string.Format(
                ConnectionStringFormat,
                username,
                password,
                host,
                port,
                database);
        }

        private static string FillConnectionString(
            string host,
            int port,
            string database)
        {
            if (LoginParams == null)
            {
                return "";
            }

            return FillConnectionString(
                host,
                port,
                database,
                LoginParams[0],
                LoginParams[1]);
        }

        private static string FillConnectionString(
            DatabaseInfo? databaseInfo,
            out string errorMessage)
        {
            if (LoginParams is null)
            {
                errorMessage = "Не заданы логин и пароль для подключения!";
                return "";
            }

            if (databaseInfo == null
                || string.IsNullOrWhiteSpace(databaseInfo.Name)
                || databaseInfo.Server == null
                || string.IsNullOrWhiteSpace(databaseInfo.Server.Host)
                || databaseInfo.Server.Port is null or <= 0)
            {
                errorMessage = "Нет сведений о базе данных или не указан сервер!";
                return "";
            }

            errorMessage = "";
            return FillConnectionString(
                databaseInfo.Server.Host,
                databaseInfo.Server.Port.Value,
                databaseInfo.Name);
        }

        private static List<SchemasConnectionInfo> FillConnectionsInfo(
            IEnumerable<DatabaseInfo>? databases,
            out string errorMessage)
        {
            if (databases == null)
            {
                errorMessage = "Пустой перечень баз данных!";
                return [];
            }

            if (LoginParams is null)
            {
                errorMessage = "Не заданы логин и пароль для подключения!";
                return [];
            }

            List<SchemasConnectionInfo> connectionStrings = [];

            foreach (DatabaseInfo db in databases)
            {
                string connectionString = FillConnectionString(
                    db,
                    out _);

                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    connectionStrings.Add(new SchemasConnectionInfo(
                        db)
                    { ConnectionString = connectionString });
                }
            }

            errorMessage = "";
            return connectionStrings;
        }

        #endregion

        #endregion
    }
}
