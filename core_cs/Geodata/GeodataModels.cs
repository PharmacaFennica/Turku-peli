using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProjektAura.Core.Geodata;

public sealed class GeodataContractDto
{
    [JsonPropertyName("schema_version")] public int SchemaVersion { get; set; }
    [JsonPropertyName("crs")] public string Crs { get; set; } = "";
    [JsonPropertyName("crs_name")] public string CrsName { get; set; } = "";
    [JsonPropertyName("vertical_datum")] public string VerticalDatum { get; set; } = "";
    [JsonPropertyName("scale_meters_per_unit")] public double ScaleMetersPerUnit { get; set; } = 1.0;
    [JsonPropertyName("chunk_size_m")] public double ChunkSizeM { get; set; } = 150.0;
    [JsonPropertyName("origin")] public GeodataOriginDto Origin { get; set; } = new();
    [JsonPropertyName("water_surface_n2000_m")] public double? WaterSurfaceN2000M { get; set; }
    [JsonPropertyName("water_surface_reference_estimate_m")] public double WaterSurfaceReferenceEstimateM { get; set; }
    [JsonPropertyName("water_surface_note")] public string WaterSurfaceNote { get; set; } = "";
    [JsonPropertyName("historical_map_georef_path")] public string? HistoricalMapGeorefPath { get; set; }
    [JsonPropertyName("world_map_bounds_local_xz")] public BoundsXzDto WorldMapBoundsLocalXz { get; set; } = new();
    [JsonPropertyName("control_points")] public List<ControlPointDto> ControlPoints { get; set; } = new();
}

public sealed class GeodataOriginDto
{
    [JsonPropertyName("landmark")] public string Landmark { get; set; } = "";
    [JsonPropertyName("method")] public string Method { get; set; } = "";
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("source_feature_ids")] public List<string> SourceFeatureIds { get; set; } = new();
    [JsonPropertyName("e0")] public double E0 { get; set; }
    [JsonPropertyName("n0")] public double N0 { get; set; }
    [JsonPropertyName("central_deck_94155143_e")] public double CentralDeckE { get; set; }
    [JsonPropertyName("central_deck_94155143_n")] public double CentralDeckN { get; set; }
    [JsonPropertyName("central_deck_offset_uncertainty_m")] public double CentralDeckOffsetUncertaintyM { get; set; }
}

public sealed class BoundsXzDto
{
    [JsonPropertyName("min_x")] public double MinX { get; set; }
    [JsonPropertyName("max_x")] public double MaxX { get; set; }
    [JsonPropertyName("min_z")] public double MinZ { get; set; }
    [JsonPropertyName("max_z")] public double MaxZ { get; set; }
}

public sealed class BoundsEpsg3067Dto
{
    [JsonPropertyName("min_e")] public double MinE { get; set; }
    [JsonPropertyName("max_e")] public double MaxE { get; set; }
    [JsonPropertyName("min_n")] public double MinN { get; set; }
    [JsonPropertyName("max_n")] public double MaxN { get; set; }
}

public sealed class ControlPointDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("primary_source")] public string PrimarySource { get; set; } = "";
    [JsonPropertyName("primary_epsg3067")] public List<double> PrimaryEpsg3067 { get; set; } = new();
    [JsonPropertyName("local_xz")] public List<double> LocalXz { get; set; } = new();
    [JsonPropertyName("chunk")] public List<int> Chunk { get; set; } = new();
    [JsonPropertyName("cross_check_source")] public string? CrossCheckSource { get; set; }
    [JsonPropertyName("cross_check_wgs84")] public List<double>? CrossCheckWgs84 { get; set; }
    [JsonPropertyName("cross_check_epsg3067")] public List<double>? CrossCheckEpsg3067 { get; set; }
    [JsonPropertyName("residual_m")] public double? ResidualM { get; set; }
}

