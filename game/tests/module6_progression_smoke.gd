extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _kill_wave(arena: Node2D, quota: int) -> bool:
	for i in quota:
		arena.call("ForceSpawn")
		var target: CharacterBody2D = null
		for child in arena.get_children():
			if child is CharacterBody2D and child != arena.get_node("Player") and not child.is_queued_for_deletion():
				target = child
				break
		if target == null or target.call("ReceiveDamage", 999, true) <= 0:
			return false
		await process_frame
	return true


func _run() -> void:
	var arena: Node2D = load("res://scenes/progression_arena.tscn").instantiate()
	arena.set("SaveFolderOverride", "user://module6_progression_verifier")
	arena.get_node("SpawnManager").set("BaseWaveSeconds", 0.1)
	root.add_child(arena)
	await process_frame
	if not await _kill_wave(arena, 5):
		push_error("Birinci dalga öldürülemedi")
		quit(1)
		return
	if arena.get("Level") < 2 or arena.get("Gold") != 30 or not arena.get_node("Hud/SkillPanel").visible:
		push_error("XP, altın veya yetenek seçimi çalışmadı")
		quit(1)
		return
	var loot: Area2D = arena.get_node_or_null("Loot")
	if loot == null:
		push_error("Düşman ganimeti düşmedi")
		quit(1)
		return
	arena.get_node("Player").global_position = loot.global_position
	for i in 8:
		await physics_frame
	if is_instance_valid(loot):
		push_error("Ganimet temasla toplanmadı")
		quit(1)
		return
	var unlocked: bool = false
	for skill_id in [0, 1, 4]:
		if arena.call("UnlockSkillById", skill_id):
			unlocked = true
			break
	if not unlocked:
		push_error("Sunulan rastgele yeteneklerden biri açılamadı")
		quit(1)
		return
	if not arena.call("BuyPotion") or not arena.call("UpgradeEquipped"):
		push_error("Mağaza veya silah geliştirme çalışmadı")
		quit(1)
		return
	await create_timer(2.3).timeout
	if arena.get("Wave") != 2:
		push_error("İkinci dalga başlamadı")
		quit(1)
		return
	if not await _kill_wave(arena, 7):
		push_error("İkinci dalga öldürülemedi")
		quit(1)
		return
	await create_timer(4.3).timeout
	if arena.get("Wave") != 3:
		push_error("Üçüncü dalga başlamadı")
		quit(1)
		return
	if not await _kill_wave(arena, 9):
		push_error("Üçüncü dalga öldürülemedi")
		quit(1)
		return
	await create_timer(6.3).timeout
	if not arena.get("Ended") or not arena.get_node("Hud/Status").text.contains("KAZANDIN"):
		push_error("Üç dalgadan sonra kazanma durumu yok")
		quit(1)
		return
	if not FileAccess.file_exists("user://module6_progression_verifier/high_score.json"):
		push_error("Yüksek skor dosyası yazılmadı")
		quit(1)
		return
	if not arena.call("LoadNow", 0) or not arena.get("Won") or not arena.get("Ended"):
		push_error("Tamamlanmış oyun kaydı geri yüklenmedi")
		quit(1)
		return
	print("Modül 6 ilerleme testi geçti: 21 düşman, 3 dalga, XP, yetenek, mağaza ve zafer")
	quit(0)
