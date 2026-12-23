using BulkRequest.Connect;
using CodaQue.Request;
using System.Data.Common;

namespace BulkRequest.Command
{
    public static partial class Request
    {
        public static bool BulkSelectDataTable(
            this DbProviderFactory dbProviderFactory,
            string rawQueryText,
            ConnectionParams connectionParams,
            ResultTableUnit resultUnit,
            CancellationToken cancellationToken,
            int commandTimeout = 600) =>
            BulkSelect(
                rawQueryText,
                connectionParams,
                dbProviderFactory.QueryDataTable,
                resultUnit,
                commandTimeout,
                cancellationToken);

        public async static Task<bool> BulkSelectDataTableAsync(
            this DbProviderFactory dbProviderFactory,
            string rawQueryText,
            ConnectionParams connectionParams,
            ResultTableUnit resultUnit,
            CancellationToken cancellationToken,
            int commandTimeout = 600) =>
            await BulkSelectAsync(
                rawQueryText,
                connectionParams,
                dbProviderFactory.QueryDataTableAsync,
                resultUnit,
                commandTimeout,
                cancellationToken);
    }
}
