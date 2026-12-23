using CodaQue.Connect.Config;
using System.Text.Json.Serialization;

namespace BulkRequest.Config
{
    public class StructuredSchemaInfo : SchemaInfo
    {
        private DatabaseSchemasInfo? _databaseWithSchemas;

        [JsonConstructor]
        public StructuredSchemaInfo(string name, DatabaseInfo? database = null)
            : base(name, database)
        {
            RefreshDatabaseWithSchemas();
        }

        public StructuredSchemaInfo(SchemaInfo source)
            : this(source.Name, source.Database)
        {
            if (!(DatabaseWithSchemas is null))
            {
                Kernel = DatabaseWithSchemas.Kernel;
            }
        }

        internal DatabaseSchemasInfo? DatabaseWithSchemas => _databaseWithSchemas;

        public StructuredSchemaInfo? Kernel { get; protected internal set; }

        public void RefreshDatabaseWithSchemas()
        {
            if (!(_database is null))
            {
                _databaseWithSchemas = _database is DatabaseSchemasInfo db ? db : new(_database);
            }
        }

        internal void SetDatabase(DatabaseSchemasInfo? database)
        {
            _database = database;
            _databaseWithSchemas = database;
        }
    }
}
