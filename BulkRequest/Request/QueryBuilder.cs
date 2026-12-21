using BulkRequest.Config;
using BulkRequest.Connect;
using EcoSQL.Connect.Config;
using EcoSQL.Request;
using System.Text;

namespace BulkRequest.Request
{
    public static partial class QueryBuilder
    {
        public static IEnumerable<string> GetQueries(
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

            List<string> queries = [];

            foreach (DatabaseInfo affectedDb in affectedDatabases)
            {
                IEnumerable<string> dbQueries = GetQueries(
                    rawQuery,
                    affectedDb.Name,
                    messageUnit);

                if (dbQueries is null)
                {
                    continue;
                }

                queries.AddRange(dbQueries);
            }

            return queries;
        }

        public static IEnumerable<string> GetQueries(
            string rawQuery,
            string dbName,
            IMessageUnit? messageUnit = null)
        {
            bool queriesPrepared = GetQueriesForAllSchemas(
                rawQuery,
                dbName,
                out IEnumerable<string> preparedQueries,
                out string errorMessage);

            if (!queriesPrepared)
            {
                messageUnit?.Message = errorMessage;
                return [];
            }

            messageUnit?.Message =
                $"БД {dbName}: сгенерирован перечень запросов: {preparedQueries.Count()}.{Environment.NewLine}";
            return preparedQueries;
        }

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

        public static IEnumerable<string> GetUnionAllQueries(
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

            List<string> queries = [];

            foreach (DatabaseInfo affectedDb in affectedDatabases)
            {
                string dbUnionAllQuery = GetUnionAllQuery(
                    rawQuery,
                    affectedDb.Name,
                    messageUnit);

                if (string.IsNullOrWhiteSpace(dbUnionAllQuery))
                {
                    continue;
                }

                queries.Add(dbUnionAllQuery);
            }

            return queries;
        }

        public static string GetUnionAllQuery(
            string rawQuery,
            string dbName,
            IMessageUnit? messageUnit = null)
        {
            bool queriesPrepared = GetQueriesForAllSchemas(
                rawQuery,
                dbName,
                out IEnumerable<string> preparedQueries,
                out string errorMessage);

            if (!queriesPrepared ||
                !preparedQueries.Any())
            {
                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    messageUnit?.Message = $"БД {dbName}: пустой перечень запросов!";
                }
                else
                {
                    messageUnit?.Message = $"БД {dbName}: {errorMessage}";
                }

                return "";
            }

            StringBuilder preparedUnionAllQueryBuilder = new();

            foreach (string preparedQuery in preparedQueries)
            {
                if (!string.IsNullOrWhiteSpace(preparedQuery))
                {
                    if (preparedUnionAllQueryBuilder.Length > 0)
                    {
                        preparedUnionAllQueryBuilder.AppendLine(" UNION ALL ");
                    }

                    preparedUnionAllQueryBuilder.AppendLine(preparedQuery);
                }
            }

            messageUnit?.Message =
                $"БД {dbName}: сгенерирован 1 UNION ALL запрос.{Environment.NewLine}";
            return preparedUnionAllQueryBuilder.ToString();
        }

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

        public static bool GetQueriesForAllSchemas(
            string rawQuery,
            string dbName,
            out IEnumerable<string> preparedQueries,
            out string errorMessage)
        {
            if (!CheckArguments(
                rawQuery,
                DatabaseMark,
                SchemaMark,
                KernelMark,
                out errorMessage))
            {
                preparedQueries = [];
                return false;
            }

            if (!GetDatabaseConfig(
                dbName,
                out DatabaseSchemasInfo? dbSchemasInfo
                out errorMessage) ||
                dbSchemasInfo == null)
            {
                preparedQueries = [];
                return false;
            }

            List<string> filledQueries;

            if (!string.IsNullOrWhiteSpace(SchemaMark) &&
                rawQuery.Contains(SchemaMark))
            {
                filledQueries = FillQueries(
                    rawQuery,
                    dbSchemasInfo,
                    out errorMessage,
                    dbMark: DatabaseMark,
                    schemaMark: SchemaMark,
                    kernelMark: KernelMark);
            }
            else
            {
                filledQueries =
                [
                    FillQuery(
                        rawQuery,
                        dbSchemasInfo.Name,
                        dbSchemasInfo.Kernel,
                        out errorMessage,
                        dbMark: DatabaseMark,
                        schemaMark: SchemaMark,
                        kernelMark: KernelMark)
                ];
            }

            preparedQueries = filledQueries;
            return filledQueries.Count > 0;
        }