public sealed class GeodataRegistryDto
{
    [JsonPropertyName("schema_version")] public int SchemaVersion { get; set; }
    [JsonPropertyName("contract_path")] public string ContractPath { get; set; } = "";
    [JsonPropertyName("sparse_grid")] public bool SparseGrid { get; set; }
    [JsonPropertyName("chunk_size_m")] public double ChunkSizeM { get; set; } = 150.0;
    [JsonPropertyName("neighborhood_radius_chunks")] public int NeighborhoodRadiusChunks { get; set; } = 1;
    [JsonPropertyName("historical_cutoff_year")] public int HistoricalCutoffYear { get; set; } = 1911;
    [JsonPropertyName("chunk_count")] public int ChunkCount { get; set; }
    [JsonPropertyName("chunks")] public List<ChunkRegistryEntryDto> Chunks { get; set; } = new();
}

public sealed class ChunkRegistryEntryDto
{
    [JsonPropertyName("chunk_id")] public string ChunkId { get; set; } = "";
    [JsonPropertyName("chunk_x")] public int ChunkX { get; set; }
    [JsonPropertyName("chunk_z")] public int ChunkZ { get; set; }
    [JsonPropertyName("resource_path")] public string ResourcePath { get; set; } = "";
    [JsonPropertyName("building_count")] public int BuildingCount { get; set; }
    [JsonPropertyName("bridge_count")] public int BridgeCount { get; set; }
    [JsonPropertyName("water_count")] public int WaterCount { get; set; }
    [JsonPropertyName("raw_sample_count")] public int RawSampleCount { get; set; }
    [JsonPropertyName("min_height_m")] public double MinHeightM { get; set; }
    [JsonPropertyName("max_height_m")] public double MaxHeightM { get; set; }
}

public sealed class GeodataChunkDto
{
    [JsonPropertyName("schema_version")] public int SchemaVersion { get; set; }
    [JsonPropertyName("chunk_id")] public string ChunkId { get; set; } = "";
    [JsonPropertyName("chunk_x")] public int ChunkX { get; set; }
    [JsonPropertyName("chunk_z")] public int ChunkZ { get; set; }
    [JsonPropertyName("chunk_size_m")] public double ChunkSizeM { get; set; } = 150.0;
    [JsonPropertyName("local_bounds_xz")] public BoundsXzDto LocalBoundsXz { get; set; } = new();
    [JsonPropertyName("epsg3067_bounds")] public BoundsEpsg3067Dto Epsg3067Bounds { get; set; } = new();
    [JsonPropertyName("elevation")] public ElevationTileDto Elevation { get; set; } = new();
    [JsonPropertyName("buildings")] public List<GeoBuildingDto> Buildings { get; set; } = new();
    [JsonPropertyName("bridges")] public List<GeoBridgeDto> Bridges { get; set; } = new();
    [JsonPropertyName("water_areas")] public List<GeoWaterDto> WaterAreas { get; set; } = new();
}

public sealed class ElevationTileDto
{
    [JsonPropertyName("vertical_datum")] public string VerticalDatum { get; set; } = "N2000";
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("grid_step_m")] public double GridStepM { get; set; } = 10.0;
    [JsonPropertyName("grid_width")] public int GridWidth { get; set; } = 16;
    [JsonPropertyName("grid_height")] public int GridHeight { get; set; } = 16;
    [JsonPropertyName("raw_sample_count_in_chunk")] public int RawSampleCountInChunk { get; set; }
    [JsonPropertyName("max_nearest_sample_dist_m")] public double MaxNearestSampleDistM { get; set; }
    [JsonPropertyName("uncertainty_m")] public double UncertaintyM { get; set; }
    [JsonPropertyName("min_height_m")] public double MinHeightM { get; set; }
    [JsonPropertyName("max_height_m")] public double MaxHeightM { get; set; }
    [JsonPropertyName("heights_m")] public List<double> HeightsM { get; set; } = new();
}

