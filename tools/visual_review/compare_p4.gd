extends "res://tools/visual_review/review.gd"

# Inherit the seeded P0 scene, fixed clock, camera poses and frozen flicker.
var failed := false

func cycle(expected: String) -> bool:
	var preview := current_scene.get_node("TuomiokirkkoBlockBuilder/AuraLightPreview")
	preview.process_mode = Node.PROCESS_MODE_ALWAYS
	for pressed in [true, false]:
		var key := InputEventKey.new()
		key.keycode = KEY_L
		key.pressed = pressed
		Input.parse_input_event(key)
		Input.flush_buffered_events()
	await settle(20)
	return preview.call("ProfileName") == expected

func capture(label: String) -> bool:
	if not label.begins_with("w065_") or label == "w065_hud":
		return true
	for profile in ["A", "B", "Overcast1642"]:
		if not await cycle(profile) or not await super.capture(profile + "_" + label):
			return false
	return true

func measure(tag: String):
	if tag != "w065":
		return
	var rid := root.get_viewport_rid()
	RenderingServer.viewport_set_measure_render_time(rid, true)
	rows = PackedStringArray(["view,round,profile,frame,gpu_ms"])
	# Include a sky-heavy pose as well as the P0 street view.
	for view in ["tower", "street"]:
		if view == "tower":
			pose(view)
		else:
			cam.fov = 54
			cam.position = Vector3(-7,1.55,0)
			cam.look_at(Vector3(-7,0,-5.2))
		var times := {"B": [], "Overcast1642": []}
		for round_id in 3:
			for profile in ["A", "B", "Overcast1642"]:
				if not await cycle(profile):
					fail("L cycle failed")
					return
				if profile == "A":
					continue
				await settle(30)
				for i in 120:
					await RenderingServer.frame_post_draw
					var ms := RenderingServer.viewport_get_measured_render_time_gpu(rid)
					if not is_finite(ms) or ms <= 0:
						fail("Missing viewport GPU timing")
						return
					times[profile].append(ms)
					rows.append("%s,%d,%s,%d,%.6f" % [view, round_id, profile, i, ms])
		var result := {}
		for profile in times:
			var t: Array = times[profile]
			t.sort()
			result[profile] = {"gpu_median_ms": (t[179]+t[180])*0.5, "gpu_p95_ms": t[341], "n": t.size()}
		result.delta_ms = result.Overcast1642.gpu_median_ms - result.B.gpu_median_ms
		report.timing[view] = result
		print(view, " ", result)
		failed = failed or result.delta_ms > 0.8
	RenderingServer.viewport_set_measure_render_time(rid, false)
	report.profile = "B vs Overcast1642, wetness 0.65"
	report.motion = "Static tower and P0 street start, 3 x 120 frames each"
	if failed:
		push_error("P4 GPU budget exceeded")
		# Let the inherited runner finish writing its report before returning failure.
		quit(1)
