using EcoSQL.Connect.Config;

namespace BulkRequest.Config
{
    public class StructuredSchemaInfo() : SchemaInfo
    {
        public StructuredSchemaInfo(SchemaInfo source) : this()
        {
            Name = source.Name;
            Database = source.Database;

            if (Database is DatabaseSchemasInfo databaseSchemasInfo)
            {
                Kernel = databaseSchemasInfo.Kernel;
            }
        }

        public StructuredSchemaInfo? Kernel { get; protected internal set; }

        protected internal void SetDatabase(DatabaseInfo? database) =>
            Database = database;
    }
}
