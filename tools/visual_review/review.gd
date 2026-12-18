extends SceneTree

const MAIN := "res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn"
const SEED := 19111642
const VIEWS := {
	"handover": [Vector3(-1.85, 1.65, -1.65), Vector3(-2.44, 1.28, -6.3), 50.0],
	"stone": [Vector3(-0.2, 0.63, 2.8), Vector3(6, 0, 4.5), 54.0],
	"tower": [Vector3(-11, 3, -9), Vector3(26, 43, 0), 39.0],
	"park": [Vector3(-13, 1.8, 3), Vector3(-25, 2.6, -12), 60.0],
	"bridge": [Vector3(-61, 2.05, 8), Vector3(21, 8, 1), 54.0]
}
var output := ""
var cam: Camera3D
var report := {}
var rows := PackedStringArray(["wetness,frame,elapsed_us,frame_us"])

func _initialize():
	call_deferred("run")

func fail(message: String):
	push_error(message)
	quit(1)

func pose(key: String):
	var view: Array = VIEWS[key]
	cam.fov = view[2]
	cam.global_position = view[0]
	cam.look_at(view[1])

func settle(count: int):
	for i in count:
		await process_frame
	await RenderingServer.frame_post_draw

func capture(label: String) -> bool:
	await settle(12)
	var image := root.get_texture().get_image()
	if image == null or image.get_size() != Vector2i(1280,720):
		return false
	return image.save_png(output.path_join(label + ".png")) == OK

func measure(tag: String):
	# A fixed orientation, 8 m along +X in 8 wall-clock seconds.
	cam.fov = 54
	var origin := Vector3(-7,1.55,0)
	cam.position = origin
	cam.look_at(Vector3(-7,0,-5.2))
	await settle(45)
	await process_frame
	var samples := PackedInt64Array()
	var start := Time.get_ticks_usec()
	var last := start
	while last - start < 8000000:
		await process_frame
		var now := Time.get_ticks_usec()
		samples.append(now - last)
		cam.position = origin + Vector3.RIGHT * minf(8.0, (now - start) / 1000000.0)
		last = now
	var elapsed := 0
	var misses := 0
	for i in samples.size():
		elapsed += samples[i]
		rows.append("%s,%d,%d,%d" % [tag, i, elapsed, samples[i]])
		if samples[i] > 1000000.0 / 60.0:
			misses += 1
	samples.sort()
	var n := samples.size()
	var result := {"frames": n, "seconds": elapsed / 1e6, "avg_fps": n * 1e6 / elapsed,
		"p50_ms": samples[ceili(n*.5)-1] / 1000.0, "p95_ms": samples[ceili(n*.95)-1] / 1000.0,
		"p99_ms": samples[ceili(n*.99)-1] / 1000.0, "worst_ms": samples[-1] / 1000.0,
		"over_16_67ms": misses}
	report["timing"][tag] = result
	print(tag, " ", result)

func run():
	if DisplayServer.get_name() == "headless":
		fail("P0 requires a real display.")
		return
	output = OS.get_user_data_dir().path_join("P0_" + Time.get_datetime_string_from_system().replace(":", "-"))
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--out="):
			output = ProjectSettings.globalize_path("res://").path_join(arg.trim_prefix("--out=")).simplify_path() if arg.trim_prefix("--out=").is_relative_path() else arg.trim_prefix("--out=")
	if DirAccess.make_dir_recursive_absolute(output) != OK:
		fail("Cannot create " + output)
		return
	print("P0 output ", output)
	seed(SEED)
	var world = root.get_node("WorldState")
	world.set_process(false)
	world.CurrentYear = 1911
	world.CurrentHour = 16
	world.CurrentMinute = 42
	if change_scene_to_file(MAIN) != OK:
		fail("Cannot load " + MAIN)
		return
	await scene_changed
	var b := current_scene.get_node("TuomiokirkkoBlockBuilder")
	var player := current_scene.get_node("Player") as Node3D
	var hud := current_scene.get_node("Hud") as CanvasLayer
	player.position = Vector3(-2.94,0,-3.45)
	player.rotation = Vector3.ZERO
	player.process_mode = Node.PROCESS_MODE_DISABLED
	for actor in ["HorseCartAmbient","GendarmePatrol"]:
		if b.has_node(actor):
			b.get_node(actor).process_mode = Node.PROCESS_MODE_DISABLED
	cam = Camera3D.new()
	current_scene.add_child(cam)
	cam.make_current()
	pose("handover")
	# Let the existing contact and HUD process the test pose once.
	await process_frame
	await process_frame
	current_scene.process_mode = Node.PROCESS_MODE_DISABLED
	cam.process_mode = Node.PROCESS_MODE_ALWAYS
	var lamps := 0
	for light in b.find_children("*","OmniLight3D",true,false):
		if light.has_method("_Process") and light.get("BaseEnergy") != null:
			light.light_energy = light.BaseEnergy
			lamps += 1
	if lamps == 0:
		fail("No flicker lights found")
		return
	report = {"engine": Engine.get_version_info().string, "gpu": RenderingServer.get_video_adapter_name(),
		"renderer": RenderingServer.get_current_rendering_method(), "driver": RenderingServer.get_current_rendering_driver_name(),
		"size": "1280x720", "seed": SEED, "time": "1911 16:42", "frozen_lights": lamps,
		"camera_position_target_vertical_fov": VIEWS, "timing": {}, "motion": "(-7,1.55,0) to (1,1.55,0), -Z tilted down, FOV 54",
		"profile": b.get_node("AuraLightPreview").call("ProfileName") if b.has_node("AuraLightPreview") else "scene"}
	for wet in [0.0,0.65,1.0]:
		var tag := "w%03d" % roundi(wet*100)
		world.ApplyWetness(wet)
		hud.visible = false
		for key in VIEWS:
			pose(key)
			if not await capture(tag+"_"+key):
				fail("PNG capture failed at " + key)
				return
		if tag == "w065":
			pose("handover")
			hud.visible = true
			if not await capture(tag+"_hud"):
				fail("HUD capture failed")
				return
			hud.visible = false
		await measure(tag)
	var json := FileAccess.open(output.path_join("report.json"),FileAccess.WRITE)
	var csv := FileAccess.open(output.path_join("frames.csv"),FileAccess.WRITE)
	if not json or not csv:
		fail("Cannot save measurements")
		return
	json.store_string(JSON.stringify(report,"  "))
	csv.store_string("\n".join(rows))
	json.close()
	csv.close()
	unload_current_scene()
	for i in 12: await process_frame
	quit()

