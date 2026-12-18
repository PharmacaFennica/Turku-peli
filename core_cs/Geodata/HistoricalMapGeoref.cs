using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace ProjektAura.Core.Geodata;

/// <summary>
/// Double-precision 2D affine georeferencing model for historical Turku city plans
/// (e.g. Mercator 1913–1914) aligned to the EPSG:3067 / Auransilta coordinate contract.
/// </summary>
public sealed class HistoricalMapGeoref
{
    public HistoricalMapGeorefDto Raw { get; }
    public string MapId => Raw.MapId;
    public string ImageResourcePath => Raw.ImageResourcePath;
    public int ImageWidthPx => Raw.ImageWidthPx;
    public int ImageHeightPx => Raw.ImageHeightPx;
    public double RmseM => Raw.RmseM;
    public double MaxResidualM => Raw.MaxResidualM;
    public double PixelScaleXM => Raw.PixelScaleXM;
    public double PixelScaleYM => Raw.PixelScaleYM;
    public double NorthClockwiseFromImageUpDeg => Raw.NorthClockwiseFromImageUpDeg;
    public IReadOnlyList<MapGcpDto> GroundControlPoints => Raw.GroundControlPoints;

    public HistoricalMapGeoref(HistoricalMapGeorefDto dto)
    {
        Raw = dto ?? throw new ArgumentNullException(nameof(dto));
        if (dto.Crs != "EPSG:3067")
            throw new InvalidOperationException($"Unsupported map CRS '{dto.Crs}'; expected 'EPSG:3067'.");
        if (dto.ImageWidthPx <= 0 || dto.ImageHeightPx <= 0)
            throw new InvalidOperationException("Historical map image dimensions must be positive.");
    }

    public static HistoricalMapGeoref LoadFromResource(string resPath)
    {
        if (!FileAccess.FileExists(resPath))
            throw new System.IO.FileNotFoundException($"Historical map georef resource not found: {resPath}");
        string raw = FileAccess.GetFileAsString(resPath);
        var dto = JsonSerializer.Deserialize<HistoricalMapGeorefDto>(raw)
            ?? throw new InvalidOperationException($"Failed to deserialize historical map georef: {resPath}");
        return new HistoricalMapGeoref(dto);
    }

    public Epsg3067Point PixelToEpsg3067(double px, double py)
    {
        AffinePixelToEpsg3067Dto f = Raw.AffinePixelToEpsg3067;
        double e = f.EPx * px + f.EPy * py + f.EOffset;
        double n = f.NPx * px + f.NPy * py + f.NOffset;
        return new Epsg3067Point(e, n);
    }

    public (double Px, double Py) Epsg3067ToPixel(double e, double n)
    {
        AffineEpsg3067ToPixelDto inv = Raw.AffineEpsg3067ToPixel;
        double px = inv.PxE * e + inv.PxN * n + inv.PxOffset;
        double py = inv.PyE * e + inv.PyN * n + inv.PyOffset;
        return (px, py);
    }

    public LocalWorldPoint2D PixelToLocal(double px, double py, GeoCoordinateContract contract)
    {
        Epsg3067Point en = PixelToEpsg3067(px, py);
        return contract.Epsg3067ToLocal(en.E, en.N);
    }

    public (double Px, double Py) LocalToPixel(double localX, double localZ, GeoCoordinateContract contract)
    {
        Epsg3067Point en = contract.LocalToEpsg3067(localX, localZ);
        return Epsg3067ToPixel(en.E, en.N);
    }

    public (double U, double V) LocalToTextureUv(double localX, double localZ, GeoCoordinateContract contract)
    {
        var (px, py) = LocalToPixel(localX, localZ, contract);
        return ((px + 0.5) / ImageWidthPx, (py + 0.5) / ImageHeightPx);
    }

    public bool IsPixelInBounds(double px, double py)
    {
        return px >= 0.0 && px <= ImageWidthPx - 1 && py >= 0.0 && py <= ImageHeightPx - 1;
    }
}
