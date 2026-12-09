# Godot Global Input Addon

A GDExtension for Godot 4.1+ that tracks and injects OS-level input using [SharpHook](https://github.com/kdgarner01/SharpHook) / uIOHook, so input keeps working **while the game window is unfocused or in the background** — something the built-in `Input` singleton cannot do.

Replaces the older GDScript/C# autoload implementation with a native GDExtension.

## Classes

### `GlobalInput` (static, no instance)

Pull-based queries with `Input`-style parity, fed by a process-global hook:

| Method | Description |
| --- | --- |
| `is_key_pressed(key)` / `is_physical_key_pressed(key)` | Key state, OS-wide |
| `is_mouse_button_pressed(button)` | Mouse button state |
| `get_mouse_position()` | Screen-space position in pixels (not viewport space) |
| `get_last_mouse_velocity()` / `get_last_mouse_speed()` | Per-frame mouse motion |
| `get_modifiers()` | Active modifier key mask |
| `get_wheel_delta(horizontal = false)` | Wheel amount for the current frame |
| `is_action_pressed(action)` / `is_action_just_pressed()` / `is_action_just_released()` | Input Map actions matched against OS-level events |
| `get_action_strength()` / `get_action_raw_strength()` / `get_axis()` / `get_vector()` | Analog-style action queries |
| `start()` / `stop()` / `is_running()` / `has_bridge()` / `get_last_error()` | Hook lifecycle |

Differences from `Input`: no InputEvent stream is synthesized (state is a snapshot read under a mutex), and there is no joypad backend (joypad accessors always return empty/0).

```gdscript
func _process(_delta):
    if GlobalInput.is_key_pressed(KEY_SPACE):
        jump()
    var dir := GlobalInput.get_vector(
        "ui_left", "ui_right", "ui_up", "ui_down")
```

### `SharpHook` (RefCounted, event-driven)

Registers a listener on the shared hook and emits signals on the main thread:

- `key_pressed(key, raw_vk, modifiers)` / `key_released(...)` / `key_typed(text, modifiers)`
- `mouse_pressed(button, position, modifiers)` / `mouse_released(...)` / `mouse_moved(position, modifiers)` / `mouse_dragged(...)`
- `mouse_wheel(direction, delta, position, modifiers)`
- `hook_state_changed(enabled)`

Methods: `start(hook_types = HOOK_ALL)`, `stop()`, `is_running()`, `has_bridge()`, `get_last_error()`, plus `simulate_*` helpers. `HookType` enum: `HOOK_ALL`, `HOOK_KEYBOARD`, `HOOK_MOUSE`.

```gdscript
var hook := SharpHook.new()

func _ready():
    hook.key_typed.connect(func(text, _mods): label.text += text)
    hook.start(SharpHook.HOOK_KEYBOARD)
```

### `SimulatedInput` (static)

Injects OS-level input through the same bridge. Injection goes to whatever window has focus — indistinguishable from real hardware input. Modifiers are not implicit: press/release CTRL/SHIFT/ALT/META around the keys they modify.

`press_key(key)`, `release_key(key)`, `tap_key(key)`, `type_text(text)`, `move_mouse(screen_position)`, `press_mouse_button(button)`, `release_mouse_button(button)`, `click(button, count)`, `scroll(delta, horizontal)`, `has_bridge()`, `get_last_error()`. All return `OK`, `ERR_UNAVAILABLE` or `ERR_INVALID_PARAMETER`.

## Installation

Copy `addons/global_input` into your project; Godot loads `global_input.gdextension` automatically. Requires Godot 4.1+.

Prebuilt binaries are bundled for Windows x86_64 (debug and release) and Linux x86_64 (release). On any platform without the SharpHook bridge (macOS, mobile, web), `has_bridge()` returns `false` and simulation calls return `ERR_UNAVAILABLE`.

## Notes

- Windows binaries depend on `SharpHookBridge.dll` and `uiohook.dll` shipped next to `GlobalInput.dll` in `addons/global_input/windows/`.
- `GlobalInput` starts its hook automatically at module init; no setup needed for pull-based queries.
- Built from a godot-cpp GDExtension with SCons; binaries in this repo are prebuilt.