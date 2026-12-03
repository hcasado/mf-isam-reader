namespace LegacyIsam.Core.Configuration;

public sealed class LegacyIsamSettings
{
    public OrigenSettings Origen { get; set; } = new();
    public DestinoSettings Destino { get; set; } = new();
    public FiltroSettings Filtro { get; set; } = new();
    public OpcionesSettings Opciones { get; set; } = new();
}

public sealed class OrigenSettings
{
    public string Carpeta { get; set; } = "";
    public bool CopiarATemp { get; set; }
    public int Encoding { get; set; } = 850;
}

public sealed class DestinoSettings
{
    public string ConnectionString { get; set; } = "";
    public string Esquema { get; set; } = "legacy";
    public string Modo { get; set; } = "Recrear";
    public int BatchSize { get; set; } = 10_000;
}

public sealed class FiltroSettings
{
    public List<string> Tablas { get; set; } = [];
    public List<string> Periodos { get; set; } = [];
    public bool ExcluirFillers { get; set; } = true;
}

public sealed class OpcionesSettings
{
    public bool UnificarPeriodos { get; set; } = true;
    public bool UnificarVariantes { get; set; }
    public bool Tipo1ComoTexto { get; set; } = true;
    public bool ExportarDesconocidos { get; set; }
    public bool Estricto { get; set; }
    public string? LayoutsExtraPath { get; set; }
    public bool ExportarRechazosCsv { get; set; } = true;
}