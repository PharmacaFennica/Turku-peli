extends "res://tools/visual_review/review.gd"

# Reuse the frozen P0 scene and lights. Capture just the P2.1 diagnostic.
func capture(_label: String) -> bool:
	return true

func measure(tag: String):
	if tag != "w065": return
	var paving: ShaderMaterial
	for node in current_scene.find_children("*","MeshInstance3D",true,false):
		var mat = node.material_override
		if mat is ShaderMaterial and mat.get_shader_parameter("stabilize_paving") == true:
			paving = mat
			break
	if not paving:
		fail("Paving material missing")
		return
	# Always reconstruct the original P2.1 material, including after P3.
	paving.set_shader_parameter("granite",false)
	for channel in ["albedo","roughness"]:
		var original=load("res://assets_shared/textures/cobblestone_wet_"+channel+".png")
		paving.set_shader_parameter(channel+"_tex",original)
		paving.set_shader_parameter("paving_color" if channel=="albedo" else "paving_roughness",original)
	for key in ["paving_color", "paving_roughness"]:
		var tex: Texture2D = paving.get_shader_parameter(key)
		if not tex or not tex.get_image().has_mipmaps():
			fail("Mipmaps missing on "+key)
			return
	var areas = [Rect2i(320,335,640,50),Rect2i(320,530,640,120)]
	report["motion"] = "stone view, 30 frames, 2 mm per frame along camera X, wetness 0.65"
	report["areas"] = str(areas)
	for mode in ["P2","P21","P21_no_shadows"]:
		paving.set_shader_parameter("stabilize_paving",mode!="P2")
		if mode=="P21_no_shadows":
			for light in current_scene.find_children("*","Light3D",true,false):
				light.shadow_enabled=false
		pose("stone")
		await settle(20)
		var origin := cam.position
		var previous: Image
		var sums := [0.0,0.0]
		var counts := [0,0]
		for i in 30:
			cam.position = origin + cam.basis.x * (i * 0.002)
			await RenderingServer.frame_post_draw
			var img := root.get_texture().get_image()
			if i==0:
				if img.get_size()!=Vector2i(1280,720) or img.save_png(output.path_join(mode+".png"))!=OK:
					fail("Capture failed")
					return
			else:
				for k in areas.size():
					var area: Rect2i = areas[k]
					for y in range(area.position.y,area.end.y,2):
						for x in range(area.position.x,area.end.x,2):
							sums[k]+=absf(img.get_pixel(x,y).get_luminance()-previous.get_pixel(x,y).get_luminance())
							counts[k]+=1
			previous=img
		report[mode]=[sums[0]/counts[0],sums[1]/counts[1]]
		print(mode," far / near ",report[mode])
