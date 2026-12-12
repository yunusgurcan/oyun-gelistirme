extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var arena: Node2D = load("res://scenes/progression_arena.tscn").instantiate()
	arena.set("SaveFolderOverride", "user://module6_inventory_verifier")
	root.add_child(arena)
	await process_frame
	var grid: GridContainer = arena.get_node("Hud/InventoryPanel").get_child(0).get_child(1)
	var source: Control = grid.get_child(0)
	var target: Control = grid.get_child(1)
	if not target.call("_can_drop_data", Vector2.ZERO, 0):
		push_error("Slot sürükleme hedefi kabul etmedi")
		quit(1)
		return
	target.call("_drop_data", Vector2.ZERO, 0)
	if not source.get_child(0).text.contains("boş") or not target.get_child(0).text.contains("İksir x2"):
		push_error("Sürükle-bırak slotları taşımadı")
		quit(1)
		return
	arena.get_node("Player/Health").call("TakeDamage", 10, true)
	var use_event := InputEventMouseButton.new()
	use_event.button_index = MOUSE_BUTTON_LEFT
	use_event.pressed = true
	use_event.double_click = true
	target.call("_gui_input", use_event)
	if arena.get_node("Player/Health").get("Current") != 40 or not target.get_child(0).text.contains("İksir x1"):
		push_error("Çift tıkla iksir kullanımı çalışmadı")
		quit(1)
		return
	var drop_event := InputEventMouseButton.new()
	drop_event.button_index = MOUSE_BUTTON_RIGHT
	drop_event.pressed = true
	target.call("_gui_input", drop_event)
	if not target.get_child(0).text.contains("boş") or arena.get_node_or_null("Loot") == null:
		push_error("Sağ tıkla eşya bırakma çalışmadı")
		quit(1)
		return
	print("Modül 6 envanter arayüz testi geçti: slot taşıma, çift tık kullanma, sağ tık bırakma")
	quit(0)
