using BulkRequest.Config;
using BulkRequest.Connect;
using EcoSQL.Connect.Config;
using EcoSQL.Request;
using System.Text;

namespace BulkRequest.Request
{
    public static partial class QueryBuilder
    {
        public static IEnumerable<SchemaQueryInfo> GetQueriesInfo(
            string rawQuery,
            string dbName,
            IEnumerable<string>? schemasName = null,
            IMessageUnit? messageUnit = null)
        {
            if (!CheckArguments(
                rawQuery,
                DatabaseMark,
                SchemaMark,
                KernelMark,
                out string errorMessage))
            {
                messageUnit?.Message = errorMessage;
                return [];
            }

            if (!GetDatabaseConfig(
                dbName,
                out DatabaseSchemasInfo? dbSchemasInfo,
                out errorMessage) ||
                dbSchemasInfo == null)
            {
                messageUnit?.Message = errorMessage;
                return [];
            }

            List<SchemaQueryInfo> preparedQueries;

            if (!string.IsNullOrWhiteSpace(SchemaMark) &&
                rawQuery.Contains(SchemaMark))
            {
                preparedQueries = FillQueriesInfo(
                    rawQuery,
                    dbSchemasInfo,
                    schemasName,
                    out errorMessage,
                    dbMark: DatabaseMark,
                    schemaMark: SchemaMark,
                    kernelMark: KernelMark);
            }
            else
            {
                SchemaQueryInfo? kernelQuery = FillQueryInfo(
                    rawQuery,
                    dbSchemasInfo.Name,
                    dbSchemasInfo.Kernel,
                    out errorMessage,
                    dbMark: DatabaseMark,
                    schemaMark: SchemaMark,
                    kernelMark: KernelMark);

                if (kernelQuery is null)
                {
                    messageUnit?.Message = errorMessage;
                    return [];
                }

                preparedQueries = [kernelQuery];
            }

            if (preparedQueries.Count == 0)
            {
                messageUnit?.Message = errorMessage;
                return [];
            }

            messageUnit?.Message =
                $"БД {dbName}: сгенерирован перечень запросов: {preparedQueries.Count}.{Environment.NewLine}";
            return preparedQueries;
        }

        public static Task<IAsyncEnumerable<SchemaQueryInfo>> GetQueriesInfoAsync(
            string rawQuery,
            string dbName,
            IEnumerable<string>? schemasName = null,
            IMessageUnit? messageUnit = null) =>
            Task.FromResult(
                GetQueriesInfo(rawQuery, dbName, schemasName, messageUnit)
                .ToAsyncEnumerable());

        public static IEnumerable<SchemaQueryInfo> GetUnionAllQueriesInfo(
            string rawQuery,
            ConnectionParams connectionParams,
            IMessageUnit? messageUnit = null)
        {
            IEnumerable<DatabaseInfo>? affectedDatabases =
                ConnectionConfiguration.GetDatabasesInfo(
                    connectionParams,
                    messageUnit);

            if (affectedDatabases is null)
            {
                return [];
            }

            List<SchemaQueryInfo> queries = [];

            foreach (DatabaseInfo affectedDb in affectedDatabases)
            {
                SchemaQueryInfo? dbUnionAllQuery = GetUnionAllQueryInfo(
                    rawQuery,
                    affectedDb.Name,
                    schemasName: connectionParams.Schemas,
                    messageUnit: messageUnit);

                if (dbUnionAllQuery is null
                    || string.IsNullOrWhiteSpace(dbUnionAllQuery.Text))
                {
                    continue;
                }

                queries.Add(dbUnionAllQuery);
            }

            return queries;
        }

        public static SchemaQueryInfo? GetUnionAllQueryInfo(
            string rawQuery,
            string dbName,
            IEnumerable<string>? schemasName = null,
            IMessageUnit? messageUnit = null)
        {
            if (!CheckArguments(
                rawQuery,
                DatabaseMark,
                SchemaMark,
                KernelMark,
                out string errorMessage))
            {
                messageUnit?.Message = errorMessage;
                return null;
            }

            if (!GetDatabaseConfig(
                dbName,
                out DatabaseSchemasInfo? dbSchemasInfo,
                out errorMessage) ||
                dbSchemasInfo == null)
            {
                messageUnit?.Message = errorMessage;
                return null;
            }

            List<SchemaQueryInfo> preparedQueries;

            if (!string.IsNullOrWhiteSpace(SchemaMark) &&
                rawQuery.Contains(SchemaMark))
            {
                preparedQueries = FillQueriesInfo(
                    rawQuery,
                    dbSchemasInfo,
                    schemasName,
                    out errorMessage,
                    dbMark: DatabaseMark,
                    schemaMark: SchemaMark,
                    kernelMark: KernelMark);
            }
            else
            {
                SchemaQueryInfo? kernelQuery = FillQueryInfo(
                    rawQuery,
                    dbSchemasInfo.Name,
                    dbSchemasInfo.Kernel,
                    out errorMessage,
                    dbMark: DatabaseMark,
                    schemaMark: SchemaMark,
                    kernelMark: KernelMark);

                if (kernelQuery is null)
                {
                    messageUnit?.Message = errorMessage;
                    return null;
                }

                preparedQueries = [kernelQuery];
            }

            StringBuilder preparedUnionAllQueryBuilder = new();

            foreach (SchemaQueryInfo preparedQuery in preparedQueries)
            {
                if (!string.IsNullOrWhiteSpace(preparedQuery.Text))
                {
                    if (preparedUnionAllQueryBuilder.Length > 0)
                    {
                        preparedUnionAllQueryBuilder.AppendLine(" UNION ALL ");
                    }

                    preparedUnionAllQueryBuilder.AppendLine(preparedQuery.Text);
                }
            }

            messageUnit?.Message =
                $"БД {dbName}: сгенерирован 1 UNION ALL запрос.{Environment.NewLine}";
            return new()
            {
                Schema = dbSchemasInfo.Kernel,
                Text = preparedUnionAllQueryBuilder.ToString()
            };
        }

