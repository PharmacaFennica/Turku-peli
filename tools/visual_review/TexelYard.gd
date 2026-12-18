extends Node3D

const P2 = preload("res://shaders/texel_snapped_pbr.gdshader")
var previous := Shader.new()
var materials: Array[ShaderMaterial] = []
var lamp := OmniLight3D.new()
var sun := DirectionalLight3D.new()
var camera := Camera3D.new()
var phase := 0.0
var moving := true
var debug := 0
var density := 48
var reference := false
var snap := true
var normals := true
var shadows := true


func part(mesh: PrimitiveMesh, pos: Vector3, texture: String, local := false):
	var m := ShaderMaterial.new()
	m.shader = P2
	for channel in ["albedo","roughness"]:
		m.set_shader_parameter(channel+"_tex",load("res://assets_shared/textures/"+texture+"_"+channel+".png"))
	m.set_shader_parameter("use_world_planar_uv",not local)
	materials.append(m)
	var node := MeshInstance3D.new()
	node.mesh = mesh
	node.material_override = m
	node.position = pos
	add_child(node)
	return node

func box(size: Vector3, pos: Vector3, texture: String):
	var mesh := BoxMesh.new()
	mesh.size = size
	return part(mesh,pos,texture)

func _ready():
	if OS.is_debug_build():
		var overlay = load("res://core_cs/Integrations/DebugOverlay.cs").new()
		add_child(overlay)
	previous.code = FileAccess.get_file_as_string("res://tools/visual_review/P1_reference.txt")
	box(Vector3(12,.1,12),Vector3(0,-.05,0),"cobblestone_wet")
	box(Vector3(7,3,.2),Vector3(0,1.5,-2.1),"cathedral_brick")
	box(Vector3(7.4,.15,2.4),Vector3(0,3.35,-2),"cathedral_copper").rotation.x=.46
	box(Vector3(1,.02,1),Vector3(0,.01,1.25),"plaster_ochre")
	box(Vector3(.85,.85,.85),Vector3(-.85,.425,-.15),"wood_planks")
	var trunk := CylinderMesh.new()
	trunk.top_radius=.24
	trunk.bottom_radius=.33
	trunk.height=2.7
	trunk.radial_segments=16
	part(trunk,Vector3(1.35,1.35,-.65),"wood_planks")
	add_child(sun)
	sun.rotation_degrees=Vector3(-42,-35,0)
	sun.light_color=Color(.68,.81,1)
	add_child(lamp)
	lamp.light_color=Color(1,.62,.27)
	lamp.light_energy=4
	lamp.omni_range=7
	add_child(camera)
	camera.fov=52
	camera.make_current()
	pose(0)
	configure()

func pose(x: float):
	camera.position=Vector3(0,1.32,4.1)
	camera.look_at(Vector3(0,1,-.5))
	camera.position.x=x
	lamp.position=Vector3(sin(phase)*2.1,1.85,.65)

func configure():
	sun.shadow_enabled=shadows
	lamp.shadow_enabled=shadows
	for m in materials:
		m.shader=previous if reference else P2
		m.set_shader_parameter("snap_light_vertex",snap)
		m.set_shader_parameter("snap_normal",normals)
		m.set_shader_parameter("texels_per_meter",float(density))
		if not reference:
			m.set_shader_parameter("debug_view",debug)
			m.set_shader_parameter("max_snap_offset",0.0)
		else:
			m.set_shader_parameter("max_snap_offset",.045)
	print("P1=",reference," px/m=",density," debug=",debug," light=",snap," normal=",normals," shadows=",shadows)

func _process(dt):
	if moving:
		phase+=dt
		pose(0)

func _unhandled_key_input(event):
	if not event.pressed or event.echo: return
	match event.keycode:
		KEY_0,KEY_1,KEY_2,KEY_3,KEY_4:
			debug=event.keycode-KEY_0
			reference=false
		KEY_B: reference=not reference
		KEY_T: density={32:48,48:64,64:32}[density]
		KEY_L: snap=not snap
		KEY_N: normals=not normals
		KEY_S: shadows=not shadows
		KEY_SPACE: moving=not moving
		_: return
	configure()

