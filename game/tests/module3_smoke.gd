extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var gallery: Node2D = load("res://scenes/animation_gallery.tscn").instantiate()
	root.add_child(gallery)
	await process_frame
	var sprites: Array[AnimatedSprite2D] = []
	for child in gallery.get_children():
		if child is AnimatedSprite2D:
			sprites.append(child)
	if sprites.size() != 19:
		push_error("Galeride 19 karakter animasyonu bekleniyor: %s" % sprites.size())
		quit(1)
		return
	var character: AnimatedSprite2D = sprites[0]
	if character.sprite_frames.get_frame_count("idle_down") != 4:
		push_error("Idle kare sayısı yanlış")
		quit(1)
		return
	if character.sprite_frames.get_frame_count("combo_down") != 8:
		push_error("Kombo kare sayısı yanlış")
		quit(1)
		return
	print("Modül 3 galeri testi geçti: ", sprites.size(), " animasyon")
	quit(0)
