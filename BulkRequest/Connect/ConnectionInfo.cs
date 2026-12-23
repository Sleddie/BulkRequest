using BulkRequest.Config;
using CodaQue.Connect;
using CodaQue.Connect.Config;

namespace BulkRequest.Connect
{
    public class SchemasConnectionInfo : ConnectionInfo
    {
        public SchemasConnectionInfo(
            string connectionString,
            DatabaseInfo database,
            IEnumerable<StructuredSchemaInfo>? schemas = null)
            : base(connectionString)
        {
            Database = database;
            Schemas = schemas;
        }

        public SchemasConnectionInfo(ConnectionInfo source)
            : this(source.ConnectionString, source.Database)
        {
            User = source.User;
        }

        public IEnumerable<StructuredSchemaInfo>? Schemas { get; init; }
    }
}
