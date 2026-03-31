extends Node2D

signal global_input_event(input_event: InputEvent)
signal global_input_event_ex(input_event_data: Resource)

var csharp_global_input_scene: PackedScene = preload("res://addons/global_input/autoloads/csharp/global_input.tscn")
static var csharp_global_input = null

func _enter_tree() -> void:
	csharp_global_input = csharp_global_input_scene.instantiate()

	csharp_global_input.connect("GlobalInputEvent", on_csharp_global_input_event)
	csharp_global_input.connect("GlobalInputEventEx", on_csharp_global_input_event_ex)

	add_child(csharp_global_input)
	pass


static func is_action_just_pressed(action: String) -> bool:
	return csharp_global_input.call("IsActionJustPressed", action)

static func is_action_pressed(action: String) -> bool:
	return csharp_global_input.call("IsActionPressed", action)

static func is_action_just_released(action: String) -> bool:
	return csharp_global_input.call("IsActionJustReleased", action)


func on_csharp_global_input_event(input_event: InputEvent) -> void:
	global_input_event.emit(input_event)

func on_csharp_global_input_event_ex(input_event_data: Resource) -> void:
	global_input_event_ex.emit(input_event_data)
