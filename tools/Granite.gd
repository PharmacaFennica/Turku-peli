extends SceneTree
# Integer tile boundaries and periodic wet patches keep both axes seamless.
const SIZE = 192
const ROOT = "res://assets_shared/textures/granite_"
func _initialize():
	for v in ["a","b"]:
		if not generate(v,1911 if v=="a" else 1917):
			quit(1)
			return
	quit()

func generate(v:String, seed_value:int)->bool:
	var rng := RandomNumberGenerator.new()
	rng.seed=seed_value
	var color=Image.create(SIZE,SIZE,false,Image.FORMAT_RGB8)
	var rough=Image.create(SIZE,SIZE,false,Image.FORMAT_L8)
	var mask=Image.create(SIZE,SIZE,false,Image.FORMAT_L8)
	var phase=rng.randf()*TAU
	var pools=0
	for row in 32:
		var start=(row%2)*6+rng.randi_range(-2,2)
		var left=SIZE
		for i in 17:
			var width=rng.randi_range(maxi(8,left-14*(16-i)),mini(14,left-8*(16-i)))
			left-=width
			var tone=rng.randi_range(95,139)
			var warm=rng.randi_range(-6,8)
			var base=rng.randf_range(.62,.76)
			var cut=rng.randi_range(0,3)
			var exposure=rng.randf_range(.05,.4)
			for j in 6:
				for k in width:
					var x=posmod(start+k,SIZE)
					var y=row*6+j
					var joint=k==0 or j==0 or ((k==1 or k==width-1) and (j==1 or j==5) and (k+j+cut)%3==0)
					var edge=k==1 or j==1 or k==width-1 or j==5
					var wear=edge and rng.randf()<.17
					var grain=rng.randi_range(-9,9)
					var h=tone+grain+(13 if wear else (-10 if edge else 0))
					var r=base+grain*.002
					var u=x*TAU/SIZE
					var t=y*TAU/SIZE
					var basin=sin(2*u+phase)+.8*cos(3*t-u)+.45*sin(5*u+4*t+phase)
					var w=clampf(exposure+.66*smoothstep(.42,1.96,basin),.0,1.0)
					if wear: r=rng.randf_range(.40,.50)
					if w>.85:
						r=rng.randf_range(.24,.32)
						pools+=1
					if joint:
						h=46+grain
						r=.98
						w=0.0
					color.set_pixel(x,y,Color8(h+warm,h,h+3-warm))
					rough.set_pixel(x,y,Color(r,r,r))
					mask.set_pixel(x,y,Color(w,w,w))
			start+=width
		if left!=0: return false
	print("Granite ",v," pool fraction ",float(pools)/(SIZE*SIZE))
	return color.save_png(ROOT+v+"_albedo.png")==OK and rough.save_png(ROOT+v+"_roughness.png")==OK and mask.save_png(ROOT+v+"_wetness.png")==OK
