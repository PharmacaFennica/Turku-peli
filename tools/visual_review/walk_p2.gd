extends SceneTree
var failed := false
func _initialize():
	call_deferred("run")
func press(code,down):
	var e=InputEventKey.new()
	e.keycode=code
	e.pressed=down
	Input.parse_input_event(e)
func run():
	change_scene_to_file("res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn")
	await scene_changed
	var p=current_scene.get_node("Player")
	p.rotation=Vector3.ZERO
	for sprint in [false,true]:
		press(KEY_SHIFT,sprint)
		for route in [[13,0,0,19,1],[19,1,3,13,0],[-38,-.05,8,-45,.30],[-45,.30,6,-38,-.05],[-62,.30,8,-70,.30],[-70,.30,10,-62,.30],[-19,-.05,8,-15,0],[-15,0,8,-19,-.05]]:
			p.position=Vector3(route[0],route[1]+.01,route[2])
			p.velocity=Vector3.ZERO
			for i in 8: await physics_frame
			var direction=signf(route[3]-route[0])
			var key=KEY_D if direction>0 else KEY_A
			press(key,true)
			for i in 320:
				await physics_frame
				if (p.position.x-route[3])*direction>=0: break
			press(key,false)
			var ok=(p.position.x-route[3])*direction>=0 and absf(p.position.y-route[4])<.06
			print("sprint=",sprint," ",route," ",p.position," ",ok)
			failed=failed or not ok
	press(KEY_SHIFT,false)
	unload_current_scene()
	for i in 60:
		await process_frame
		OS.delay_msec(8)
	quit(1 if failed else 0)

