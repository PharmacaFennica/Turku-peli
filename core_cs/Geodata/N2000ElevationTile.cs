using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

namespace ProjektAura.Core.Geodata;

/// <summary>
/// Chunk-aligned N2000 elevation grid supporting bilinear sampling and offline MML ASCII Grid import.
/// </summary>
public sealed class N2000ElevationTile
{
    public ChunkId Chunk { get; }
    public double MinX { get; }
    public double MinZ { get; }
    public double ChunkSizeM { get; }
    public double GridStepM { get; }
    public int GridWidth { get; }
    public int GridHeight { get; }
    public double MinHeightM { get; }
    public double MaxHeightM { get; }
    public double UncertaintyM { get; }
    public string SourceId { get; }
    private readonly double[] _heightsM;

    public N2000ElevationTile(ChunkId chunk, GeoCoordinateContract contract, ElevationTileDto dto)
    {
        if (dto.VerticalDatum != "N2000")
            throw new InvalidOperationException($"Elevation tile for {chunk.Key} has non-N2000 datum '{dto.VerticalDatum}'.");
        if (dto.GridWidth < 2 || dto.GridHeight < 2)
            throw new InvalidOperationException($"Elevation tile for {chunk.Key} grid dimensions must be >= 2.");
        if (dto.HeightsM.Count != dto.GridWidth * dto.GridHeight)
            throw new InvalidOperationException($"Elevation tile for {chunk.Key} heights count mismatch.");

        Chunk = chunk;
        ChunkSizeM = contract.ChunkSizeM;
        contract.GetChunkWorldBounds(chunk, out double minX, out _, out double minZ, out _);
        MinX = minX;
        MinZ = minZ;
        GridStepM = dto.GridStepM;
        GridWidth = dto.GridWidth;
        GridHeight = dto.GridHeight;
        MinHeightM = dto.MinHeightM;
        MaxHeightM = dto.MaxHeightM;
        UncertaintyM = dto.UncertaintyM;
        SourceId = dto.SourceId;
        _heightsM = dto.HeightsM.ToArray();
    }

    public double GetVertexHeight(int ix, int iz)
    {
        int clampedX = Math.Clamp(ix, 0, GridWidth - 1);
        int clampedZ = Math.Clamp(iz, 0, GridHeight - 1);
        return _heightsM[clampedZ * GridWidth + clampedX];
    }

    public double SampleHeightN2000(double worldX, double worldZ)
    {
        double fx = Math.Clamp((worldX - MinX) / GridStepM, 0.0, GridWidth - 1);
        double fz = Math.Clamp((worldZ - MinZ) / GridStepM, 0.0, GridHeight - 1);

        int x0 = (int)Math.Floor(fx);
        int z0 = (int)Math.Floor(fz);
        int x1 = Math.Min(x0 + 1, GridWidth - 1);
        int z1 = Math.Min(z0 + 1, GridHeight - 1);

        double tx = fx - x0;
        double tz = fz - z0;

        double h00 = _heightsM[z0 * GridWidth + x0];
        double h10 = _heightsM[z0 * GridWidth + x1];
        double h01 = _heightsM[z1 * GridWidth + x0];
        double h11 = _heightsM[z1 * GridWidth + x1];

        double h0 = h00 + (h10 - h00) * tx;
        double h1 = h01 + (h11 - h01) * tx;
        return h0 + (h1 - h0) * tz;
    }

    /// <summary>
    /// Samples an ESRI ASCII Grid (.asc, EPSG:3067, N2000, such as MML Korkeusmalli 2 m / 10 m)
    /// onto a chunk-aligned N2000ElevationTile when provided offline.
    /// </summary>
    public static N2000ElevationTile LoadFromEsriAsciiGrid(
        string path,
        ChunkId chunk,
        GeoCoordinateContract contract,
        double targetGridStepM = 10.0)
    {
        if (!FileAccess.FileExists(path))
            throw new System.IO.FileNotFoundException($"ASCII Grid DEM not found: {path}");

        string text = FileAccess.GetFileAsString(path);
        string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var headers = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        int dataStartLine = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
            {
                headers[parts[0]] = val;
                dataStartLine = i + 1;
            }
            else
            {
                break;
            }
        }

        int ncols = (int)headers["ncols"];
        int nrows = (int)headers["nrows"];
        double xll = headers.TryGetValue("xllcorner", out double xllc) ? xllc : headers["xllcenter"] - headers["cellsize"] * 0.5;
        double yll = headers.TryGetValue("yllcorner", out double yllc) ? yllc : headers["yllcenter"] - headers["cellsize"] * 0.5;
        double cellsize = headers["cellsize"];
        double nodata = headers.GetValueOrDefault("nodata_value", -9999.0);

        var grid = new double[nrows * ncols];
        int cursor = 0;
        for (int i = dataStartLine; i < lines.Length && cursor < grid.Length; i++)
        {
            string[] tokens = lines[i].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            foreach (string tok in tokens)
            {
                if (cursor >= grid.Length) break;
                grid[cursor++] = double.Parse(tok, CultureInfo.InvariantCulture);
            }
        }

        int samplesPerAxis = (int)Math.Round(contract.ChunkSizeM / targetGridStepM) + 1;
        var heights = new List<double>(samplesPerAxis * samplesPerAxis);
        contract.GetChunkWorldBounds(chunk, out double minX, out _, out double minZ, out _);

        double minH = double.PositiveInfinity;
        double maxH = double.NegativeInfinity;

        for (int iz = 0; iz < samplesPerAxis; iz++)
        {
            double wz = minZ + iz * targetGridStepM;
            for (int ix = 0; ix < samplesPerAxis; ix++)
            {
                double wx = minX + ix * targetGridStepM;
                Epsg3067Point pt = contract.LocalToEpsg3067(wx, wz);
                double colF = Math.Clamp((pt.E - xll) / cellsize - 0.5, 0.0, ncols - 1.0);
                double rowFromBottom = Math.Clamp((pt.N - yll) / cellsize - 0.5, 0.0, nrows - 1.0);
                double rowF = (nrows - 1.0) - rowFromBottom;

                int c0 = (int)Math.Floor(colF);
                int r0 = (int)Math.Floor(rowF);
                int c1 = Math.Min(c0 + 1, ncols - 1);
                int r1 = Math.Min(r0 + 1, nrows - 1);

                double h00 = grid[r0 * ncols + c0];
                double h10 = grid[r0 * ncols + c1];
                double h01 = grid[r1 * ncols + c0];
                double h11 = grid[r1 * ncols + c1];
                double h = Math.Abs(h00 - nodata) < 0.01 ? 0.0 :
                    (h00 + (h10 - h00) * (colF - c0)) * (1.0 - (rowF - r0)) +
                    (h01 + (h11 - h01) * (colF - c0)) * (rowF - r0);

                heights.Add(h);
                minH = Math.Min(minH, h);
                maxH = Math.Max(maxH, h);
            }
        }

        return new N2000ElevationTile(chunk, contract, new ElevationTileDto
        {
            VerticalDatum = "N2000",
            SourceId = "mml_ascii_grid",
            GridStepM = targetGridStepM,
            GridWidth = samplesPerAxis,
            GridHeight = samplesPerAxis,
            MinHeightM = minH,
            MaxHeightM = maxH,
            UncertaintyM = 0.30,
            HeightsM = heights
        });
    }
}
