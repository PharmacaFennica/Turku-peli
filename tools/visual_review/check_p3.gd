extends SceneTree
var failed := false
func _initialize():
	call_deferred("run")
func check(ok:bool,label:String):
	print("PASS " if ok else "FAIL ",label)
	failed=failed or not ok
func key(code):
	for down in [true,false]:
		var e=InputEventKey.new()
		e.keycode=code
		e.pressed=down
		Input.parse_input_event(e)
		await process_frame
func run():
	for v in ["a","b"]:
		var maps=[]
		for channel in ["albedo","roughness","wetness"]:
			var tex=load("res://assets_shared/textures/granite_"+v+"_"+channel+".png")
			var data=tex.get_image()
			check(data.get_size()==Vector2i(192,192) and data.has_mipmaps(),v+" "+channel)
			maps.append(data)
		var joints=0
		var pools=0
		var errors=0
		for x in 192:
			for y in 192:
				var r=maps[1].get_pixel(x,y).r
				var w=maps[2].get_pixel(x,y).r
				if r>.93:
					joints+=1
					if w>0: errors+=1
				if w>.85: pools+=1
		check(joints>5000 and pools>200 and pools<1900 and errors==0,v+" matte seams and sparse pools")
	change_scene_to_file("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn")
	await scene_changed
	var world=root.get_node("WorldState")
	world.ApplyWetness(.65)
	for target in [.08,.85]:
		await key(KEY_R)
		check(is_equal_approx(world.WorldWetness,target),"R "+str(target))
	var overlay=current_scene.get_node("TuomiokirkkoBlockBuilder/DebugOverlay")
	await key(KEY_F7)
	await physics_frame
	await process_frame
	check(overlay.is_processing(),"F7 enabled")
	if overlay.has_node("LocalLines"):
		check(overlay.get_node("LocalLines").mesh.get_surface_count()==1,"native fallback mesh")
	await key(KEY_F7)
	check(not overlay.is_processing(),"F7 disabled")
	# The fixed-step headless run can finish before the audio thread mixes once.
	for speaker in current_scene.find_children("*","AudioStreamPlayer3D",true,false):
		speaker.stop()
	await create_timer(.2).timeout
	OS.delay_msec(150)
	unload_current_scene()
	for i in 12: await process_frame
	change_scene_to_file("res://tools/visual_review/TexelYard.tscn")
	await scene_changed
	await key(KEY_F7)
	await process_frame
	var yard_overlay=current_scene.find_children("*","Node3D",false,false).filter(func(n): return n.get_script()!=null and n.get_script().resource_path.ends_with("DebugOverlay.cs"))
	check(yard_overlay.size()==1 and yard_overlay[0].is_processing(),"F7 yard grid")
	unload_current_scene()
	for i in 12: await process_frame
	quit(1 if failed else 0)
