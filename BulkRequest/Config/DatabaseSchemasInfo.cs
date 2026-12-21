using EcoSQL.Connect.Config;
using System.Text.Json.Serialization;

namespace BulkRequest.Config
{
    internal class DatabaseSchemasInfo : DatabaseInfo, IJsonOnDeserialized
    {
        public string? KernelSchemaName { get; init; }
        public StructuredSchemaInfo? Kernel { get; init; }

        public virtual Dictionary<string, StructuredSchemaInfo> StructuredSchemas => Schemas
            .Select(p => p.Value is StructuredSchemaInfo schema
                ? schema
                : new(p.Value) { Name = p.Value.Name })
            .ToDictionary(b => b.Name);

        public override void OnDeserialized()
        {
            base.OnDeserialized();
            Kernel?.SetDatabase(this);

            foreach (SchemaInfo schema in Schemas.Values)
            {
                if (schema is StructuredSchemaInfo structuredSchema)
                    structuredSchema.Kernel = Kernel;
            }
        }
    }
}
