extends SceneTree


func _initialize() -> void:
	call_deferred("_run")


func _run() -> void:
	var level: Node2D = load("res://scenes/platform_level.tscn").instantiate()
	root.add_child(level)
	await process_frame
	level.call("TakeHit")
	level.call("TakeHit")
	var hud: Label = level.get_node("Hud/Status")
	if not hud.text.contains("CAN 2"):
		push_error("Hasar koruma süresi çalışmadı")
		quit(1)
		return
	await create_timer(1.05).timeout
	level.call("TakeHit")
	await create_timer(1.05).timeout
	level.call("TakeHit")
	await process_frame
	await process_frame
	var result: Control = root.get_node_or_null("PlatformResult")
	if result == null or not result.get_node("Message").text.contains("KAYBETTİN"):
		push_error("Kaybetme sahnesi açılmadı")
		quit(1)
		return
	print("Modül 5 kaybetme testi geçti: hasar koruması ve sonuç sahnesi")
	quit(0)
