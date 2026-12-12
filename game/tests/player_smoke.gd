extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var scene: PackedScene = load("res://scenes/main.tscn")
	var main: Node2D = scene.instantiate()
	root.add_child(main)
	var player: CharacterBody2D = main.get_node("Player")
	var start_x: float = player.position.x
	Input.action_press("ui_right")
	await physics_frame
	await physics_frame
	Input.action_release("ui_right")
	if player.position.x <= start_x:
		push_error("Oyuncu sağa hareket etmedi.")
		quit(1)
		return
	print("Oyuncu hareket testi geçti: ", start_x, " -> ", player.position.x)
	quit(0)
