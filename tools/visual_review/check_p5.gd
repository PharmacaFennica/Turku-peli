extends SceneTree

var target := ""
var errors := 0

func _initialize():
	call_deferred("run")

func check(ok: bool, label: String):
	print("PASS " if ok else "FAIL ", label)
	if not ok:
		errors += 1

func press(code: Key):
	for state in [true,false]:
		var event := InputEventKey.new()
		event.keycode = code
		event.pressed = state
		Input.parse_input_event(event)
		Input.flush_buffered_events()
	await process_frame
	await process_frame

func run():
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--out="):
			target = arg.trim_prefix("--out=")
	if DisplayServer.get_name() != "headless" and target != "":
		DirAccess.make_dir_recursive_absolute(target)
		change_scene_to_file("res://tools/visual_review/FigureStudy.tscn")
		await scene_changed
		for i in 5:
			current_scene.call("Frame",i)
			for j in 10: await process_frame
			await RenderingServer.frame_post_draw
			var img := root.get_texture().get_image()
			check(img.get_size() == Vector2i(1280,720) and img.save_png(target.path_join("study%d.png"%i)) == OK,"capture %d"%i)
	change_scene_to_file("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn")
	await scene_changed
	await process_frame
	var b := current_scene.get_node("TuomiokirkkoBlockBuilder")
	var rig := current_scene.get_node("Player/VisualRig")
	var courier := rig.get_node("Courier")
	var clerk := rig.get_node("Clerk")
	var guard := b.get_node("GendarmePatrol/Guard")
	var seller := b.get_node("MarketStallInteractable/PressContactNpc/Seller")
	for mesh in rig.get_children():
		if mesh is MeshInstance3D:
			check(not mesh.visible,"old body hidden")
	for actor in [courier,clerk,seller,guard]:
		check(actor.has_node("Near/ShoulderR/Elbow/Wrist/PaperGrip") and actor.has_node("Near/Head"),actor.name)
		var count := [0,0]
		var accurate := true
		for i in 2:
			for part in actor.get_node(["Near","Far"][i]).find_children("*","MeshInstance3D",true,false):
				var data: Array = part.mesh.surface_get_arrays(0)
				var verts: PackedVector3Array = data[Mesh.ARRAY_VERTEX]
				var uv: PackedVector2Array = data[Mesh.ARRAY_TEX_UV]
				count[i] += verts.size()/3
				for j in verts.size():
					var k := j-2 if j%3 == 2 else j+1
					var px := ((uv[j]-uv[k])*Vector2(1024,512)).length()
					if absf(px-64.0*verts[j].distance_to(verts[k])) > 0.001:
						accurate = false
		check(accurate and count[1]<count[0],"%s 64 px/m, triangles %s"%[actor.name,count])
	check(courier.is_visible_in_tree() and not clerk.visible,"initial courier")
	await press(KEY_C)
	check(clerk.is_visible_in_tree() and not courier.visible,"clerk")
	await press(KEY_V)
	check(not clerk.is_visible_in_tree() and not courier.is_visible_in_tree(),"first person")
	await press(KEY_C)
	await press(KEY_V)
	check(courier.is_visible_in_tree() and not clerk.visible,"return to courier")
	var cam := Camera3D.new()
	current_scene.add_child(cam)
	cam.make_current()
	for dist in [30,24,15]:
		cam.global_position = seller.global_position + Vector3(0,0,dist)
		await process_frame
		await process_frame
		check(seller.get_node("Far").visible == (dist>23) and seller.get_node("Near").visible == (dist<=23),"LOD %d"%dist)
	unload_current_scene()
	for i in 12: await process_frame
	quit(1 if errors else 0)