public sealed class GeoBuildingDto
{
    [JsonPropertyName("feature_id")] public string FeatureId { get; set; } = "";
    [JsonPropertyName("vtj_prt")] public string VtjPrt { get; set; } = "";
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("address_fi")] public string AddressFi { get; set; } = "";
    [JsonPropertyName("construction_date_raw")] public string ConstructionDateRaw { get; set; } = "";
    [JsonPropertyName("construction_year")] public int ConstructionYear { get; set; }
    [JsonPropertyName("floor_count")] public int FloorCount { get; set; } = 1;
    [JsonPropertyName("floor_level")] public int FloorLevel { get; set; } = 0;
    [JsonPropertyName("anchor_epsg3067")] public List<double> AnchorEpsg3067 { get; set; } = new();
    [JsonPropertyName("anchor_local_xz")] public List<double> AnchorLocalXz { get; set; } = new();
    [JsonPropertyName("owner_chunk")] public List<int> OwnerChunk { get; set; } = new();
    [JsonPropertyName("touched_chunks")] public List<List<int>> TouchedChunks { get; set; } = new();
    [JsonPropertyName("crosses_chunk_boundary")] public bool CrossesChunkBoundary { get; set; }
    [JsonPropertyName("base_height_n2000_m")] public double BaseHeightN2000M { get; set; }
    [JsonPropertyName("estimated_roof_height_m")] public double EstimatedRoofHeightM { get; set; } = 6.0;
    [JsonPropertyName("height_is_estimated")] public bool HeightIsEstimated { get; set; } = true;
    [JsonPropertyName("footprint_area_m2")] public double FootprintAreaM2 { get; set; }
    [JsonPropertyName("footprint_local_xz")] public List<List<double>> FootprintLocalXz { get; set; } = new();
}

public sealed class GeoBridgeDto
{
    [JsonPropertyName("feature_id")] public string FeatureId { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("built_year")] public int BuiltYear { get; set; }
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("source_feature_ids")] public List<string> SourceFeatureIds { get; set; } = new();
    [JsonPropertyName("anchor_epsg3067")] public List<double> AnchorEpsg3067 { get; set; } = new();
    [JsonPropertyName("anchor_local_xz")] public List<double> AnchorLocalXz { get; set; } = new();
    [JsonPropertyName("owner_chunk")] public List<int> OwnerChunk { get; set; } = new();
    [JsonPropertyName("touched_chunks")] public List<List<int>> TouchedChunks { get; set; } = new();
    [JsonPropertyName("crosses_chunk_boundary")] public bool CrossesChunkBoundary { get; set; }
    [JsonPropertyName("deck_height_n2000_m")] public double DeckHeightN2000M { get; set; }
    [JsonPropertyName("parts_local_xz")] public List<List<List<double>>> PartsLocalXz { get; set; } = new();
}

public sealed class GeoWaterDto
{
    [JsonPropertyName("feature_id")] public string FeatureId { get; set; } = "";
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("kind")] public string Kind { get; set; } = "";
    [JsonPropertyName("owner_chunk")] public List<int> OwnerChunk { get; set; } = new();
    [JsonPropertyName("touched_chunks")] public List<List<int>> TouchedChunks { get; set; } = new();
    [JsonPropertyName("crosses_chunk_boundary")] public bool CrossesChunkBoundary { get; set; }
    [JsonPropertyName("polygon_local_xz")] public List<List<double>> PolygonLocalXz { get; set; } = new();
}

