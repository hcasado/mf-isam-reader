namespace LegacyIsam.Core.Dictionary;

public enum FileOrganization : byte
{
    IndexedMicroFocus = 2,
    SequentialFixedCrlf = 3,
}

public sealed class TableDefinition
{
    public TableDefinition(
        string name,
        string description,
        string physicalFilePattern,
        FileOrganization organization,
        IReadOnlyList<VariantLayout> variants)
    {
        Name = name;
        Description = description;
        PhysicalFilePattern = physicalFilePattern;
        Organization = organization;
        Variants = variants;
    }

    public string Name { get; }
    public string Description { get; }
    public string PhysicalFilePattern { get; }
    public FileOrganization Organization { get; }
    public IReadOnlyList<VariantLayout> Variants { get; }

    public int MaxVariantLength => Variants.Count == 0 ? 0 : Variants.Max(v => v.RecordLength);
    public int MinVariantLength => Variants.Count == 0 ? 0 : Variants.Min(v => v.RecordLength);
}

public sealed class VariantLayout
{
    public VariantLayout(int variant, IReadOnlyList<FieldDefinition> fields)
    {
        Variant = variant;
        Fields = fields;
        RecordLength = fields.Count == 0 ? 0 : fields.Max(f => f.Offset + f.Length);
    }

    public int Variant { get; }
    public IReadOnlyList<FieldDefinition> Fields { get; }
    public int RecordLength { get; }

    public FieldDefinition? FindVariantSelectorField()
    {
        foreach (var f in Fields)
        {
            if (f.Name is "TIPOREG" or "TIPOREGISTRO" or "DATIPOPARAM")
            {
                return f;
            }
        }

        return null;
    }
}