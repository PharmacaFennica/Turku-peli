@tool
extends EditorScript

# Aja Godot-editorissa: File -> Run (Ctrl+Shift+X)
# Lukitsee kaikki assets_shared/textures/*.png -tekstuurit Skarven-asetuksiin:
# Lossless (ei pakkausartefakteja) + Mipmaps muilta kuin kiveykseltä pois päältä.

func _run() -> void:
	var dir_path := "res://assets_shared/textures"
	var dir := DirAccess.open(dir_path)
	if dir == null:
		push_error("Kansiota ei löydy: " + dir_path)
		return

	var modified := 0
	dir.list_dir_begin()
	var f := dir.get_next()
	while f != "":
		if f.ends_with(".png.import"):
			var full := dir_path + "/" + f
			var cfg := ConfigFile.new()
			if cfg.load(full) == OK:
				cfg.set_value("params", "compress/mode", 0)
				var paving := f.begins_with("granite_") or f in ["cobblestone_wet_albedo.png.import", "cobblestone_wet_roughness.png.import"]
				cfg.set_value("params", "mipmaps/generate", paving)
				if paving:
					cfg.set_value("params", "detect_3d/compress_to", 0)
				cfg.save(full)
				modified += 1
		f = dir.get_next()
	dir.list_dir_end()

	EditorInterface.get_resource_filesystem().scan()
	print("[Projekti Aura] Päivitetty ", modified, " tekstuurin .import-tiedostoa (Lossless + kiveykselle mipmapit).")