public sealed class HistoricalMapGeorefDto
{
    [JsonPropertyName("schema_version")] public int SchemaVersion { get; set; }
    [JsonPropertyName("map_id")] public string MapId { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("publication_years")] public string PublicationYears { get; set; } = "";
    [JsonPropertyName("license")] public string License { get; set; } = "";
    [JsonPropertyName("image_resource_path")] public string ImageResourcePath { get; set; } = "";
    [JsonPropertyName("world_file_path")] public string WorldFilePath { get; set; } = "";
    [JsonPropertyName("prj_file_path")] public string PrjFilePath { get; set; } = "";
    [JsonPropertyName("image_sha256")] public string ImageSha256 { get; set; } = "";
    [JsonPropertyName("image_width_px")] public int ImageWidthPx { get; set; }
    [JsonPropertyName("image_height_px")] public int ImageHeightPx { get; set; }
    [JsonPropertyName("pixel_convention")] public string PixelConvention { get; set; } = "";
    [JsonPropertyName("crs")] public string Crs { get; set; } = "";
    [JsonPropertyName("transform_method")] public string TransformMethod { get; set; } = "";
    [JsonPropertyName("affine_pixel_to_epsg3067")] public AffinePixelToEpsg3067Dto AffinePixelToEpsg3067 { get; set; } = new();
    [JsonPropertyName("affine_epsg3067_to_pixel")] public AffineEpsg3067ToPixelDto AffineEpsg3067ToPixel { get; set; } = new();
    [JsonPropertyName("pixel_scale_x_m")] public double PixelScaleXM { get; set; }
    [JsonPropertyName("pixel_scale_y_m")] public double PixelScaleYM { get; set; }
    [JsonPropertyName("printed_scale_bar_estimate_m_per_px")] public double PrintedScaleBarEstimateMPerPx { get; set; }
    [JsonPropertyName("north_clockwise_from_image_up_deg")] public double NorthClockwiseFromImageUpDeg { get; set; }
    [JsonPropertyName("rmse_m")] public double RmseM { get; set; }
    [JsonPropertyName("rmse_px")] public double RmsePx { get; set; }
    [JsonPropertyName("max_residual_m")] public double MaxResidualM { get; set; }
    [JsonPropertyName("coverage_corners_epsg3067")] public Dictionary<string, List<double>> CoverageCornersEpsg3067 { get; set; } = new();
    [JsonPropertyName("coverage_corners_local_xz")] public Dictionary<string, List<double>> CoverageCornersLocalXz { get; set; } = new();
    [JsonPropertyName("ground_control_points")] public List<MapGcpDto> GroundControlPoints { get; set; } = new();
    [JsonPropertyName("digitization_scope_note")] public string DigitizationScopeNote { get; set; } = "";
}

public sealed class AffinePixelToEpsg3067Dto
{
    [JsonPropertyName("e_px")] public double EPx { get; set; }
    [JsonPropertyName("e_py")] public double EPy { get; set; }
    [JsonPropertyName("e_offset")] public double EOffset { get; set; }
    [JsonPropertyName("n_px")] public double NPx { get; set; }
    [JsonPropertyName("n_py")] public double NPy { get; set; }
    [JsonPropertyName("n_offset")] public double NOffset { get; set; }
}

public sealed class AffineEpsg3067ToPixelDto
{
    [JsonPropertyName("px_e")] public double PxE { get; set; }
    [JsonPropertyName("px_n")] public double PxN { get; set; }
    [JsonPropertyName("px_offset")] public double PxOffset { get; set; }
    [JsonPropertyName("py_e")] public double PyE { get; set; }
    [JsonPropertyName("py_n")] public double PyN { get; set; }
    [JsonPropertyName("py_offset")] public double PyOffset { get; set; }
}

public sealed class MapGcpDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("legend_number")] public string LegendNumber { get; set; } = "";
    [JsonPropertyName("source_id")] public string SourceId { get; set; } = "";
    [JsonPropertyName("epsg3067")] public List<double> Epsg3067 { get; set; } = new();
    [JsonPropertyName("pixel_xy")] public List<double> PixelXy { get; set; } = new();
    [JsonPropertyName("predicted_epsg3067")] public List<double> PredictedEpsg3067 { get; set; } = new();
    [JsonPropertyName("residual_e_m")] public double ResidualEM { get; set; }
    [JsonPropertyName("residual_n_m")] public double ResidualNM { get; set; }
    [JsonPropertyName("residual_m")] public double ResidualM { get; set; }
}
