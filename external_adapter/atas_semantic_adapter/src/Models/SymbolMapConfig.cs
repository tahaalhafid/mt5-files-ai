using System.Text.Json.Serialization;

namespace AtasSemanticAdapter.Models;

public sealed class SymbolMapConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_SYMBOL_MAP_V1";

    [JsonPropertyName("mappings")]
    public List<SymbolMappingItem> Mappings { get; set; } = new();
}

public sealed class SymbolMappingItem
{
    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;
}
