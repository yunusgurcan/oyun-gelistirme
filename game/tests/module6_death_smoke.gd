extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var arena: Node2D = load("res://scenes/progression_arena.tscn").instantiate()
	arena.set("SaveFolderOverride", "user://module6_death_verifier")
	root.add_child(arena)
	await process_frame
	var health: Node = arena.get_node("Player/Health")
	if health.call("TakeDamage", 999, true) != 40:
		push_error("Ölüm hasarı uygulanmadı")
		quit(1)
		return
	await process_frame
	if not arena.get("Ended") or not arena.get_node("Hud/Status").text.contains("KAYBETTİN"):
		push_error("Ölüm ekranı gösterilmedi")
		quit(1)
		return
	if not arena.get_node("SpawnManager/SpawnTimer").is_stopped():
		push_error("Ölümden sonra üretim devam ediyor")
		quit(1)
		return
	print("Modül 6 ölüm testi geçti: can sıfırı, üretimin durması ve kaybetme durumu")
	quit(0)
