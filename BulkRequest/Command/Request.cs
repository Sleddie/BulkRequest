using BulkRequest.Config;
using BulkRequest.Connection;

namespace BulkRequest.Request
{
    public static class Request
    {
        /// <summary>Метод генерирует перечень одиночных запросов по переданному шаблону
        /// и выполняет их по сгенерированному перечню подключений к БД.</summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="rawQueryText">"Сырой" шаблон одиночного запроса.</param>
        /// <param name="connectionParams">Объект с параметрами генерации строк подключений.</param>
        /// <param name="requestFromDb">Метод, выполняющий запрос к БД.</param>
        /// <param name="resultUnit">Универсальный контейнер получения результатов операций</param>
        /// <param name="commandTimeout"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private static bool SafeRequest<TResult>(
            string rawQueryText,
            ConnectionParams connectionParams,
            RequestFunc<TResult> requestFromDb,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            string? exceptionMessage = null;

            try
            {
                ICollection<SchemasConnectionInfo>? connectionStrings = Connection.GetConnectionStringsInfo(
                    connectionParams,
                    resultUnit);

                if (connectionStrings == null)
                {
                    return false;
                }

                bool receivedAtLeastOne = false;

                foreach (SchemasConnectionInfo connectionInfo in connectionStrings)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    receivedAtLeastOne |= RunRawRequest(
                        rawQueryText,
                        connectionInfo,
                        QueryBuilder.GetQueriesInfo,
                        requestFromDb,
                        out _,
                        resultUnit,
                        commandTimeout,
                        cancellationToken);
                }

                return receivedAtLeastOne;
            }
            catch (OperationCanceledException)
            {
                exceptionMessage = $"Выполнение запроса прервано.";
                return false;
            }
            catch (Exception? ex)
            {
                exceptionMessage = "Ошибка при инициализации запроса: ";

                while (ex is not null)
                {
                    exceptionMessage += $"{Environment.NewLine}\t{ex.Message}";
                    ex = ex.InnerException;
                }

                return false;
            }
            finally
            {
                if (exceptionMessage is not null)
                    resultUnit.Message = exceptionMessage + Environment.NewLine;
            }
        }

        /// <summary>Метод генерирует перечень одиночных запросов по переданному шаблону
        /// и асинхронно без ожидания запускает их выполение
        /// по сгенерированному перечню подключений к БД.</summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="rawQueryText">"Сырой" шаблон одиночного запроса.</param>
        /// <param name="connectionParams">Объект с параметрами генерации строк подключений.</param>
        /// <param name="requestFromDb">Метод, выполняющий запрос к БД.</param>
        /// <param name="resultUnit">Универсальный контейнер получения результатов операций</param>
        /// <param name="commandTimeout"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async static Task<bool> SafeRequestAsync<TResult>(
            string rawQueryText,
            ConnectionParams connectionParams,
            RequestFuncAsync<TResult> requestFromDb,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            string? exceptionMessage = null;

            try
            {
                ICollection<SchemasConnectionInfo>? connectionStrings = Connection.GetConnectionStringsInfo(
                    connectionParams,
                    resultUnit);

                if (connectionStrings == null)
                {
                    return false;
                }

                foreach (SchemasConnectionInfo connectionInfo in connectionStrings)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    _ = RunRawRequestAsync(
                        rawQueryText,
                        connectionInfo,
                        QueryBuilder.GetQueriesInfoAsync,
                        requestFromDb,
                        resultUnit,
                        commandTimeout,
                        cancellationToken);
                }

                return true;
            }
            catch (OperationCanceledException)
            {
                exceptionMessage = "Выполнение запроса прервано.";
                return false;
            }
            catch (Exception? ex)
            {
                exceptionMessage =
                    "Ошибка при инициализации запроса: ";

                while (ex is not null)
                {
                    exceptionMessage += $"{Environment.NewLine}\t{ex.Message}";
                    ex = ex.InnerException;
                }

                return false;
            }
            finally
            {
                if (exceptionMessage is not null)
                    resultUnit.Message = exceptionMessage + Environment.NewLine;
            }
        }

        private static bool RunRawRequest<TResult>(
            string rawQueryText,
            SchemasConnectionInfo connectionInfo,
            QueryInfoBuilderFunc buildQueries,
            RequestFunc<TResult> requestFromDb,
            out TResult? result,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            int queriesCount = 0;

            try
            {
                IEnumerable<SchemaQueryInfo> preparedQueries = buildQueries(
                    rawQueryText,
                    connectionInfo.Database?.Name ?? "",
                    schemas: connectionInfo.Schemas?.Select(s => s.Name),
                    messageUnit: resultUnit);

                if (!preparedQueries.Any())
                {
                    result = default;
                    return false;
                }

                queriesCount = preparedQueries.Count();
                resultUnit.TotalCount += (uint)queriesCount;
                result = default;

                foreach (SchemaQueryInfo queryInfo in preparedQueries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    resultUnit.Message = $"Запрос к БД {connectionInfo.Database?.Name} [{queryInfo.Schema?.Name}]:";
                    requestFromDb(
                        queryInfo,
                        connectionInfo,
                        out result,
                        resultUnit,
                        commandTimeout,
                        cancellationToken);
                }

                return true;
            }
            catch (OperationCanceledException)
            {
                resultUnit.Count += (uint)queriesCount;
                resultUnit.Message = $"{connectionInfo.Database.Name}: " +
                    $"выполнение запроса прервано.{Environment.NewLine}";
                result = default;
                return false;
            }
        }

        private async static Task RunRawRequestAsync<TResult>(
            string rawQueryText,
            SchemasConnectionInfo connectionInfo,
            QueryBuilderFuncAsync buildQueries,
            RequestFuncAsync<TResult> requestFromDb,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
        {
            int queriesCount = 0;

            try
            {
                IAsyncEnumerable<SchemaQueryInfo> preparedQueries = await buildQueries(
                    rawQueryText,
                    connectionInfo.Database?.Name ?? "",
                    schemas: connectionInfo.Schemas?.Select(s => s.Name),
                    messageUnit: resultUnit);

                if (!await preparedQueries.AnyAsync(cancellationToken))
                {
                    resultUnit.Result = default;
                }

                queriesCount = await preparedQueries.CountAsync(cancellationToken);
                resultUnit.TotalCount += (uint)queriesCount;

                await foreach (SchemaQueryInfo queryInfo in preparedQueries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    await requestFromDb(
                        queryInfo,
                        connectionInfo,
                        resultUnit,
                        commandTimeout,
                        cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                resultUnit.Count += (uint)queriesCount;
                resultUnit.Message = $"{connectionInfo.Database?.Name}: " +
                    $"выполнение запроса прервано.{Environment.NewLine}";
            }
        }

        private delegate IEnumerable<SchemaQueryInfo> QueryInfoBuilderFunc(
            string rawQueryText,
            string databaseName,
            IEnumerable<string>? schemas = null,
            IMessageUnit? messageUnit = null);
        private delegate bool RequestFunc<TResult>(
            SchemaQueryInfo queryInfo,
            SchemasConnectionInfo connectionInfo,
            out TResult? result,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken);

        private delegate Task<IAsyncEnumerable<SchemaQueryInfo>> QueryBuilderFuncAsync(
            string rawQueryText,
            string databaseName,
            IEnumerable<string>? schemas = null,
            IMessageUnit? messageUnit = null);
        private delegate Task RequestFuncAsync<TResult>(
            SchemaQueryInfo queryInfo,
            SchemasConnectionInfo connectionInfo,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken);
    }
}
