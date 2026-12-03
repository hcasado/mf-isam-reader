using LegacyIsam.Core.Configuration;
using LegacyIsam.Core.Dictionary;
using LegacyIsam.Core.Export;
using LegacyIsam.Core.Files;
using LegacyIsam.SqlServer;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.CommandLine;
using System.Text;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var settings = configuration.Get<LegacyIsamSettings>() ?? new LegacyIsamSettings();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(Path.Combine("artifacts", "logs", "legacy-isam-.log"), rollingInterval: RollingInterval.Day)
    .CreateLogger();

var root = new RootCommand("Exportador de archivos .fac Micro Focus COBOL a SQL Server");
var configOption = new Option<FileInfo?>("--config", "Ruta a appsettings.json");

var diccionario = new Command("diccionario", "Lista tablas y variantes del diccionario");
diccionario.SetHandler(() =>
{
    var dict = new DictionaryLoader().Load(settings.Origen.Carpeta, settings.Origen.CopiarATemp);
    foreach (var t in dict.Tables.OrderBy(t => t.Name))
    {
        Console.WriteLine($"{t.Name} ({t.Organization}) -> {t.PhysicalFilePattern} variantes={t.Variants.Count} maxlen={t.MaxVariantLength}");
        foreach (var v in t.Variants)
        {
            Console.WriteLine($"  v{v.Variant}: {v.RecordLength} bytes");
        }
    }
});

var inspeccionar = new Command("inspeccionar", "Inspecciona un archivo .fac");
var archivoArg = new Argument<string>("archivo", "Nombre o ruta del .fac");
inspeccionar.AddArgument(archivoArg);
inspeccionar.SetHandler((string archivo) =>
{
    var path = Path.IsPathRooted(archivo) ? archivo : Path.Combine(settings.Origen.Carpeta, archivo);
    using var stream = LegacySourceStream.OpenRead(path, settings.Origen.CopiarATemp);
    var idx = new IndexedFacReader();
    if (idx.IsIndexedFile(stream))
    {
        stream.Position = 0;
        var header = idx.ReadHeader(stream);
        var stats = new FacScanStatistics();
        var count = idx.EnumerateRecords(stream, header, stats).Count(r => r.IsExportable);
        Console.WriteLine($"Indexado maxlen={header.MaxRecordLength} minlen={header.MinRecordLength} exportables={count}");
        Console.WriteLine(stats);
    }
    else
    {
        Console.WriteLine("Secuencial (sin 30 7E)");
    }
}, archivoArg);

var ddl = new Command("ddl", "Genera script DDL");
var ddlOut = new Option<FileInfo?>("--salida", "Archivo .sql de salida");
ddl.AddOption(ddlOut);
ddl.SetHandler((FileInfo? salida) =>
{
    var dict = new DictionaryLoader().Load(settings.Origen.Carpeta, settings.Origen.CopiarATemp);
    var targets = SelectTargets(dict, settings);
    var sql = new SqlExportService().GenerateDdlScript(settings, targets);
    if (salida == null)
    {
        Console.WriteLine(sql);
    }
    else
    {
        Directory.CreateDirectory(salida.DirectoryName!);
        File.WriteAllText(salida.FullName, sql, Encoding.UTF8);
    }
}, ddlOut);

var exportar = new Command("exportar", "DDL + carga SqlBulkCopy");
exportar.SetHandler(async () =>
{
    var dict = new DictionaryLoader().Load(settings.Origen.Carpeta, settings.Origen.CopiarATemp);
    var engine = new FacExportEngine();
    var sql = new SqlExportService();
    var targets = SelectTargets(dict, settings);
    await sql.EnsureSchemaAsync(settings, targets, CancellationToken.None);
    foreach (var fac in Directory.EnumerateFiles(settings.Origen.Carpeta, "*.fac"))
    {
        var name = Path.GetFileNameWithoutExtension(fac);
        var table = dict.FindByPhysicalFileName(name);
        if (table == null)
        {
            Log.Warning("Sin diccionario: {File}", name);
            continue;
        }

        if (settings.Filtro.Tablas.Count > 0 && !settings.Filtro.Tablas.Any(t => table.Name.StartsWith(t.TrimEnd('#'), StringComparison.OrdinalIgnoreCase)))
        {
            continue;
        }

        var (period, periodDate) = FileNameMatcher.ExtractPeriod(table.PhysicalFilePattern, name);
        if (settings.Filtro.Periodos.Count > 0 && period != null && !settings.Filtro.Periodos.Contains(period))
        {
            continue;
        }

        var stats = new FacScanStatistics();
        var rejects = new List<RejectEntry>();
        var rows = engine.ReadFile(fac, table, period, periodDate, settings, stats, rejects, CancellationToken.None).ToList();
        if (rows.Count == 0)
        {
            continue;
        }

        var variant = table.Variants.First(v => v.Variant == rows[0].Variant);
        var tableName = ExportTableName.GetSqlTableName(table, variant, settings.Opciones);
        var columns = rows[0].Columns.Keys.ToList();
        await sql.BulkInsertAsync(settings.Destino.ConnectionString, settings.Destino.Esquema, tableName, columns, rows, settings.Destino.BatchSize, CancellationToken.None);
        Log.Information("Cargado {Count} filas de {File} en {Table}", rows.Count, name, tableName);
    }
});

var csv = new Command("csv", "Exporta a CSV sin SQL");
var csvOut = new Option<DirectoryInfo>("--salida", () => new DirectoryInfo("artifacts/csv"));
csv.AddOption(csvOut);
csv.SetHandler((DirectoryInfo salida) =>
{
    Directory.CreateDirectory(salida.FullName);
    Log.Information("CSV aún no implementado en esta versión inicial; use exportar o inspeccionar.");
}, csvOut);

root.AddCommand(diccionario);
root.AddCommand(inspeccionar);
root.AddCommand(ddl);
root.AddCommand(exportar);
root.AddCommand(csv);
root.AddOption(configOption);

return await root.InvokeAsync(args);

static List<(TableDefinition Table, VariantLayout Variant)> SelectTargets(LegacyDictionary dict, LegacyIsamSettings settings)
{
    var result = new List<(TableDefinition, VariantLayout)>();
    foreach (var table in dict.Tables)
    {
        if (settings.Filtro.Tablas.Count > 0 && !settings.Filtro.Tablas.Any(f => string.Equals(f, table.Name, StringComparison.OrdinalIgnoreCase)))
        {
            continue;
        }

        if (settings.Opciones.UnificarVariantes)
        {
            result.Add((table, table.Variants.OrderByDescending(v => v.RecordLength).First()));
        }
        else
        {
            foreach (var v in table.Variants)
            {
                result.Add((table, v));
            }
        }
    }

    return result;
}