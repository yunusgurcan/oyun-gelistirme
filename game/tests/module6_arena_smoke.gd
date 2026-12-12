extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var scene: PackedScene = load("res://scenes/progression_arena.tscn")
	if scene == null:
		push_error("Arena sahnesi yüklenemedi")
		quit(1)
		return
	var arena: Node2D = scene.instantiate()
	arena.set("SaveFolderOverride", "user://module6_arena_verifier")
	root.add_child(arena)
	await process_frame
	if not arena.get_node("Hud/Status").text.contains("CAN 40/40"):
		push_error("Arena HUD başlangıcı yanlış")
		quit(1)
		return
	arena.call("ForceSpawn")
	await physics_frame
	var enemy: CharacterBody2D = arena.get_node_or_null("ArenaEnemy")
	if enemy == null:
		push_error("Spawn Manager düşman üretmedi")
		quit(1)
		return
	var player: CharacterBody2D = arena.get_node("Player")
	player.global_position = enemy.global_position + Vector2(-17, 0)
	var health_before: int = enemy.get_node("Health").get("Current")
	if not arena.call("TryAttack"):
		push_error("Yakın saldırı başlatılamadı")
		quit(1)
		return
	await physics_frame
	await physics_frame
	if enemy.get_node("Health").get("Current") >= health_before:
		push_error("Hitbox düşman hurtbox'ına hasar vermedi")
		quit(1)
		return
	if arena.call("TryAttack"):
		push_error("Saldırı cooldown çalışmadı")
		quit(1)
		return
	player.position = Vector2(48, 120)
	await create_timer(0.4).timeout
	if not arena.call("SelectWeapon", 1) or not arena.call("TryAttack"):
		push_error("Yay atışı yapılamadı")
		quit(1)
		return
	var bow_projectiles: int = 0
	for child in arena.get_children():
		if child.name.begins_with("ArenaProjectile"):
			bow_projectiles += 1
	if bow_projectiles != 1:
		push_error("Yay tek mermi üretmedi: %s" % bow_projectiles)
		quit(1)
		return
	await create_timer(0.6).timeout
	if not arena.call("SelectWeapon", 2) or not arena.call("TryAttack"):
		push_error("Asa atışı yapılamadı")
		quit(1)
		return
	var staff_projectiles: int = 0
	for child in arena.get_children():
		if child.name.begins_with("ArenaProjectile"):
			staff_projectiles += 1
	if staff_projectiles < 3:
		push_error("Asa çoklu mermi üretmedi: %s" % staff_projectiles)
		quit(1)
		return
	if not arena.call("BuyPotion") or arena.get("Gold") != 3:
		push_error("İksir satın alma / fiyat hatalı")
		quit(1)
		return
	var player_health: Node = arena.get_node("Player/Health")
	player_health.call("TakeDamage", 10, true)
	if not arena.call("UseFirstPotion") or player_health.get("Current") != 40:
		push_error("İksir kullanımı canı yenilemedi")
		quit(1)
		return
	if arena.call("UpgradeEquipped"):
		push_error("Altın yetersizken silah gelişti")
		quit(1)
		return
	if not arena.call("SaveNow", 2):
		push_error("Slot 3 kaydı yazılamadı")
		quit(1)
		return
	if not FileAccess.file_exists("user://module6_arena_verifier/slot_2.json"):
		push_error("Kayıt dosyası yok")
		quit(1)
		return
	if not arena.call("DropItemAt", 0) or not arena.call("LoadNow", 2):
		push_error("Envanter geri yüklenemedi")
		quit(1)
		return
	if not arena.call("DropItemAt", 0):
		push_error("Yüklenen çanta boş")
		quit(1)
		return
	print("Modül 6 arena testi geçti: yakın/uzak savaş, cooldown, mermi, mağaza, kayıt ve yükleme")
	quit(0)
