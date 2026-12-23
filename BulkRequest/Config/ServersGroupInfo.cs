using System.Text.Json.Serialization;

namespace BulkRequest.Config
{
    internal class ServersGroupInfo : IJsonOnDeserialized
    {
        public required string Name { get; init; }
        public required string Provider { get; init; }
        public required Dictionary<string, ServerDatabasesInfo> Servers { get; init; }
        public Dictionary<string, DatabaseSchemasInfo> Databases { get; init; } = [];

        public void OnDeserialized()
        {
            Databases.Clear();

            foreach (ServerDatabasesInfo server in Servers.Values)
            {
                foreach (DatabaseSchemasInfo db in server.DatabasesWithSchemas.Values)
                {
                    Databases.Add(db.Name, db);
                }
            }
        }
    }
}
