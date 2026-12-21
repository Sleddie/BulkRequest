using EcoSQL.Connect;
using EcoSQL.Connect.Config;

namespace BulkRequest.Connect
{
    public class SchemasConnectionInfo : ConnectionInfo
    {
        public SchemasConnectionInfo(
            DatabaseInfo database,
            IEnumerable<SchemaInfo>? schemas = null)
        {
            Database = database;
            Schemas = schemas;
        }

        public IEnumerable<SchemaInfo>? Schemas { get; init; }
    }
}
