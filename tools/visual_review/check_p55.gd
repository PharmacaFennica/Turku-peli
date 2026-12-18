extends SceneTree

const STUDY_SCENE := "res://tools/visual_review/GeodataStudy.tscn"

var _failed := false


func _initialize() -> void:
	call_deferred("_run")


func _check(ok: bool, check_name: String, err_code: String, detail: String) -> void:
	if ok:
		print("PASS [p55] %s | %s" % [check_name, detail])
	else:
		print("FAIL [p55] %s code=%s | %s" % [check_name, err_code, detail])
		_failed = true


func _frac(v: float) -> float:
	var r := fmod(v, 1.0)
	return r + 1.0 if r < 0.0 else r


func _frac_diff(a: float, b: float) -> float:
	var d := absf(_frac(a) - _frac(b))
	return minf(d, 1.0 - d)


func _run() -> void:
	var load_err := change_scene_to_file(STUDY_SCENE)
	_check(load_err == OK, "LOAD_GEODATA_STUDY", "ERR_LOAD_STUDY", "loaded GeodataStudy err=%d" % load_err)
	if load_err != OK:
		quit(1)
		return

	await scene_changed
	await process_frame

	var loader := current_scene.get_node_or_null("ChunkNeighborhoodLoader")
	_check(loader != null, "LOADER_NODE", "ERR_NO_LOADER", "ChunkNeighborhoodLoader found")
	if loader == null:
		quit(1)
		return

	# 1. Contract & Origin invariants
	var contract: Dictionary = loader.GetContractSummary()
	var e0 := float(contract["e0"])
	var n0 := float(contract["n0"])
	_check(
		contract["crs"] == "EPSG:3067"
		and contract["vertical_datum"] == "N2000"
		and is_equal_approx(float(contract["scale_meters_per_unit"]), 1.0)
		and is_equal_approx(float(contract["chunk_size_m"]), 150.0)
		and absf(e0 - 239889.012) < 0.001
		and absf(n0 - 6710714.999) < 0.001,
		"CONTRACT_ORIGIN",
		"ERR_CONTRACT_MISMATCH",
		"crs=%s datum=%s scale=%.1f chunk=%.1f E0=%.3f N0=%.3f" % [
			contract["crs"], contract["vertical_datum"],
			float(contract["scale_meters_per_unit"]), float(contract["chunk_size_m"]),
			e0, n0
		]
	)
	_check(
		contract["has_locked_water_level"] == false and float(contract["water_surface_reference_estimate_m"]) > 0.0,
		"WATER_LEVEL_UNLOCKED",
		"ERR_WATER_LOCKED_ZERO",
		"water_surface_n2000_m=null ref=%.2f" % float(contract["water_surface_reference_estimate_m"])
	)

	# 2. Control points & residuals
	var cps: Array = contract["control_points"]
	var residuals := {}
	for cp in cps:
		if cp["has_residual"]:
			residuals[cp["id"]] = float(cp["residual_m"])
	_check(
		cps.size() >= 5
		and residuals.get("auransilta", 999.0) < 1.0
		and residuals.get("turun_tuomiokirkko", 999.0) < 5.0
		and residuals.get("turun_kaupungintalo", 999.0) < 2.0
		and residuals.get("tuomiokirkkosilta", 999.0) < 8.0
		and residuals.get("turun_kauppatori", 999.0) < 12.0,
		"CONTROL_POINTS",
		"ERR_CONTROL_POINT_RESIDUAL",
		"count=%d aura=%.3fm cathedral=%.3fm townhall=%.3fm" % [
			cps.size(),
			residuals.get("auransilta", -1.0),
			residuals.get("turun_tuomiokirkko", -1.0),
			residuals.get("turun_kaupungintalo", -1.0)
		]
	)

	# 3. Double-precision forward/inverse round-trip (origin, Cathedral, negative, 2-4 km)
	var max_rt_err := 0.0
	var test_local_pts := [
		Vector2(0.0, 0.0),
		Vector2(506.49, -396.642),
		Vector2(-60.074, -31.836),
		Vector2(-2500.0, 2000.0),
		Vector2(-4000.0, 3000.0)
	]
	for pt in test_local_pts:
		var en: Dictionary = loader.LocalToEpsg3067Double(pt.x, pt.y)
		var back: Dictionary = loader.Epsg3067ToLocalDouble(float(en["e"]), float(en["n"]))
		var err := absf(float(back["x"]) - pt.x) + absf(float(back["z"]) - pt.y)
		max_rt_err = maxf(max_rt_err, err)
	_check(
		max_rt_err < 1e-6,
		"DOUBLE_ROUNDTRIP",
		"ERR_ROUNDTRIP_PRECISION",
		"max_err=%.9f m across origin..4km" % max_rt_err
	)

	# 4. Axis orientation (+100 E -> +100 X, 0 Z; +100 N -> 0 X, -100 Z)
	var east_pt: Dictionary = loader.Epsg3067ToLocalDouble(e0 + 100.0, n0)
	var north_pt: Dictionary = loader.Epsg3067ToLocalDouble(e0, n0 + 100.0)
	_check(
		absf(float(east_pt["x"]) - 100.0) < 1e-6
		and absf(float(east_pt["z"])) < 1e-6
		and absf(float(north_pt["x"])) < 1e-6
		and absf(float(north_pt["z"]) + 100.0) < 1e-6,
		"AXIS_ORIENTATION",
		"ERR_AXIS_SIGN",
		"east=(%.3f,%.3f) north=(%.3f,%.3f)" % [
			float(east_pt["x"]), float(east_pt["z"]),
			float(north_pt["x"]), float(north_pt["z"])
		]
	)

	# 5. Negative boundary floor indexing from both sides
	var chunk_cases := [
		[-150.001, 0.0, "c_-2_0"],
		[-150.0, 0.0, "c_-1_0"],
		[-0.001, -0.001, "c_-1_-1"],
		[0.0, 0.0, "c_0_0"],
		[149.999, 149.999, "c_0_0"],
		[150.0, 150.0, "c_1_1"],
		[0.0, -150.0, "c_0_-1"],
		[0.0, -150.001, "c_0_-2"]
	]
	var floor_ok := true
	for c in chunk_cases:
		var got: String = loader.LocalToChunkKey(c[0], c[1])
		if got != c[2]:
			floor_ok = false
	_check(floor_ok, "NEGATIVE_CHUNK_FLOOR", "ERR_CHUNK_FLOOR_BOUNDARY", "all 8 boundary checks across 0 and -150 m passed")

	# 6. Full sparse registry integrity (duplicates, owners, seams, floor_level separation)
	var integrity: Dictionary = loader.ValidateRegistryIntegrity()
	_check(
		bool(integrity["ok"])
		and int(integrity["registered_chunk_count"]) == 20
		and int(integrity["building_count"]) == 65
		and int(integrity["bridge_count"]) == 2
		and int(integrity["duplicate_ids"]) == 0
		and int(integrity["owner_mismatches"]) == 0
		and int(integrity["invalid_floor_levels"]) == 0
		and int(integrity["checked_seam_edges"]) == 31
		and float(integrity["max_seam_gap_m"]) < 1e-6
		and int(integrity["cross_boundary_count"]) >= 1,
		"REGISTRY_INTEGRITY",
		"ERR_REGISTRY_INTEGRITY",
		"chunks=%d blds=%d bridges=%d cross=%d seams=%d max_gap=%.6f" % [
			int(integrity["registered_chunk_count"]),
			int(integrity["building_count"]),
			int(integrity["bridge_count"]),
			int(integrity["cross_boundary_count"]),
			int(integrity["checked_seam_edges"]),
			float(integrity["max_seam_gap_m"])
		]
	)

	# 7. Strict 3x3 sparse neighborhood streaming across teleports + landmark presence/unloading
	var focuses := [
		["auransilta", 0.0, 0.0, 6, "turku_bridge:auransilta", true],
		["interior_9_chunks", 225.0, -225.0, 9, "turku_bridge:tuomiokirkkosilta", true],
		["kauppatori_neg", -129.421, -355.631, 4, "vtj_prt:1032958849", false],
		["town_hall_neg", -60.074, -31.836, 6, "vtj_prt:1032958849", true],
		["tuomiokirkkosilta", 316.147, -385.978, 6, "turku_bridge:tuomiokirkkosilta", true],
		["cathedral", 506.49, -396.642, 4, "vtj_prt:103371570S", true],
		["empty_airisto", -3500.0, 2500.0, 0, "", false]
	]
	for f in focuses:
		loader.UpdateFocusLocal(f[1], f[2])
		await process_frame
		var loaded_count: int = loader.GetLoadedChunkCount()
		var loaded_keys: Array = loader.GetLoadedChunkKeys()
		var center_key: String = loader.GetCurrentCenterChunkKey()
		var center_parts := center_key.trim_prefix("c_").split("_")
		var center_x := int(center_parts[0])
		var center_z := int(center_parts[1])
		var cheb_ok := true
		for lk in loaded_keys:
			var parts := str(lk).trim_prefix("c_").split("_")
			var dx := absi(int(parts[0]) - center_x)
			var dz := absi(int(parts[1]) - center_z)
			if maxi(dx, dz) > 1:
				cheb_ok = false
		var active_ids: Array = loader.GetActiveFeatureIds()
		var unique_set := {}
		for fid in active_ids:
			unique_set[fid] = true
		var expected_id: String = f[4]
		var should_have: bool = f[5]
		var has_expected := true if expected_id == "" else (active_ids.has(expected_id) == should_have)
		var focus_ok := (
			loaded_count <= 9
			and loaded_count == int(f[3])
			and loaded_keys.size() == loaded_count
			and cheb_ok
			and active_ids.size() == unique_set.size()
			and int(loader.GetDuplicateSkippedCount()) == 0
			and has_expected
		)
		if f[0] == "cathedral":
			focus_ok = focus_ok and active_ids.has("vtj_prt:103371569R")
		_check(
			focus_ok,
			"STREAM_3X3_" + str(f[0]).to_upper(),
			"ERR_STREAM_3X3_" + str(f[0]).to_upper(),
			"loaded=%d active=%d center=%s cheb=%s expected=%s" % [
				loaded_count, active_ids.size(), center_key, str(cheb_ok), str(has_expected)
			]
		)

	# Confirm empty Airisto point returns NaN for N2000 elevation (never silently fabricated)
	var unloaded_h: float = loader.SampleLoadedHeightN2000(-3500.0, 2500.0)
	_check(
		is_nan(unloaded_h),
		"UNLOADED_HEIGHT_NAN",
		"ERR_UNLOADED_HEIGHT_NOT_NAN",
		"unloaded height is NaN=%s" % str(is_nan(unloaded_h))
	)

	# 8. N2000 elevation gradient sanity across real Turku landmarks
	loader.UpdateFocusLocal(350.0, -350.0)
	await process_frame
	var h_bridge: float = loader.SampleLoadedHeightN2000(316.147, -385.978)  # Tuomiokirkkosilta over Aurajoki
	var h_plaza: float = loader.SampleLoadedHeightN2000(429.059, -366.569)   # Tuomiokirkontori
	var h_cathedral: float = loader.SampleLoadedHeightN2000(506.49, -396.642) # Cathedral hill
	loader.UpdateFocusLocal(380.991, 3.91)
	await process_frame
	var h_vartiovuori: float = loader.SampleLoadedHeightN2000(380.991, 3.91)  # Vartiovuori Observatory (vtj_prt:103446958M)
	_check(
		not is_nan(h_bridge) and not is_nan(h_plaza) and not is_nan(h_cathedral) and not is_nan(h_vartiovuori)
		and h_bridge < h_plaza and h_plaza < h_cathedral and h_cathedral < h_vartiovuori,
		"N2000_ELEVATION_GRADIENT",
		"ERR_N2000_GRADIENT",
		"river=%.2fm plaza=%.2fm cathedral=%.2fm vartiovuori=%.2fm" % [h_bridge, h_plaza, h_cathedral, h_vartiovuori]
	)

	# 9. Chunk-local UV phase continuity at X=450m seam and at 3-4 km negative coordinates
	var uv_left_near: Vector2 = loader.ComputeChunkLocalUv(2, -3, 150.0, 25.0, 4.0)
	var uv_right_near: Vector2 = loader.ComputeChunkLocalUv(3, -3, 0.0, 25.0, 4.0)
	var uv_left_far: Vector2 = loader.ComputeChunkLocalUv(-25, 20, 150.0, 40.0, 4.0)
	var uv_right_far: Vector2 = loader.ComputeChunkLocalUv(-24, 20, 0.0, 40.0, 4.0)
	var near_seam_diff := _frac_diff(uv_left_near.x, uv_right_near.x) + _frac_diff(uv_left_near.y, uv_right_near.y)
	var far_seam_diff := _frac_diff(uv_left_far.x, uv_right_far.x) + _frac_diff(uv_left_far.y, uv_right_far.y)
	_check(
		near_seam_diff < 1e-4 and far_seam_diff < 1e-4,
		"CHUNK_LOCAL_UV_PHASE",
		"ERR_UV_PHASE_SEAM",
		"near_diff=%.6f far_4km_diff=%.6f" % [near_seam_diff, far_seam_diff]
	)

	# 10. Shared World <-> Map normalized projection round-trip + GeodataStudy 5-camera framing
	var map_uv: Dictionary = loader.WorldToMapNormalized(506.49, -396.642)
	var map_back: Dictionary = loader.MapNormalizedToWorld(float(map_uv["u"]), float(map_uv["v"]))
	var map_err := absf(float(map_back["x"]) - 506.49) + absf(float(map_back["z"]) + 396.642)
	_check(
		map_err < 1e-4 and float(map_uv["u"]) > 0.0 and float(map_uv["u"]) < 1.0 and float(map_uv["v"]) > 0.0 and float(map_uv["v"]) < 1.0,
		"SHARED_MAP_PROJECTION",
		"ERR_MAP_ROUNDTRIP",
		"u=%.4f v=%.4f err=%.6fm" % [float(map_uv["u"]), float(map_uv["v"]), map_err]
	)

	for i in 5:
		current_scene.call("Frame", i)
		await process_frame
	_check(loader.GetLoadedChunkCount() > 0, "STUDY_CAMERA_PRESETS", "ERR_STUDY_CAMERA", "cycled 5 GeodataStudy landmark presets")

	# 11. Mercator 1913-1914 georeferenced historical map checks
	var map_summary: Dictionary = loader.GetHistoricalMapSummary()
	_check(
		bool(map_summary.get("loaded", false))
		and int(map_summary.get("width_px", 0)) == 2000
		and int(map_summary.get("height_px", 0)) == 1146
		and int(map_summary.get("gcp_count", 0)) == 10
		and float(map_summary.get("rmse_m", 999.0)) < 5.0
		and float(map_summary.get("max_residual_m", 999.0)) < 8.0
		and float(map_summary.get("north_deg", 0.0)) > 27.0
		and float(map_summary.get("north_deg", 999.0)) < 32.0
		and float(map_summary.get("scale_x_m", 0.0)) > 2.45
		and float(map_summary.get("scale_x_m", 999.0)) < 2.75,
		"MERCATOR_1914_METADATA",
		"ERR_MERCATOR_METADATA",
		"size=%dx%d gcps=%d rmse=%.3fm max=%.3fm north=%.2fdeg sx=%.4f" % [
			int(map_summary.get("width_px", 0)),
			int(map_summary.get("height_px", 0)),
			int(map_summary.get("gcp_count", 0)),
			float(map_summary.get("rmse_m", -1.0)),
			float(map_summary.get("max_residual_m", -1.0)),
			float(map_summary.get("north_deg", -1.0)),
			float(map_summary.get("scale_x_m", -1.0))
		]
	)

	var map_rt_pts := [
		["auransilta", 0.0, 0.0],
		["cathedral", 506.49, -396.642],
		["town_hall", -60.074, -31.836],
		["turku_castle", -2355.655, 1306.028]
	]
	var max_map_rt := 0.0
	var all_in_bounds := true
	var aura_px_ok := false
	for mp in map_rt_pts:
		var px_info: Dictionary = loader.LocalToHistoricalMapPixel(mp[1], mp[2])
		var back_xz: Dictionary = loader.HistoricalMapPixelToLocal(float(px_info["px"]), float(px_info["py"]))
		var rt_err := absf(float(back_xz["x"]) - float(mp[1])) + absf(float(back_xz["z"]) - float(mp[2]))
		max_map_rt = maxf(max_map_rt, rt_err)
		if not bool(px_info["in_bounds"]):
			all_in_bounds = false
		if mp[0] == "auransilta":
			var dpx := sqrt(pow(float(px_info["px"]) - 1315.5, 2.0) + pow(float(px_info["py"]) - 661.5, 2.0))
			aura_px_ok = dpx < 3.0
	_check(
		max_map_rt < 1e-6 and all_in_bounds and aura_px_ok,
		"MERCATOR_1914_ROUNDTRIP",
		"ERR_MERCATOR_ROUNDTRIP",
		"max_err=%.9fm in_bounds=%s aura_px_ok=%s" % [max_map_rt, str(all_in_bounds), str(aura_px_ok)]
	)

	loader.UpdateFocusLocal(0.0, 0.0)
	await process_frame
	loader.SetHistoricalMapOverlay(true)
	await process_frame
	var c00 := loader.get_node_or_null("c_0_0")
	var overlay_node := c00.get_node_or_null("HistoricalMap1914Overlay") if c00 != null else null
	var shown_ok := bool(loader.IsHistoricalMapOverlayEnabled()) and overlay_node != null and bool(overlay_node.visible)
	loader.SetHistoricalMapOverlay(false)
	await process_frame
	var hidden_ok := (not bool(loader.IsHistoricalMapOverlayEnabled())) and overlay_node != null and (not bool(overlay_node.visible))
	_check(
		shown_ok and hidden_ok,
		"MERCATOR_1914_OVERLAY_TOGGLE",
		"ERR_MERCATOR_OVERLAY",
		"shown=%s hidden=%s" % [str(shown_ok), str(hidden_ok)]
	)

	unload_current_scene()
	for _i in 12:
		await process_frame

	if _failed:
		print("FAIL [p55] SUITE_RESULT code=ERR_P55_FAILED | one or more P5.5 checks failed")
		quit(1)
	else:
		print("PASS [p55] all geodata checks verified")
		quit(0)
