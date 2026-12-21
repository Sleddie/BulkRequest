using BulkRequest.Config;
using BulkRequest.Connection;

namespace BulkRequest.Request
{
    public static partial class Request
    {
        private static bool BulkSelect<TResult>(
            string rawQueryText,
            ConnectionParams connectionParams,
            QueryData<TResult> queryData,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
            where TResult : class
        {
            string? exceptionMessage = null;

            try
            {
                ICollection<SchemasConnectionInfo>? connectionStrings = ConnectionBuilder.GetConnectionStringsInfo(
                    connectionParams,
                    resultUnit);

                if (connectionStrings == null)
                {
                    return false;
                }

                foreach (SchemasConnectionInfo connectionInfo in connectionStrings)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    IEnumerable<SchemaQueryInfo> preparedQueries = QueryBuilder.GetQueriesInfo(
                        rawQueryText,
                        connectionInfo.Database?.Name ?? "",
                        schemasName: connectionInfo.Schemas?.Select(s => s.Name),
                        messageUnit: resultUnit);

                    if (!preparedQueries.Any())
                    {
                        return false;
                    }

                    resultUnit.TotalCount += (uint)preparedQueries.Count();

                    foreach (SchemaQueryInfo queryInfo in preparedQueries)
                    {
                        Select.SelectData(
                            queryData,
                            connectionInfo.ConnectionString,
                            queryInfo.Text,
                            resultUnit,
                            commandTimeout,
                            cancellationToken,
                            queryAdditionalInfo: $"{connectionInfo.Database?.Name} [{queryInfo.Schema?.Name}]:");
                        resultUnit.Count++;
                    }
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

        private async static Task<bool> BulkSelectAsync<TResult>(
            string rawQueryText,
            ConnectionParams connectionParams,
            QueryDataAsync<TResult> queryDataAsync,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
            where TResult : class
        {
            string? exceptionMessage = null;

            try
            {
                ICollection<SchemasConnectionInfo>? connectionStrings = ConnectionBuilder.GetConnectionStringsInfo(
                    connectionParams,
                    resultUnit);

                if (connectionStrings == null)
                {
                    return false;
                }

                foreach (DataBanksConnectionInfo connectionInfo in connectionStrings)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    _ = BulkQueryAsync(
                        rawQueryText,
                        connectionInfo,
                        queryDataAsync,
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

        private async static Task<bool> BulkQueryAsync<TResult>(
            string rawQueryText,
            SchemasConnectionInfo connectionInfo,
            QueryDataAsync<TResult> queryDataAsync,
            ResultUnit<TResult> resultUnit,
            int commandTimeout,
            CancellationToken cancellationToken)
            where TResult : class
        {
            try
            {
                IAsyncEnumerable<SchemaQueryInfo> preparedQueries = await QueryBuilder.GetQueriesInfoAsync(
                    rawQueryText,
                    connectionInfo.Database?.Name ?? "",
                    schemasName: connectionInfo.Schemas?.Select(s => s.Name),
                    messageUnit: resultUnit);

                if (!await preparedQueries.AnyAsync(cancellationToken))
                {
                    return false;
                }

                resultUnit.TotalCount += (uint) await preparedQueries.CountAsync(cancellationToken);

                await foreach (SchemaQueryInfo queryInfo in preparedQueries)
                {
                    bool isSuccess = await Select.SelectDataAsync(
                        queryDataAsync,
                        connectionInfo.ConnectionString,
                        queryInfo.Text,
                        resultUnit,
                        commandTimeout,
                        cancellationToken,
                        queryAdditionalInfo: $"{connectionInfo.Database?.Name} [{queryInfo.Schema?.Name}]:");
                    resultUnit.Count++;
                }

                return true;
            }
            catch(Exception)
            {
                return false;
            }
        }
    }
}
