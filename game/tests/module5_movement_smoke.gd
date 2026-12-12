extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var lab: Node2D = load("res://scenes/movement_lab.tscn").instantiate()
	root.add_child(lab)
	var player: CharacterBody2D = lab.get_node("Player")
	Input.action_press("ui_right")
	Input.action_press("ui_down")
	await physics_frame
	await physics_frame
	if player.velocity.x <= 0 or player.velocity.y <= 0:
		push_error("Sekiz yönlü çapraz hareket çalışmadı")
		quit(1)
		return
	player.set("EightWay", false)
	await physics_frame
	Input.action_release("ui_right")
	Input.action_release("ui_down")
	if player.velocity.x != 0 and player.velocity.y != 0:
		push_error("Dört yönlü modda çapraz hareket kaldı")
		quit(1)
		return
	print("Modül 5 yön testi geçti: 8 yön ve 4 yön")
	quit(0)
