namespace LegacyIsam.Core.Decoding;

public sealed class DecodeOptions
{
    public int EncodingCodePage { get; set; } = 850;
    public bool ExcludeFillers { get; set; } = true;
    public bool Tipo1ComoTexto { get; set; } = true;
    public bool Estricto { get; set; }
    public bool SignedBinaryType4 { get; set; } = true;
    public bool UseNvarchar { get; set; }
}