using BulkRequest.Config;
using EcoSQL.Request;

namespace BulkRequest.Command
{
    public class SchemaQueryInfo : QueryInfo
    {
        public StructuredSchemaInfo? Schema { get; set; }
    }
}