        public static bool GetQueriesForAllDatabases(
            string rawQuery,
            out IEnumerable<string> preparedQueries,
            out string errorMessage)
        {
            if (!CheckArguments(
                rawQuery,
                DatabaseMark,
                SchemaMark,
                KernelMark,
                out errorMessage))
            {
                preparedQueries = [];
                return false;
            }

            List<string> filledQueries = [];

            if (!string.IsNullOrWhiteSpace(SchemaMark) &&
                rawQuery.Contains(SchemaMark))
            {
                foreach (DatabaseSchemasInfo db in SchemasConfig.Values)
                {
                    filledQueries.AddRange(FillQueries(
                        rawQuery,
                        db,
                        out _,
                        dbMark: DatabaseMark,
                        schemaMark: SchemaMark,
                        kernelMark: KernelMark));
                }
            }
            else if (!string.IsNullOrWhiteSpace(KernelMark) &&
                rawQuery.Contains(DatabaseMark))
            {
                foreach (DatabaseSchemasInfo db in SchemasConfig.Values)
                {
                    filledQueries.Add(FillQuery(
                        rawQuery,
                        db.Name,
                        db.Kernel,
                        out _,
                        dbMark: DatabaseMark,
                        schemaMark: SchemaMark,
                        kernelMark: DatabaseMark));
                }
            }
            else
            {
                filledQueries.Add(rawQuery);
            }

            preparedQueries = filledQueries;
            return filledQueries.Count > 0;
        }

        #region private

        #region FillQuery

        private static string FillQuery(
            this RawQuerySettings rawQuery,
            SchemaInfo schema,
            IMessageUnit? messageUnit = null)
        {
            if (!CheckArguments(rawQuery, schema, messageUnit))
            {
                return rawQuery;
            }

            StringBuilder preparedQueryBuilder = new(rawQuery);
            bool isKernel = schema.Kernel is null;

            if (!isKernel
                && !string.IsNullOrWhiteSpace(rawQuery.LocaleMark)
                && rawQuery.Query.Contains(rawQuery.LocaleMark))
            {
                preparedQueryBuilder.Replace(
                    rawQuery.LocaleMark,
                    schema.Name);
            }

            if (!string.IsNullOrWhiteSpace(rawQuery.KernelMark))
            {
                if (!isKernel)
                {
                    preparedQueryBuilder.Replace(
                        rawQuery.KernelMark,
                        schema.Kernel!.Name);
                }
                else
                {
                    preparedQueryBuilder.Replace(
                        rawQuery.KernelMark,
                        schema.Name);
                }
            }

            return preparedQueryBuilder.ToString();
        }

        private static IEnumerable<string> FillQueries(
            this RawQuerySettings rawQuery,
            DatabaseSchemasInfo database,
            IMessageUnit? messageUnit = null)
        {
            if (!CheckArguments(rawQuery, messageUnit: messageUnit))
            {
                return [];
            }

            List<string> preparedQueries = [];

            if (!string.IsNullOrWhiteSpace(rawQuery.LocaleMark)
                && rawQuery.Query.Contains(rawQuery.LocaleMark))
            {
                foreach (SchemaInfo schema in database.Schemas.Values)
                {
                    preparedQueries.Add(rawQuery
                        .FillQuery(schema, messageUnit));
                }
            }
            else if (!string.IsNullOrWhiteSpace(rawQuery.KernelMark)
                && rawQuery.Query.Contains(rawQuery.KernelMark))
            {
                preparedQueries.Add(rawQuery
                    .FillQuery(database.Kernel, messageUnit));
            }

            return preparedQueries;
        }

        #endregion

        private static bool CheckArguments(
            RawQuerySettings rawQuery,
            SchemaInfo? schema = null,
            IMessageUnit? messageUnit = null)
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(rawQuery))
            {
                messageUnit?.Message = "Query text is empty.";
                isValid = false;
            }

            if (schema is not null)
            {
                if (string.IsNullOrWhiteSpace(schema.Name))
                {
                    messageUnit?.Message = "Schema name is empty.";
                    isValid = false;
                }

                if (schema.Kernel is not null
                    && string.IsNullOrWhiteSpace(schema.Kernel.Name))
                {
                    messageUnit?.Message = "Kernel schema name is empty.";
                    isValid = false;
                }
            }

            return isValid;
        }

        #endregion
    }
}