        public static IEnumerable<SchemaQueryInfo> GetUnionAllQueryInfoCollection(
            string rawQuery,
            string dbName,
            IEnumerable<string>? schemasName = null,
            IMessageUnit? messageUnit = null)
        {
            SchemaQueryInfo? unionAllQuery = GetUnionAllQueryInfo(
                rawQuery,
                dbName,
                schemasName: schemasName,
                messageUnit: messageUnit);
            return unionAllQuery is null ? [] : [unionAllQuery];
        }

        #region private

        #region FillQuery

        private static SchemaQueryInfo? FillQueryInfo(
            string rawQuery,
            string dbName,
            StructuredSchemaInfo? schemaInfo,
            out string errorMessage,
            string dbMark = DefaultDatabaseMark,
            string schemaMark = DefaultSchemaMark,
            string kernelMark = DefaultKernelMark)
        {
            if (!CheckArguments(
                rawQuery,
                dbMark,
                schemaMark,
                kernelMark,
                out errorMessage))
            {
                return null;
            }

            if (schemaInfo == null ||
                string.IsNullOrWhiteSpace(schemaInfo.Name))
            {
                errorMessage = $"Нет сведений о схеме!";
                return null;
            }

            if (schemaInfo.Kernel != null)
            {
                if (string.IsNullOrWhiteSpace(schemaInfo.Kernel.Name))
                {
                    errorMessage = $"Нет сведений о ЦЕНТРАЛЬНОЙ схеме!";
                    return null;
                }
            }

            StringBuilder preparedQueryBuilder = new(rawQuery);

            if (rawQuery.Contains(schemaMark) // Проверяем исходный текст, так как подстановки пока не было
                && !string.IsNullOrWhiteSpace(schemaMark))
            {
                preparedQueryBuilder.Replace(schemaMark, schemaInfo.Name);
            }
            else if (schemaInfo.Kernel == null
                && !string.IsNullOrWhiteSpace(kernelMark))
            {
                preparedQueryBuilder.Replace(kernelMark, schemaInfo.Name);
            }

            if (!string.IsNullOrWhiteSpace(schemaInfo.Kernel?.Name)
                && !string.IsNullOrWhiteSpace(kernelMark))
            {
                preparedQueryBuilder.Replace(kernelMark, schemaInfo.Kernel.Name);
            }

            if (!string.IsNullOrWhiteSpace(dbName)
                && !string.IsNullOrWhiteSpace(dbMark))
            {
                preparedQueryBuilder.Replace(dbMark, dbName);
            }

            errorMessage = "";
            return new()
            {
                Schema = schemaInfo,
                Text = preparedQueryBuilder.ToString()
            };
        }

        private static List<SchemaQueryInfo> FillQueriesInfo(
            string query,
            DatabaseSchemasInfo database,
            IEnumerable<string>? schemas,
            out string errorMessage,
            string dbMark = DefaultDatabaseMark,
            string schemaMark = DefaultSchemaMark,
            string kernelMark = DefaultKernelMark)
        {
            if (!CheckArguments(
                query,
                dbMark,
                schemaMark,
                kernelMark,
                out errorMessage))
            {
                return [];
            }

            if (database == null)
            {
                errorMessage = "Нет информации о базе данных и перечне стендов!";
                return [];
            }

            IEnumerable<StructuredSchemaInfo> structuredSchemas = Schemas(database, schemas);
            List<SchemaQueryInfo> queries = [];

            foreach (StructuredSchemaInfo schema in structuredSchemas)
            {
                SchemaQueryInfo? filledQuery = FillQueryInfo(
                    query,
                    database.Name,
                    schema,
                    out _,
                    dbMark: dbMark,
                    schemaMark: schemaMark,
                    kernelMark: kernelMark);

                if (filledQuery is not null)
                {
                    queries.Add(filledQuery);
                }
            }

            errorMessage = "";
            return queries;
        }

        #endregion

        private static bool CheckArguments(
            string query,
            string dbMark,
            string schemaMark,
            string kernelMark,
            out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                errorMessage = "Пустой текст запроса!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dbMark) &&
                string.IsNullOrWhiteSpace(schemaMark) &&
                string.IsNullOrWhiteSpace(kernelMark))
            {
                errorMessage = "Пустые метки базы данных и схем для замены в тексте!";
                return false;
            }

            errorMessage = "";
            return true;
        }

        #endregion
    }
}
