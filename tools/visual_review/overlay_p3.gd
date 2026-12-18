extends SceneTree
func _initialize():
	call_deferred("run")
func run():
	change_scene_to_file("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn")
	await scene_changed
	var cam=Camera3D.new()
	current_scene.add_child(cam)
	cam.position=Vector3(3,28,5)
	cam.look_at(Vector3(3,0,1))
	cam.make_current()
	current_scene.get_node("Hud").visible=false
	var key=InputEventKey.new()
	key.pressed=true
	key.keycode=KEY_F7
	Input.parse_input_event(key)
	for i in 24: await process_frame
	await RenderingServer.frame_post_draw
	var result=root.get_texture().get_image().save_png(ProjectSettings.globalize_path("res://../P3_AB/F7.png"))
	unload_current_scene()
	for i in 12: await process_frame
	quit(result)
