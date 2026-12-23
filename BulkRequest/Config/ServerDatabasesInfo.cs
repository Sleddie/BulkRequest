using CodaQue.Connect.Config;
using System.Text.Json.Serialization;

namespace BulkRequest.Config
{
    internal class ServerDatabasesInfo : ServerInfo, IJsonOnDeserialized
    {
        protected Dictionary<string, DatabaseSchemasInfo> _databasesWithSchemas =
            new Dictionary<string, DatabaseSchemasInfo>();

        public ServerDatabasesInfo(string host, int? port = null, IDictionary<string, DatabaseSchemasInfo>? databases = null)
            : base(
                  host,
                  port,
                  databases?.Select(p => (DatabaseInfo)p.Value).ToDictionary(b => b.Name))
        {
            if (!(databases is null))
            {
                _databasesWithSchemas = new Dictionary<string, DatabaseSchemasInfo>(databases);
            }
        }

        [JsonConstructor]
        public ServerDatabasesInfo(
            string host,
            int? port = null,
            string name = "",
            DatabaseInfo? serviceDatabase = null,
            IDictionary<string, DatabaseSchemasInfo>? databasesWithSchemas = null)
            : this (host, port, databasesWithSchemas)
        {
            Name = name;
            ServiceDatabase = serviceDatabase;
        }

        public ServerDatabasesInfo(ServerInfo source)
            : base(source.Host, source.Port, source.Databases)
        {
            RefreshDatabasesWithSchemas();
            Name = source.Name;
            ServiceDatabase = source.ServiceDatabase;
        }

        public virtual IDictionary<string, DatabaseSchemasInfo> DatabasesWithSchemas => _databasesWithSchemas;

        public void RefreshDatabasesWithSchemas()
        {
            if (!(_databases is null))
            {
                _databasesWithSchemas = _databases
                    .Select(p => p.Value is DatabaseSchemasInfo db ? db : new(p.Value))
                    .ToDictionary(b => b.Name);
            }
        }

        public override void OnDeserialized()
        {
            base.OnDeserialized();
            RefreshDatabasesWithSchemas();
        }
    }
}
