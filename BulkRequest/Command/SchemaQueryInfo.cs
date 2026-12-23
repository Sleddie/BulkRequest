using BulkRequest.Config;
using CodaQue.Request;

namespace BulkRequest.Command
{
    public class SchemaQueryInfo : QueryInfo
    {
        public SchemaQueryInfo(string text) : base(text) { }

        public SchemaQueryInfo(QueryInfo source)
            : this(source.Text)
        {
            CommandTimeout = source.CommandTimeout;
            CancellationToken = source.CancellationToken;
        }

        public StructuredSchemaInfo? Schema { get; set; }
    }
}
