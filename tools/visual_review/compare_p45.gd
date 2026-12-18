extends "res://tools/visual_review/review.gd"

const RIVER := {
	"quay": [Vector3(-44.1, 1.95, -14), Vector3(-54, -1.2, 4)],
	"rail": [Vector3(-54, 2.1, 3.65), Vector3(-54, -1.6, -6)]
}

func capture(_label: String) -> bool:
	return true

func measure(tag: String):
	if tag != "w065":
		return
	var river: MeshInstance3D = current_scene.get_node("TuomiokirkkoBlockBuilder/ParkAndAurajoki/AurajokiWater")
	river.process_mode = Node.PROCESS_MODE_ALWAYS
	var surface: ShaderMaterial = river.material_override
	var rid := root.get_viewport_rid()
	RenderingServer.viewport_set_measure_render_time(rid, true)
	report.camera_position_target_vertical_fov = RIVER
	report.motion = "Static, FOV 55, wetness 0.65, water moving during timing"
	rows = PackedStringArray(["camera,profile,frame,gpu_ms,wall_us"])
	for view in RIVER:
		cam.fov = 55
		cam.global_position = RIVER[view][0]
		cam.look_at(RIVER[view][1])
		for mode in ["P4", "P45"]:
			for pressed in [true, false]:
				var key := InputEventKey.new()
				key.keycode = KEY_J
				key.pressed = pressed
				Input.parse_input_event(key)
				Input.flush_buffered_events()
			await settle(20)
			if (river.material_override == surface) != (mode == "P45"):
				fail("J toggle failed")
				return
			var label: String = view + "_" + mode
			surface.set_shader_parameter("preview_time", 4.0)
			if not await super.capture(label):
				fail("PNG failed")
				return
			surface.set_shader_parameter("preview_time", -1.0)
			await settle(45)
			var gpu := PackedFloat64Array()
			var wall := PackedInt64Array()
			var start := Time.get_ticks_usec()
			var last := start
			var slow := 0
			for i in 360:
				await RenderingServer.frame_post_draw
				var now := Time.get_ticks_usec()
				var ms := RenderingServer.viewport_get_measured_render_time_gpu(rid)
				if ms <= 0 or not is_finite(ms):
					fail("No GPU timing")
					return
				wall.append(now-last)
				gpu.append(ms)
				if now-last > 1000000.0/60.0:
					slow += 1
				rows.append("%s,%s,%d,%.6f,%d" % [view,mode,i,ms,now-last])
				last = now
			gpu.sort()
			wall.sort()
			report.timing[label] = {"gpu_median_ms":(gpu[179]+gpu[180])/2, "fps":360e6/(last-start),
				"p99_ms":wall[356]/1000.0, "worst_ms":wall[-1]/1000.0, "over_budget":slow}
			print(label, " ", report.timing[label])
	RenderingServer.viewport_set_measure_render_time(rid, false)
