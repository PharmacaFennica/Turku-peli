extends SceneTree
var out: String
func _initialize():
	call_deferred("run")
func run():
	if DisplayServer.get_name()=="headless":
		quit(1)
		return
	out=OS.get_user_data_dir().path_join("P2_"+Time.get_datetime_string_from_system().replace(":","-"))
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--out="): out=ProjectSettings.globalize_path("res://"+arg.trim_prefix("--out=")).simplify_path()
	DirAccess.make_dir_recursive_absolute(out)
	print(out," ",root.size," ",RenderingServer.get_video_adapter_name())
	change_scene_to_file("res://tools/visual_review/TexelYard.tscn")
	await scene_changed
	var yard=current_scene
	yard.moving=false
	yard.phase=.5
	var saved=[]
	for m in yard.materials:
		saved.append([m.get_shader_parameter("albedo_tex"),m.get_shader_parameter("roughness_tex")])
	var sheet=Image.create(320*6,180*5,false,Image.FORMAT_RGB8)
	var neutral=Image.create(64,64,false,Image.FORMAT_RGB8)
	neutral.fill(Color(.6,.6,.6))
	var plain=ImageTexture.create_from_image(neutral)
	for mode in ["P1","P2","no_shadows","no_normal_snap","no_light_snap","flat_maps","grid","offset","limit32","limit48","limit64","roughness"]:
		yard.reference=mode=="P1"
		yard.snap=mode!="no_light_snap"
		yard.normals=mode!="no_normal_snap"
		yard.shadows=mode!="no_shadows"
		yard.debug={"grid":1,"offset":2,"limit32":3,"limit48":3,"limit64":3,"roughness":4}.get(mode,0)
		yard.density=int(mode.right(2)) if mode.begins_with("limit") else 48
		yard.configure()
		for j in yard.materials.size():
			var m=yard.materials[j]
			m.set_shader_parameter("albedo_tex",plain if mode=="flat_maps" else saved[j][0])
			m.set_shader_parameter("roughness_tex",plain if mode=="flat_maps" else saved[j][1])
		yard.pose(0)
		for j in 15: await process_frame
		await RenderingServer.frame_post_draw
		var still=root.get_texture().get_image()
		if still.save_png(out.path_join(mode+".png"))!=OK:
			quit(1)
			return
		if yard.debug!=0: continue
		var diff=0.0
		var count=0
		var last: Image
		for i in 30:
			yard.pose(i*.002)
			await RenderingServer.frame_post_draw
			var img=root.get_texture().get_image()
			var roi=img.get_region(Rect2i(480,480,320,180))
			roi.convert(Image.FORMAT_RGB8)
			sheet.blit_rect(roi,Rect2i(0,0,320,180),Vector2i(i%6*320,floori(i/6.0)*180))
			if i>0:
				for x in range(0,320,3):
					for y in range(0,180,3):
						diff+=absf(roi.get_pixel(x,y).get_luminance()-last.get_pixel(x,y).get_luminance())
						count+=1
			last=roi
		print("ROI ",mode," mean temporal change ",diff/count)
		sheet.save_png(out.path_join(mode+"_30.png"))
	unload_current_scene()
	quit()

