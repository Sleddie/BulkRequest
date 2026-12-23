using CodaQue.Connect.Config;
using System.Text.Json.Serialization;

namespace BulkRequest.Config
{
    internal class DatabaseSchemasInfo : DatabaseInfo, IJsonOnDeserialized
    {
        protected Dictionary<string, StructuredSchemaInfo> _structuredSchemas =
            new Dictionary<string, StructuredSchemaInfo>();

        public DatabaseSchemasInfo(string name, ServerInfo? server = null, IDictionary<string, StructuredSchemaInfo>? schemas = null)
            : base(
                  name,
                  server,
                  schemas?.Select(p => (SchemaInfo)p.Value).ToDictionary(b => b.Name))
        {
            if (!(schemas is null))
            {
                _structuredSchemas = new Dictionary<string, StructuredSchemaInfo>(schemas);
            }
        }

        [JsonConstructor]
        public DatabaseSchemasInfo(
            string name,
            StructuredSchemaInfo? kernel = null,
            IDictionary<string, StructuredSchemaInfo>? structuredSchemas = null,
            ServerInfo? server = null)
            :this(name, server, structuredSchemas)
        {
            Kernel = kernel;
        }

        public DatabaseSchemasInfo(DatabaseInfo source)
            : base(source.Name, source.Server, source.Schemas)
        {
            RefreshStructuredSchemas();
            DefaultSchema = source.DefaultSchema;
        }

        public string? KernelSchemaName { get; init; }
        public StructuredSchemaInfo? Kernel { get; init; }

        public virtual IDictionary<string, StructuredSchemaInfo> StructuredSchemas => _structuredSchemas;

        public void RefreshStructuredSchemas()
        {
            if (!(_schemas is null))
            {
                _structuredSchemas = _schemas
                    .Select(p => p.Value is StructuredSchemaInfo schema ? schema : new(p.Value))
                    .ToDictionary(b => b.Name);
            }
        }

        public override void OnDeserialized()
        {
            base.OnDeserialized();
            RefreshStructuredSchemas();
            Kernel?.SetDatabase(this);

            foreach (StructuredSchemaInfo schema in StructuredSchemas.Values)
            {
                schema.Kernel = Kernel;
            }
        }
    }
}
