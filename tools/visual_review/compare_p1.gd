extends SceneTree
var out := ""
func _initialize():
	call_deferred("run")
func run():
	out = OS.get_user_data_dir().path_join("P1_"+Time.get_datetime_string_from_system().replace(":","-"))
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--out="): out = ProjectSettings.globalize_path("res://"+arg.trim_prefix("--out=")).simplify_path()
	DirAccess.make_dir_recursive_absolute(out)
	print("P1 output ",out)
	print(RenderingServer.get_video_adapter_name()," ",RenderingServer.get_current_rendering_method()," ",root.size)
	if DisplayServer.get_name()=="headless" or root.size != Vector2i(1280,720):
		quit(1)
		return
	seed(19111642)
	var world=root.get_node("WorldState")
	world.set_process(false)
	world.ApplyWetness(.65)
	change_scene_to_file("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn")
	await scene_changed
	var player=current_scene.get_node("Player")
	print("Speeds ",player.WalkSpeed," ",player.SprintSpeed)
	player.position=Vector3(-2.94,0,-3.45)
	player.rotation=Vector3.ZERO
	current_scene.get_node("Hud").visible=false
	current_scene.process_mode=Node.PROCESS_MODE_DISABLED
	for lamp in current_scene.find_children("*","OmniLight3D",true,false):
		if lamp.get("BaseEnergy")!=null: lamp.light_energy=lamp.BaseEnergy
	var cam=Camera3D.new()
	current_scene.add_child(cam)
	cam.fov=50
	cam.position=Vector3(-1.85,1.65,-1.65)
	cam.look_at(Vector3(-2.44,1.28,-6.3))
	cam.make_current()
	await sample("P0")
	change_scene_to_file("res://tools/visual_review/HandoverStudy.tscn")
	await scene_changed
	for angle in [46,50,55]:
		current_scene.SetView(angle)
		await sample("P1_"+str(angle))
	unload_current_scene()
	for i in 12: await process_frame
	quit()
func sample(label):
	for i in 60: await process_frame
	await RenderingServer.frame_post_draw
	var pic=root.get_texture().get_image()
	if pic.save_png(out.path_join(label+".png"))!=OK:
		quit(1)
		return
	for i in 30: await process_frame
	var times:=PackedInt64Array()
	var start:=Time.get_ticks_usec()
	var last:=start
	var misses:=0
	while last-start<5000000:
		await process_frame
		var now:=Time.get_ticks_usec()
		times.append(now-last)
		if now-last>16666: misses+=1
		last=now
	times.sort()
	print(label," frames ",times.size()," FPS ",times.size()*1e6/(last-start)," p99 ms ",times[ceili(.99*times.size())-1]/1000.0," worst ms ",times[-1]/1000.0," >16.67ms ",misses)

