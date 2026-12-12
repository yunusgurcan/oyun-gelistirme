extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var arena: Node2D = load("res://scenes/progression_arena.tscn").instantiate()
	arena.set("SaveFolderOverride", "user://module6_projectile_verifier")
	root.add_child(arena)
	for i in 40:
		await physics_frame
	arena.call("ForceSpawn")
	arena.get_node("SpawnManager/SpawnTimer").stop()
	var enemy: CharacterBody2D = arena.get_node("ArenaEnemy")
	var health_before: int = enemy.get_node("Health").get("Current")
	if not arena.call("SelectWeapon", 1) or not arena.call("TryAttack"):
		push_error("Yay mermisi üretilemedi")
		quit(1)
		return
	for i in 65:
		await physics_frame
	if not is_instance_valid(enemy) or enemy.get_node("Health").get("Current") >= health_before:
		push_error("Yay mermisi hedefe çarpmadı")
		quit(1)
		return
	var health_after_bow: int = enemy.get_node("Health").get("Current")
	if not arena.call("SelectWeapon", 2) or not arena.call("TryAttack"):
		push_error("Takipli asa mermileri üretilemedi")
		quit(1)
		return
	var homing_count: int = 0
	for child in arena.get_children():
		if child.name.begins_with("ArenaProjectile") and child.get("Homing"):
			homing_count += 1
	if homing_count != 3:
		push_error("Üç takipli mermi bekleniyor: %s" % homing_count)
		quit(1)
		return
	for i in 60:
		await physics_frame
	if is_instance_valid(enemy) and enemy.get_node("Health").get("Current") >= health_after_bow:
		push_error("Takipli mermiler hasar vermedi")
		quit(1)
		return
	print("Modül 6 mermi testi geçti: yay isabeti ve üç takipli asa mermisi")
	quit(0)
