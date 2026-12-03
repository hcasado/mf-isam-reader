using LegacyIsam.Core.Files;

namespace LegacyIsam.Core.Export;

public sealed class FacFileLoadMetrics
{
    public FacFileLoadMetrics(FacScanStatistics scan)
    {
        Scan = scan;
    }

    public FacScanStatistics Scan { get; }

    public int Leidos => Scan.Normal + Scan.Reduced;

    public int Borrados => Scan.Deleted;

    public int Sistema => Scan.System;
}