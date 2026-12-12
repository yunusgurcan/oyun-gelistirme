extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var scene: PackedScene = load("res://scenes/platform_level.tscn")
	if scene == null:
		push_error("Platform sahnesi yüklenemedi")
		quit(1)
		return
	var level: Node2D = scene.instantiate()
	root.add_child(level)
	await physics_frame
	await physics_frame
	var player: CharacterBody2D = level.get_node("Player")
	var terrain: TileMapLayer = level.get_node("Terrain")
	var moving: AnimatableBody2D = level.get_node("MovingPlatform")
	var crate: RigidBody2D = level.get_node("Crate")
	var portal_sprite: Sprite2D = level.get_node("Portal/Sprite2D")
	var moving_start_x: float = moving.position.x
	var crate_start_y: float = crate.position.y
	var portal_start_red: float = portal_sprite.modulate.r
	if not InputMap.has_action("platform_jump") or not InputMap.has_action("platform_attack"):
		push_error("Input Map eylemleri eksik")
		quit(1)
		return
	var has_gamepad: bool = false
	var has_mouse: bool = false
	for event in InputMap.action_get_events("platform_jump"):
		if event is InputEventJoypadButton:
			has_gamepad = true
	for event in InputMap.action_get_events("platform_attack"):
		if event is InputEventMouseButton:
			has_mouse = true
	if not has_gamepad or not has_mouse:
		push_error("Gamepad/fare eşlemesi eksik")
		quit(1)
		return
	if not level.get_node("Sky") is Parallax2D or not player.get_node("Camera2D") is Camera2D:
		push_error("Kamera veya parallax eksik")
		quit(1)
		return
	if not level.get_node("Wall") is StaticBody2D or not level.get_node("Crate") is RigidBody2D or not level.get_node("MovingPlatform") is AnimatableBody2D:
		push_error("Fizik gövdeleri eksik")
		quit(1)
		return
	if not level.get_node("Portal/AnimationTree").active or not level.get_node("Portal/AnimationPlayer") is AnimationPlayer:
		push_error("AnimationPlayer/AnimationTree bağlantısı eksik")
		quit(1)
		return
	if terrain.get_used_cells().size() != 99:
		push_error("TileMapLayer hücre sayısı yanlış")
		quit(1)
		return
	var tile_data: TileData = terrain.tile_set.get_source(0).get_tile_data(Vector2i(0, 0), 0)
	if tile_data.get_collision_polygons_count(0) != 1:
		push_error("Tile çarpışma poligonu eksik")
		quit(1)
		return
	for i in 45:
		await physics_frame
	if absf(moving.position.x - moving_start_x) < 5 or crate.position.y <= crate_start_y + 5:
		push_error("Hareketli platform veya fizik sandığı hareket etmedi")
		quit(1)
		return
	if absf(portal_sprite.modulate.r - portal_start_red) < 0.05:
		push_error("AnimationTree kapı renk animasyonunu oynatmadı")
		quit(1)
		return
	if not player.is_on_floor() or player.position.y > 151:
		push_error("Oyuncu zeminde durmadı: %s" % player.position)
		quit(1)
		return
	var start_x: float = player.position.x
	Input.action_press("platform_right")
	for i in 8:
		await physics_frame
	Input.action_release("platform_right")
	if player.position.x <= start_x:
		push_error("Sağa hareket başarısız")
		quit(1)
		return
	var ground_y: float = player.position.y
	Input.action_press("platform_jump")
	await physics_frame
	Input.action_release("platform_jump")
	await physics_frame
	if player.position.y >= ground_y:
		push_error("Zıplama başlamadı")
		quit(1)
		return
	var enemy: Area2D = level.get_node("Drone")
	player.global_position = enemy.global_position + Vector2(-12, -8)
	Input.action_press("platform_attack")
	await physics_frame
	await physics_frame
	Input.action_release("platform_attack")
	if is_instance_valid(enemy):
		push_error("Yakın saldırı drone'u yenmedi")
		quit(1)
		return
	level.get_node("Star96").call("Collect")
	level.call("ReachExit")
	var hud: Label = level.get_node("Hud/Status")
	if not hud.text.contains("2 yıldız daha gerekli"):
		push_error("Erken çıkış engellenmedi")
		quit(1)
		return
	level.get_node("Star184").call("Collect")
	level.get_node("Star352").call("Collect")
	level.call("ReachExit")
	await process_frame
	await process_frame
	var result: Control = root.get_node_or_null("PlatformResult")
	if result == null or not result.get_node("Message").text.contains("KAZANDIN"):
		push_error("Kazanma sahnesi açılmadı")
		quit(1)
		return
	print("Modül 5 testi geçti: tile, çarpışma, input, hareket, zıplama, saldırı, yıldız ve kazanma")
	quit(0)
