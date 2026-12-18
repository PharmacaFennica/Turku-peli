extends SceneTree
# godot --headless --script res://tools/ArchitecturePixels.gd
const OUT := "res://assets_shared/textures/"

func _initialize() -> void:
	for clock in [false, true]:
		var color := Image.create(64, 64, false, Image.FORMAT_RGB8)
		var rough := Image.create(64, 64, false, Image.FORMAT_RGB8)
		for y in 64:
			for x in 64:
				var p := Vector2(x - 31.5, y - 31.5)
				var ink := Color("162333")
				var r := 0.18
				if clock:
					var d := p.length()
					var a := atan2(p.x, -p.y)
					var tick := absf(wrapf(a * 12, -PI, PI)) < 0.55
					var hand := p.distance_to(Geometry2D.get_closest_point_to_segment(p, Vector2.ZERO, Vector2(18,-11))) < 1.1
					hand = hand or p.distance_to(Geometry2D.get_closest_point_to_segment(p, Vector2.ZERO, Vector2(-12,-8))) < 1.6
					var gold := (d > 28 and d < 31) or (tick and d > 21 and d < 27) or hand or d < 3
					ink = Color("ffda79") if gold else Color("171b20")
					r = 0.34 if gold else 0.74
				else:
					var u := (x + y + 8) % 16
					var v := posmod(x - y + 8, 16)
					if u == 0 or v == 0:
						ink = Color("10151d")
						r = 0.68
					elif u == 1 or v == 1:
						ink = Color("526978")
					else:
						ink = Color("263c50").lightened(0.025 * ((x + y) / 16 % 4))
				color.set_pixel(x,y,ink)
				rough.set_pixel(x,y,Color(r,r,r))
		var base := OUT + ("west_clock" if clock else "leaded_glass")
		if color.save_png(base + "_albedo.png") != OK or rough.save_png(base + "_roughness.png") != OK:
			quit(1)
			return
	quit()
