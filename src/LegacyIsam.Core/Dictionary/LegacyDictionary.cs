namespace LegacyIsam.Core.Dictionary;

public sealed class LegacyDictionary
{
    public LegacyDictionary(IReadOnlyList<TableDefinition> tables)
    {
        Tables = tables;
        TablesByName = tables.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<TableDefinition> Tables { get; }
    public IReadOnlyDictionary<string, TableDefinition> TablesByName { get; }

    public TableDefinition? FindByPhysicalFileName(string fileNameWithoutExtension) =>
        Tables.FirstOrDefault(t => FileNameMatcher.Matches(t.PhysicalFilePattern, fileNameWithoutExtension));
}