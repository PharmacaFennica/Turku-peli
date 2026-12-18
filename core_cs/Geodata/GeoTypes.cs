using System;
using Godot;

namespace ProjektAura.Core.Geodata;

/// <summary>
/// Double-precision ETRS89 / TM35FIN (EPSG:3067) planar coordinates in metres.
/// </summary>
public readonly record struct Epsg3067Point(double E, double N);

/// <summary>
/// Double-precision local 2D world coordinates in metres relative to the Turku origin (X east, Z south).
/// </summary>
public readonly record struct LocalWorldPoint2D(double X, double Z);

/// <summary>
/// Double-precision local 3D world coordinates with N2000 height (HeightM) strictly separated
/// from architectural storey index (FloorLevel -1..2).
/// </summary>
public readonly record struct LocalWorldPoint3D(double X, double HeightM, double Z, int FloorLevel = 0)
{
    public const int MinFloorLevel = -1;
    public const int MaxFloorLevel = 2;

    public bool HasValidFloorLevel => FloorLevel >= MinFloorLevel && FloorLevel <= MaxFloorLevel;

    public Vector3 ToVector3() => new((float)X, (float)HeightM, (float)Z);
}

/// <summary>
/// 150 x 150 m sparse chunk grid identifier using floor division so negative coordinates
/// index consistently across zero without gaps or off-by-one symmetry bugs.
/// </summary>
public readonly record struct ChunkId(int X, int Z)
{
    public string Key => $"c_{X}_{Z}";

    public static ChunkId FromLocalPosition(
        double x,
        double z,
        double chunkSizeM = 150.0,
        double originX = 0.0,
        double originZ = 0.0)
    {
        int cx = (int)Math.Floor((x - originX) / chunkSizeM);
        int cz = (int)Math.Floor((z - originZ) / chunkSizeM);
        return new ChunkId(cx, cz);
    }

    public int ChebyshevDistanceTo(ChunkId other)
    {
        return Math.Max(Math.Abs(X - other.X), Math.Abs(Z - other.Z));
    }

    public ChunkId[] Get3x3Neighborhood()
    {
        var result = new ChunkId[9];
        int idx = 0;
        for (int dz = -1; dz <= 1; dz++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                result[idx++] = new ChunkId(X + dx, Z + dz);
            }
        }
        return result;
    }

    public override string ToString() => Key;
}
