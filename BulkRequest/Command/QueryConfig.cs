using BulkRequest.Config;
using CodaQue.Connect.Config;
using System.Text.Json;

namespace BulkRequest.Command
{
    public static partial class QueryBuilder
    {
        /// <summary>Имя файла конфигурации схем в базах данных.</summary>
        internal const string ConfigFileName = "schema.config.json";
        private const string DefaultDatabaseMark = "[db]";
        private const string DefaultSchemaMark = "[l]";
        private const string DefaultKernelMark = "[k]";
        private static readonly string? s_configFilePath = GetConfigPath();
        private readonly static Lazy<Dictionary<string, DatabaseSchemasInfo>> s_schemasConfig =
            new(LoadSchemasConfig);

        internal static Dictionary<string, DatabaseSchemasInfo> SchemasConfig =>
            s_schemasConfig.Value;

        /// <summary>Коллекция имён баз данных.</summary>
        public static ICollection<string> Databases { get => SchemasConfig.Keys; }

        public static string DatabaseMark => DefaultDatabaseMark;

        public static string KernelMark => DefaultKernelMark;

        public static string SchemaMark => DefaultSchemaMark;

        /// <summary>Коллекция объектов типа SchemaInfo со сведениями о схеме
        /// в базе данных.</summary>
        /// <param name="database">Имя базы данных.</param>
        /// <returns></returns>
        public static ICollection<string> Schemas(IEnumerable<string>? databases)
        {
            if (databases is null)
            {
                return [];
            }

            List<string> schemas = [];

            foreach (string dbName in databases)
            {
                if (!GetDatabaseConfig(
                    dbName,
                    out DatabaseSchemasInfo? dbSchemasInfo,
                    out _)
                    || dbSchemasInfo is null)
                {
                    continue;
                }

                schemas.AddRange(dbSchemasInfo.StructuredSchemas.Keys);
            }

            return schemas;
        }

        public static ICollection<StructuredSchemaInfo> Schemas(
            DatabaseInfo database,
            IEnumerable<string>? selectedSchemas)
        {
            if (database is not DatabaseSchemasInfo dbSchemasInfo)
            {
                if (!GetDatabaseConfig(
                    database.Name,
                    out DatabaseSchemasInfo? dbInfo,
                    out _)
                    || dbInfo is null)
                {
                    return [];
                }

                dbSchemasInfo = dbInfo;
            }

            if (selectedSchemas is null
                || !selectedSchemas.Any())
            {
                return dbSchemasInfo.StructuredSchemas.Values;
            }

            return [.. selectedSchemas
                .Where(dbSchemasInfo.StructuredSchemas.ContainsKey)
                .Select(schemaName => dbSchemasInfo.StructuredSchemas[schemaName])];
        }

        private static Dictionary<string, DatabaseSchemasInfo> LoadSchemasConfig()
        {
            GetFullConfig(
                s_configFilePath,
                out Dictionary<string, DatabaseSchemasInfo>? config,
                out _);
            return config ?? [];
        }

        private static string? GetConfigPath()
        {
            try
            {
                string configFileDirectory =
                    Path.GetDirectoryName(System.Reflection.Assembly
                        .GetExecutingAssembly().Location)
                    ?? "";
                string configFilePath = Path.Combine(
                    configFileDirectory,
                    ConfigFileName);
                return configFilePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"При получении пути config-файла произошла ошибка:\r\n{ex.Message}");
                return null;
            }
        }

        private static bool GetFullConfig(
            string? configFileName,
            out Dictionary<string, DatabaseSchemasInfo>? schemasConfig,
            out string errorMessage)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configFileName))
                {
                    schemasConfig = null;
                    errorMessage = "Пустой путь к конфигурационному файлу!";
                    return false;
                }

                string configJsonString = File.ReadAllText(configFileName);
                schemasConfig = JsonSerializer
                    .Deserialize<Dictionary<string, DatabaseSchemasInfo>>(configJsonString);
                errorMessage = "";
                return schemasConfig != null;
            }
            catch (Exception ex)
            {
                schemasConfig = null;
                errorMessage = ex.Message;
                return false;
            }
        }

        private static bool GetDatabaseConfig(
            string dbName,
            out DatabaseSchemasInfo? dbSchemasInfo,
            out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(dbName))
            {
                dbSchemasInfo = null;
                errorMessage = "Пустое имя базы данных!";
                return false;
            }

            if (SchemasConfig == null ||
                SchemasConfig.Count == 0)
            {
                dbSchemasInfo = null;
                errorMessage = "Получена пустая конфигурация банков данных!";
                return false;
            }

            bool dbFound =
                SchemasConfig.TryGetValue(
                    dbName,
                    out dbSchemasInfo) ||
                dbSchemasInfo != null;

            if (dbFound)
            {
                errorMessage = "";
            }
            else
            {
                errorMessage = "База данных не найдена!";
            }

            return dbFound;
        }
    }
}
