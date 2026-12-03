namespace LegacyIsam.Core.Files;

/// <summary>Read-only access to legacy files; optional copy to temp.</summary>
public static class LegacySourceStream
{
    public static Stream OpenRead(string path, bool copyToTemp, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("No se encontró el archivo.", path);
        }

        if (!copyToTemp)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        }

        var tempPath = Path.Combine(Path.GetTempPath(), "legacy-isam-" + Guid.NewGuid().ToString("N") + Path.GetExtension(path));
        File.Copy(path, tempPath, overwrite: true);
        return new TempCopyStream(tempPath, path);
    }

    private sealed class TempCopyStream : FileStream
    {
        private readonly string _tempPath;

        public TempCopyStream(string tempPath, string originalPath)
            : base(tempPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
        {
            _tempPath = tempPath;
            OriginalPath = originalPath;
        }

        public string OriginalPath { get; }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            try
            {
                if (File.Exists(_tempPath))
                {
                    File.Delete(_tempPath);
                }
            }
            catch
            {
                // best effort
            }
        }
    }
}