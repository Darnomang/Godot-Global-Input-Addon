using Godot;
using System;
using System.Collections.Generic;
using SharpHook;
using SharpHook.Data;

public partial class GlobalInput : Node
{
    static EventLoopGlobalHook hook;

    static readonly Dictionary<string, string[]> GodotEventToSharpHookEventMap = new()
    {
        {Key.None.ToString(), new string[] {KeyCode.VcUndefined.ToString()}},

        {Key.Escape.ToString(), new string[] {KeyCode.VcEscape.ToString()}},
        {Key.F1.ToString(), new string[] {KeyCode.VcF1.ToString()}},
        {Key.F2.ToString(), new string[] {KeyCode.VcF2.ToString()}},
        {Key.F3.ToString(), new string[] {KeyCode.VcF3.ToString()}},
        {Key.F4.ToString(), new string[] {KeyCode.VcF4.ToString()}},
        {Key.F5.ToString(), new string[] {KeyCode.VcF5.ToString()}},
        {Key.F6.ToString(), new string[] {KeyCode.VcF6.ToString()}},
        {Key.F7.ToString(), new string[] {KeyCode.VcF7.ToString()}},
        {Key.F8.ToString(), new string[] {KeyCode.VcF8.ToString()}},
        {Key.F9.ToString(), new string[] {KeyCode.VcF9.ToString()}},
        {Key.F10.ToString(), new string[] {KeyCode.VcF10.ToString()}},
        {Key.F11.ToString(), new string[] {KeyCode.VcF11.ToString()}},
        {Key.F12.ToString(), new string[] {KeyCode.VcF12.ToString()}},
        {Key.F13.ToString(), new string[] {KeyCode.VcF13.ToString()}},
        {Key.F14.ToString(), new string[] {KeyCode.VcF14.ToString()}},
        {Key.F15.ToString(), new string[] {KeyCode.VcF15.ToString()}},
        {Key.F16.ToString(), new string[] {KeyCode.VcF16.ToString()}},
        {Key.F17.ToString(), new string[] {KeyCode.VcF17.ToString()}},
        {Key.F18.ToString(), new string[] {KeyCode.VcF18.ToString()}},
        {Key.F19.ToString(), new string[] {KeyCode.VcF19.ToString()}},
        {Key.F20.ToString(), new string[] {KeyCode.VcF20.ToString()}},
        {Key.F21.ToString(), new string[] {KeyCode.VcF21.ToString()}},
        {Key.F22.ToString(), new string[] {KeyCode.VcF22.ToString()}},
        {Key.F23.ToString(), new string[] {KeyCode.VcF23.ToString()}},
        {Key.F24.ToString(), new string[] {KeyCode.VcF24.ToString()}},

        {Key.Quoteleft.ToString(), new string[] {KeyCode.VcBackQuote.ToString()}},
        {Key.Key0.ToString(), new string[] {KeyCode.Vc0.ToString()}},
        {Key.Key1.ToString(), new string[] {KeyCode.Vc1.ToString()}},
        {Key.Key2.ToString(), new string[] {KeyCode.Vc2.ToString()}},
        {Key.Key3.ToString(), new string[] {KeyCode.Vc3.ToString()}},
        {Key.Key4.ToString(), new string[] {KeyCode.Vc4.ToString()}},
        {Key.Key5.ToString(), new string[] {KeyCode.Vc5.ToString()}},
        {Key.Key6.ToString(), new string[] {KeyCode.Vc6.ToString()}},
        {Key.Key7.ToString(), new string[] {KeyCode.Vc7.ToString()}},
        {Key.Key8.ToString(), new string[] {KeyCode.Vc8.ToString()}},
        {Key.Key9.ToString(), new string[] {KeyCode.Vc9.ToString()}},
        {Key.Minus.ToString(), new string[] {KeyCode.VcMinus.ToString()}},
        {Key.Equal.ToString(), new string[] {KeyCode.VcEquals.ToString()}},
        {Key.Backspace.ToString(), new string[] {KeyCode.VcBackspace.ToString()}},

        {Key.Tab.ToString(), new string[] {KeyCode.VcTab.ToString()}},
        {Key.Capslock.ToString(), new string[] {KeyCode.VcCapsLock.ToString()}},

        {Key.A.ToString(), new string[] {KeyCode.VcA.ToString()}},
        {Key.B.ToString(), new string[] {KeyCode.VcB.ToString()}},
        {Key.C.ToString(), new string[] {KeyCode.VcC.ToString()}},
        {Key.D.ToString(), new string[] {KeyCode.VcD.ToString()}},
        {Key.E.ToString(), new string[] {KeyCode.VcE.ToString()}},
        {Key.F.ToString(), new string[] {KeyCode.VcF.ToString()}},
        {Key.G.ToString(), new string[] {KeyCode.VcG.ToString()}},
        {Key.H.ToString(), new string[] {KeyCode.VcH.ToString()}},
        {Key.I.ToString(), new string[] {KeyCode.VcI.ToString()}},
        {Key.J.ToString(), new string[] {KeyCode.VcJ.ToString()}},
        {Key.K.ToString(), new string[] {KeyCode.VcK.ToString()}},
        {Key.L.ToString(), new string[] {KeyCode.VcL.ToString()}},
        {Key.M.ToString(), new string[] {KeyCode.VcM.ToString()}},
        {Key.N.ToString(), new string[] {KeyCode.VcN.ToString()}},
        {Key.O.ToString(), new string[] {KeyCode.VcO.ToString()}},
        {Key.P.ToString(), new string[] {KeyCode.VcP.ToString()}},
        {Key.Q.ToString(), new string[] {KeyCode.VcQ.ToString()}},
        {Key.R.ToString(), new string[] {KeyCode.VcR.ToString()}},
        {Key.S.ToString(), new string[] {KeyCode.VcS.ToString()}},
        {Key.T.ToString(), new string[] {KeyCode.VcT.ToString()}},
        {Key.U.ToString(), new string[] {KeyCode.VcU.ToString()}},
        {Key.V.ToString(), new string[] {KeyCode.VcV.ToString()}},
        {Key.W.ToString(), new string[] {KeyCode.VcW.ToString()}},
        {Key.X.ToString(), new string[] {KeyCode.VcX.ToString()}},
        {Key.Y.ToString(), new string[] {KeyCode.VcY.ToString()}},
        {Key.Z.ToString(), new string[] {KeyCode.VcZ.ToString()}},

        {Key.Bracketleft.ToString(), new string[] {KeyCode.VcOpenBracket.ToString()}},
        {Key.Bracketright.ToString(), new string[] {KeyCode.VcCloseBracket.ToString()}},
        {Key.Backslash.ToString(), new string[] {KeyCode.VcBackslash.ToString()}},
        {Key.Semicolon.ToString(), new string[] {KeyCode.VcSemicolon.ToString()}},
        {Key.Quotedbl.ToString(), new string[] {KeyCode.VcQuote.ToString()}},
        {Key.Enter.ToString(), new string[] {KeyCode.VcEnter.ToString()}},
        {Key.Comma.ToString(), new string[] {KeyCode.VcComma.ToString()}},
        {Key.Period.ToString(), new string[] {KeyCode.VcPeriod.ToString()}},
        {Key.Slash.ToString(), new string[] {KeyCode.VcSlash.ToString()}},
        {Key.Space.ToString(), new string[] {KeyCode.VcSpace.ToString()}},

        {Key.Print.ToString(), new string[] {KeyCode.VcPrintScreen.ToString()}},
        {Key.Insert.ToString(), new string[] {KeyCode.VcInsert.ToString()}},
        {Key.Home.ToString(), new string[] {KeyCode.VcHome.ToString()}},
        {Key.Pageup.ToString(), new string[] {KeyCode.VcPageUp.ToString()}},
        {Key.Delete.ToString(), new string[] {KeyCode.VcDelete.ToString()}},
        {Key.End.ToString(), new string[] {KeyCode.VcEnd.ToString()}},
        {Key.Pagedown.ToString(), new string[] {KeyCode.VcPageDown.ToString()}},

        {Key.Down.ToString(), new string[] {KeyCode.VcDown.ToString()}},
        {Key.Up.ToString(), new string[] {KeyCode.VcUp.ToString()}},
        {Key.Right.ToString(), new string[] {KeyCode.VcRight.ToString()}},
        {Key.Left.ToString(), new string[] {KeyCode.VcLeft.ToString()}},

        {Key.Numlock.ToString(), new string[] {KeyCode.VcNumLock.ToString()}},
        {Key.Kp0.ToString(), new string[] {KeyCode.VcNumPad0.ToString()}},
        {Key.Kp1.ToString(), new string[] {KeyCode.VcNumPad1.ToString()}},
        {Key.Kp2.ToString(), new string[] {KeyCode.VcNumPad2.ToString()}},
        {Key.Kp3.ToString(), new string[] {KeyCode.VcNumPad3.ToString()}},
        {Key.Kp4.ToString(), new string[] {KeyCode.VcNumPad4.ToString()}},
        {Key.Kp5.ToString(), new string[] {KeyCode.VcNumPad5.ToString()}},
        {Key.Kp6.ToString(), new string[] {KeyCode.VcNumPad6.ToString()}},
        {Key.Kp7.ToString(), new string[] {KeyCode.VcNumPad7.ToString()}},
        {Key.Kp8.ToString(), new string[] {KeyCode.VcNumPad8.ToString()}},
        {Key.Kp9.ToString(), new string[] {KeyCode.VcNumPad9.ToString()}},
        {Key.KpDivide.ToString(), new string[] {KeyCode.VcNumPadDivide.ToString()}},
        {Key.KpMultiply.ToString(), new string[] {KeyCode.VcNumPadMultiply.ToString()}},
        {Key.KpSubtract.ToString(), new string[] {KeyCode.VcNumPadSubtract.ToString()}},
        {Key.KpAdd.ToString(), new string[] {KeyCode.VcNumPadAdd.ToString()}},
        {Key.KpPeriod.ToString(), new string[] {KeyCode.VcNumPadDecimal.ToString()}},
        {Key.KpEnter.ToString(), new string[] {KeyCode.VcNumPadEnter.ToString()}},

        {Key.Shift.ToString(), new string[] {KeyCode.VcLeftShift.ToString(), KeyCode.VcRightShift.ToString()}},
        {Key.Ctrl.ToString(), new string[] {KeyCode.VcLeftControl.ToString(), KeyCode.VcRightControl.ToString()}},
        {Key.Alt.ToString(), new string[] {KeyCode.VcLeftAlt.ToString(), KeyCode.VcRightAlt.ToString()}},
        {Key.Meta.ToString(), new string[] {KeyCode.VcLeftMeta.ToString(), KeyCode.VcRightMeta.ToString()}},

        {"Mouse" + Godot.MouseButton.Left.ToString(), new string[] {SharpHook.Data.MouseButton.Button1.ToString()}},
        {"Mouse" + Godot.MouseButton.Right.ToString(), new string[] {SharpHook.Data.MouseButton.Button2.ToString()}},
        {"Mouse" + Godot.MouseButton.Middle.ToString(), new string[] {SharpHook.Data.MouseButton.Button3.ToString()}},
        {"Mouse" + Godot.MouseButton.Xbutton1.ToString(), new string[] {SharpHook.Data.MouseButton.Button4.ToString()}},
        {"Mouse" + Godot.MouseButton.Xbutton2.ToString(), new string[] {SharpHook.Data.MouseButton.Button5.ToString()}},

        {"Mouse" + Godot.MouseButton.WheelUp.ToString(), new string[] {"WheelUp"}},
        {"Mouse" + Godot.MouseButton.WheelDown.ToString(), new string[] {"WheelDown"}},
        {"Mouse" + Godot.MouseButton.WheelLeft.ToString(), new string[] {"WheelLeft"}},
        {"Mouse" + Godot.MouseButton.WheelRight.ToString(), new string[] {"WheelRight"}},
    };
    static readonly Dictionary<string, string> SharpHookEventToGodotEventMap = new()
    {
        {KeyCode.VcUndefined.ToString(), Key.None.ToString()},

        {KeyCode.VcF1.ToString(), Key.F1.ToString()},
        {KeyCode.VcF2.ToString(), Key.F2.ToString()},
        {KeyCode.VcF3.ToString(), Key.F3.ToString()},
        {KeyCode.VcF4.ToString(), Key.F4.ToString()},
        {KeyCode.VcF5.ToString(), Key.F5.ToString()},
        {KeyCode.VcF6.ToString(), Key.F6.ToString()},
        {KeyCode.VcF7.ToString(), Key.F7.ToString()},
        {KeyCode.VcF8.ToString(), Key.F8.ToString()},
        {KeyCode.VcF9.ToString(), Key.F9.ToString()},
        {KeyCode.VcF10.ToString(), Key.F10.ToString()},
        {KeyCode.VcF11.ToString(), Key.F11.ToString()},
        {KeyCode.VcF12.ToString(), Key.F12.ToString()},
        {KeyCode.VcF13.ToString(), Key.F13.ToString()},
        {KeyCode.VcF14.ToString(), Key.F14.ToString()},
        {KeyCode.VcF15.ToString(), Key.F15.ToString()},
        {KeyCode.VcF16.ToString(), Key.F16.ToString()},
        {KeyCode.VcF17.ToString(), Key.F17.ToString()},
        {KeyCode.VcF18.ToString(), Key.F18.ToString()},
        {KeyCode.VcF19.ToString(), Key.F19.ToString()},
        {KeyCode.VcF20.ToString(), Key.F20.ToString()},
        {KeyCode.VcF21.ToString(), Key.F21.ToString()},
        {KeyCode.VcF22.ToString(), Key.F22.ToString()},
        {KeyCode.VcF23.ToString(), Key.F23.ToString()},
        {KeyCode.VcF24.ToString(), Key.F24.ToString()},

        {KeyCode.VcBackQuote.ToString(), Key.Quoteleft.ToString()},
        {KeyCode.Vc0.ToString(), Key.Key0.ToString()},
        {KeyCode.Vc1.ToString(), Key.Key1.ToString()},
        {KeyCode.Vc2.ToString(), Key.Key2.ToString()},
        {KeyCode.Vc3.ToString(), Key.Key3.ToString()},
        {KeyCode.Vc4.ToString(), Key.Key4.ToString()},
        {KeyCode.Vc5.ToString(), Key.Key5.ToString()},
        {KeyCode.Vc6.ToString(), Key.Key6.ToString()},
        {KeyCode.Vc7.ToString(), Key.Key7.ToString()},
        {KeyCode.Vc8.ToString(), Key.Key8.ToString()},
        {KeyCode.Vc9.ToString(), Key.Key9.ToString()},
        {KeyCode.VcMinus.ToString(), Key.Minus.ToString()},
        {KeyCode.VcEquals.ToString(), Key.Equal.ToString()},
        {KeyCode.VcBackspace.ToString(), Key.Backspace.ToString()},

        {KeyCode.VcTab.ToString(), Key.Tab.ToString()},
        {KeyCode.VcCapsLock.ToString(), Key.Capslock.ToString()},

        {KeyCode.VcA.ToString(), Key.A.ToString()},
        {KeyCode.VcB.ToString(), Key.B.ToString()},
        {KeyCode.VcC.ToString(), Key.C.ToString()},
        {KeyCode.VcD.ToString(), Key.D.ToString()},
        {KeyCode.VcE.ToString(), Key.E.ToString()},
        {KeyCode.VcF.ToString(), Key.F.ToString()},
        {KeyCode.VcG.ToString(), Key.G.ToString()},
        {KeyCode.VcH.ToString(), Key.H.ToString()},
        {KeyCode.VcI.ToString(), Key.I.ToString()},
        {KeyCode.VcJ.ToString(), Key.J.ToString()},
        {KeyCode.VcK.ToString(), Key.K.ToString()},
        {KeyCode.VcL.ToString(), Key.L.ToString()},
        {KeyCode.VcM.ToString(), Key.M.ToString()},
        {KeyCode.VcN.ToString(), Key.N.ToString()},
        {KeyCode.VcO.ToString(), Key.O.ToString()},
        {KeyCode.VcP.ToString(), Key.P.ToString()},
        {KeyCode.VcQ.ToString(), Key.Q.ToString()},
        {KeyCode.VcR.ToString(), Key.R.ToString()},
        {KeyCode.VcS.ToString(), Key.S.ToString()},
        {KeyCode.VcT.ToString(), Key.T.ToString()},
        {KeyCode.VcU.ToString(), Key.U.ToString()},
        {KeyCode.VcV.ToString(), Key.V.ToString()},
        {KeyCode.VcW.ToString(), Key.W.ToString()},
        {KeyCode.VcX.ToString(), Key.X.ToString()},
        {KeyCode.VcY.ToString(), Key.Y.ToString()},
        {KeyCode.VcZ.ToString(), Key.Z.ToString()},

        {KeyCode.VcOpenBracket.ToString(), Key.Bracketleft.ToString()},
        {KeyCode.VcCloseBracket.ToString(), Key.Bracketright.ToString()},
        {KeyCode.VcBackslash.ToString(), Key.Backslash.ToString()},
        {KeyCode.VcSemicolon.ToString(), Key.Semicolon.ToString()},
        {KeyCode.VcQuote.ToString(), Key.Quotedbl.ToString()},
        {KeyCode.VcEnter.ToString(), Key.Enter.ToString()},
        {KeyCode.VcComma.ToString(), Key.Comma.ToString()},
        {KeyCode.VcPeriod.ToString(), Key.Period.ToString()},
        {KeyCode.VcSlash.ToString(), Key.Slash.ToString()},
        {KeyCode.VcSpace.ToString(), Key.Space.ToString()},

        {KeyCode.VcPrintScreen.ToString(), Key.Print.ToString()},
        {KeyCode.VcInsert.ToString(), Key.Insert.ToString()},
        {KeyCode.VcHome.ToString(), Key.Home.ToString()},
        {KeyCode.VcPageUp.ToString(), Key.Pageup.ToString()},
        {KeyCode.VcDelete.ToString(), Key.Delete.ToString()},
        {KeyCode.VcEnd.ToString(), Key.End.ToString()},
        {KeyCode.VcPageDown.ToString(), Key.Pagedown.ToString()},

        {KeyCode.VcNumLock.ToString(), Key.Numlock.ToString()},
        {KeyCode.VcNumPad0.ToString(), Key.Kp0.ToString()},
        {KeyCode.VcNumPad1.ToString(), Key.Kp1.ToString()},
        {KeyCode.VcNumPad2.ToString(), Key.Kp2.ToString()},
        {KeyCode.VcNumPad3.ToString(), Key.Kp3.ToString()},
        {KeyCode.VcNumPad4.ToString(), Key.Kp4.ToString()},
        {KeyCode.VcNumPad5.ToString(), Key.Kp5.ToString()},
        {KeyCode.VcNumPad6.ToString(), Key.Kp6.ToString()},
        {KeyCode.VcNumPad7.ToString(), Key.Kp7.ToString()},
        {KeyCode.VcNumPad8.ToString(), Key.Kp8.ToString()},
        {KeyCode.VcNumPad9.ToString(), Key.Kp9.ToString()},
        {KeyCode.VcNumPadDivide.ToString(), Key.KpDivide.ToString()},
        {KeyCode.VcNumPadMultiply.ToString(), Key.KpMultiply.ToString()},
        {KeyCode.VcNumPadSubtract.ToString(), Key.KpSubtract.ToString()},
        {KeyCode.VcNumPadAdd.ToString(), Key.KpAdd.ToString()},
        {KeyCode.VcNumPadDecimal.ToString(), Key.KpPeriod.ToString()},
        {KeyCode.VcNumPadEnter.ToString(), Key.KpEnter.ToString()},

        {KeyCode.VcLeftShift.ToString(), Key.Shift.ToString()},
        {KeyCode.VcRightShift.ToString(), Key.Shift.ToString()},
        {KeyCode.VcLeftControl.ToString(), Key.Ctrl.ToString()},
        {KeyCode.VcRightControl.ToString(), Key.Ctrl.ToString()},
        {KeyCode.VcLeftAlt.ToString(), Key.Alt.ToString()},
        {KeyCode.VcRightAlt.ToString(), Key.Alt.ToString()},
        {KeyCode.VcLeftMeta.ToString(), Key.Meta.ToString()},
        {KeyCode.VcRightMeta.ToString(), Key.Meta.ToString()},

        {SharpHook.Data.MouseButton.Button1.ToString(), "Mouse" + Godot.MouseButton.Left.ToString()},
        {SharpHook.Data.MouseButton.Button2.ToString(), "Mouse" + Godot.MouseButton.Right.ToString()},
        {SharpHook.Data.MouseButton.Button3.ToString(), "Mouse" + Godot.MouseButton.Middle.ToString()},
        {SharpHook.Data.MouseButton.Button4.ToString(), "Mouse" + Godot.MouseButton.Xbutton1.ToString()},
        {SharpHook.Data.MouseButton.Button5.ToString(), "Mouse" + Godot.MouseButton.Xbutton2.ToString()},

        {"WheelUp", "Mouse" + Godot.MouseButton.WheelUp.ToString()},
        {"WheelDown", "Mouse" + Godot.MouseButton.WheelDown.ToString()},
        {"WheelLeft", "Mouse" + Godot.MouseButton.WheelLeft.ToString()},
        {"WheelRight", "Mouse" + Godot.MouseButton.WheelRight.ToString()},
    };

    public struct GlobalInputEvent
    {
        public enum EventType
        {
            Keyboard,
            Mouse
        }

        public string[] godotEventNames;
        public string[] sharpHookEventNames;
        public InputEvent inputEvent;
        public HookEventArgs[] hookEventArgs;

        public bool IsPressed = false;
        public EventType Type = EventType.Keyboard;

        public GlobalInputEvent(string[] godotEventNames, string[] sharpHookEventNames, InputEvent inputEvent, HookEventArgs[] hookEventArgs, bool isPressed, EventType type)
        {
            this.godotEventNames = godotEventNames;
            this.sharpHookEventNames = sharpHookEventNames;
            this.inputEvent = inputEvent;
            this.hookEventArgs = hookEventArgs;
            this.IsPressed = isPressed;
            this.Type = type;
        }
        public GlobalInputEvent(string eventName, EventType type, bool isPressed)
        {
            // check if the event is a SharpHook event
            if (SharpHookEventToGodotEventMap.TryGetValue(eventName, out string godotEventName))
            {
                this.godotEventNames = [godotEventName];
                this.sharpHookEventNames = GodotEventToSharpHookEventMap[godotEventName]; // get all corresponding SharpHook events

                // create the input event
                InputEvent newInputEvent = null;
                if (type == EventType.Keyboard)
                {
                    InputEventKey inputEventKey = new InputEventKey();
                    inputEventKey.Keycode = GetGodotKeyByName(godotEventName);
                    inputEventKey.PhysicalKeycode = GetGodotKeyByName(godotEventName);

                    inputEventKey.Pressed = isPressed;

                    newInputEvent = inputEventKey;
                }
                else if (type == EventType.Mouse)
                {
                    InputEventMouseButton inputEventMouseButton = new InputEventMouseButton();
                    inputEventMouseButton.ButtonIndex = GetGodotMouseButtonByName(godotEventName);
                    inputEventMouseButton.Pressed = isPressed;

                    newInputEvent = inputEventMouseButton;
                }

                // since the event is a SharpHook event, we only need to create a single HookEventArgs
                UioHookEvent rawEvent = new UioHookEvent();
                if (type == EventType.Keyboard)
                {
                    rawEvent.Keyboard.KeyCode = GetSharpHookKeyCodeByName(eventName);
                }
                else if (type == EventType.Mouse)
                {
                    rawEvent.Mouse.Button = GetSharpHookMouseButtonByName(eventName);
                }
                HookEventArgs newHookEventArgs = new(rawEvent);

                this.inputEvent = newInputEvent;
                this.hookEventArgs = [newHookEventArgs];
            }
            else // the event is a Godot event
            {
                this.godotEventNames = [eventName];
                this.sharpHookEventNames = GodotEventToSharpHookEventMap[eventName]; // get all corresponding SharpHook events
                
                // create the input event
                InputEvent newInputEvent = null;
                if (type == EventType.Keyboard)
                {
                    InputEventKey inputEventKey = new();
                    inputEventKey.Keycode = GetGodotKeyByName(eventName);
                    inputEventKey.PhysicalKeycode = GetGodotKeyByName(eventName);

                    inputEventKey.Pressed = isPressed;

                    newInputEvent = inputEventKey;
                }
                else if (type == EventType.Mouse)
                {
                    InputEventMouseButton inputEventMouseButton = new();
                    inputEventMouseButton.ButtonIndex = GetGodotMouseButtonByName(eventName);
                    inputEventMouseButton.Pressed = isPressed;

                    newInputEvent = inputEventMouseButton;
                }

                // since the event is a Godot event, we need to create multiple HookEventArgs
                List<HookEventArgs> newHookEventArgs = [];
                foreach (string sharpHookEventName in this.sharpHookEventNames)
                {
                    UioHookEvent rawEvent = new UioHookEvent();
                    if (type == EventType.Keyboard)
                    {
                        rawEvent.Keyboard.KeyCode = GetSharpHookKeyCodeByName(sharpHookEventName);
                    }
                    else if (type == EventType.Mouse)
                    {
                        rawEvent.Mouse.Button = GetSharpHookMouseButtonByName(sharpHookEventName);
                    }
                    newHookEventArgs.Add(new HookEventArgs(rawEvent));
                }

                this.inputEvent = newInputEvent;
                this.hookEventArgs = [.. newHookEventArgs];
                }
            }
        public GlobalInputEvent(InputEvent inputEvent, EventType type, bool isPressed)
        {
            this.godotEventNames = GetEventNames(inputEvent);
            this.sharpHookEventNames = GodotEventNamesToSharpHookEventNames(this.godotEventNames);
            this.inputEvent = inputEvent;
            this.IsPressed = isPressed;
            this.Type = type;
            // since the event is a Godot event, we need to create multiple HookEventArgs
            List<HookEventArgs> newHookEventArgs = [];
            foreach (string sharpHookEventName in this.sharpHookEventNames)
            {
                UioHookEvent rawEvent = new UioHookEvent();
                if (type == EventType.Keyboard)
                {
                    rawEvent.Keyboard.KeyCode = GetSharpHookKeyCodeByName(sharpHookEventName);
                }
                else if (type == EventType.Mouse)
                {
                    rawEvent.Mouse.Button = GetSharpHookMouseButtonByName(sharpHookEventName);
                }
                newHookEventArgs.Add(new HookEventArgs(rawEvent));
            }
            this.hookEventArgs = [.. newHookEventArgs];
        }
        public GlobalInputEvent(HookEventArgs hookEventArg, EventType type, bool isPressed)
        {
            this.godotEventNames = SharpHookEventNamesToGodotEventNames([(type == EventType.Keyboard ? GetEventName(hookEventArg as KeyboardHookEventArgs) : GetEventName(hookEventArg as MouseHookEventArgs))]);
            this.sharpHookEventNames = GodotEventNamesToSharpHookEventNames(this.godotEventNames);
            this.IsPressed = isPressed;
            this.Type = type;
            // create the input event
            InputEvent newInputEvent = null;
            if (type == EventType.Keyboard)
            {
                InputEventKey inputEventKey = new();
                inputEventKey.Keycode = GetGodotKeyByName(this.godotEventNames[0]);
                inputEventKey.PhysicalKeycode = GetGodotKeyByName(this.godotEventNames[0]);

                inputEventKey.Pressed = isPressed;

                newInputEvent = inputEventKey;
            }

            this.inputEvent = newInputEvent;
            this.hookEventArgs = [hookEventArg];
        }


        public override readonly string ToString()
        {
            string result = "";
            result += "Type: " + Type.ToString() + "\n";
            result += "IsPressed: " + IsPressed.ToString() + "\n";
            result += "EventNames: " + string.Join(", ", this.godotEventNames) + "\n";
            result += "SharpHookEventNames: " + string.Join(", ", this.sharpHookEventNames) + "\n";
            return result;
        }
    }

    public static Dictionary<string, bool> SharpHookEventStateMap = [];

    #region Godot Methods
    public override void _EnterTree()
    {
        if (hook != null)
        {
            GD.PrintErr("GlobalInput already initialized. Only one instance can exist at a time.");
            QueueFree();
        }

        hook = new EventLoopGlobalHook();
    }

    public override void _ExitTree()
    {
        hook.Dispose();
        hook = null;
    }

    public override void _Input(InputEvent inputEvent)
    {
        if (inputEvent is InputEventKey inputEventKey)
        {
            GlobalInputEvent globalInputEvent = new(inputEventKey, GlobalInputEvent.EventType.Keyboard, inputEventKey.Pressed);
            OnGlobalInputEvent(globalInputEvent);
        }
        else if (inputEvent is InputEventMouseButton inputEventMouseButton)
        {
            GlobalInputEvent globalInputEvent = new(inputEventMouseButton, GlobalInputEvent.EventType.Mouse, inputEventMouseButton.Pressed);
            OnGlobalInputEvent(globalInputEvent);
        }
        // GC.Collect(); // TODO: is this necessary?
    }

    public override void _Ready()
    {
        InitializeSignalCallbacks();
        InitializeSharpHookEventStateMap();

        hook.RunAsync();
    }
    
    #endregion

    #region Public Methods
    public static bool IsActionPressed(string actionName)
    {
        var actionEvents = InputMap.ActionGetEvents(actionName);
        foreach (InputEvent inputEvent in actionEvents)
        {
            string[] sharpHookEventNames = GodotEventNamesToSharpHookEventNames(GetEventNames(inputEvent));
            foreach (string sharpHookEventName in sharpHookEventNames)
            {
                
            }
        }
        return false;
    }


    public static string GetEventName(Key key)
    {
        return key.ToString();
    }
    public static string GetEventName(Godot.MouseButton mouseButton)
    {
        return "Mouse" + mouseButton.ToString();
    }
    public static string[] GetEventNames(InputEventKey inputEventKey)
    {
        int modiferIndex = 0;
        string[] eventNames = SplitGodotEventName(inputEventKey.AsText());

        if (inputEventKey.ShiftPressed) eventNames[modiferIndex++] = "Shift";
        if (inputEventKey.CtrlPressed) eventNames[modiferIndex++] = "Ctrl";
        if (inputEventKey.AltPressed) eventNames[modiferIndex++] = "Alt";
        if (inputEventKey.MetaPressed) eventNames[modiferIndex++] = "Meta";

        eventNames[modiferIndex] = GetEventName(inputEventKey.Keycode);

        return eventNames;
    }
    public static string[] GetEventNames(InputEventMouseButton inputEventMouseButton)
    {
        string[] eventNames = SplitGodotEventName(inputEventMouseButton.AsText());
        for (int i = 0; i < eventNames.Length; i++)
        {
            eventNames[i] = GetEventName(GetGodotMouseButtonByName(eventNames[i]));
        }

        return eventNames;
    }
    public static string[] GetEventNames(InputEvent inputEvent)
    {
        if (inputEvent is InputEventKey inputEventKey) return GetEventNames(inputEventKey);
        else if (inputEvent is InputEventMouseButton inputEventMouseButton) return GetEventNames(inputEventMouseButton);
        else return null;
    }
    
    public static string GetEventName(KeyboardHookEventArgs keyboardHookEventArgs)
    {
        return keyboardHookEventArgs.Data.KeyCode.ToString();
    }
    public static string GetEventName(MouseHookEventArgs mouseHookEventArgs)
    {
        return mouseHookEventArgs.Data.Button.ToString();
    }
    public static string GetEventName(HookEventArgs hookEventArgs)
    {
        if (hookEventArgs is KeyboardHookEventArgs keyboardHookEventArgs) return GetEventName(keyboardHookEventArgs);
        else if (hookEventArgs is MouseHookEventArgs mouseHookEventArgs) return GetEventName(mouseHookEventArgs);

        return null;
    }

    public static void OnGlobalInputEvent(GlobalInputEvent globalInputEvent)
    {
        bool prevState = false;
        bool state = false;
        // update the state map
        foreach (string sharpHookEventName in globalInputEvent.sharpHookEventNames)
        {
            prevState = SharpHookEventStateMap[sharpHookEventName];
            SharpHookEventStateMap[sharpHookEventName] = globalInputEvent.IsPressed;
            state = SharpHookEventStateMap[sharpHookEventName];
        }
    }

    public static string[] GodotEventNamesToSharpHookEventNames(string[] godotEventNames)
    {
        List<string> eventNames = [];

        foreach (string eventName in godotEventNames)
        {
            if (GodotEventToSharpHookEventMap.TryGetValue(eventName, out string[] sharpHookEventNames))
            {
                eventNames.AddRange(sharpHookEventNames);
            }
        }

        return [.. eventNames];
    }
    public static string[] SharpHookEventNamesToGodotEventNames(string[] sharpHookEventNames)
    {
        List<string> eventNames = [];

        foreach (string eventName in sharpHookEventNames)
        {
            if (SharpHookEventToGodotEventMap.TryGetValue(eventName, out string godotEventNames))
            {
                eventNames.Add(godotEventNames);
            }
        }

        return [.. eventNames];
    }
    #endregion

    #region Private Methods
    private static void InitializeSignalCallbacks()
    {
        hook.HookEnabled += OnHookEnabled;
        hook.HookDisabled += OnHookDisabled;

        hook.KeyPressed += OnKeyPressed;
        hook.KeyReleased += OnKeyReleased;

        hook.MousePressed += OnMousePressed;
        hook.MouseReleased += OnMouseReleased;
        hook.MouseWheel += OnMouseWheel;
    }
    private static void InitializeSharpHookEventStateMap()
    {
        string[] keyEvents = Enum.GetNames(typeof(KeyCode));
        string[] mouseEvents = Enum.GetNames(typeof(SharpHook.Data.MouseButton));

        foreach (string keyEvent in keyEvents) SharpHookEventStateMap.Add(keyEvent, false);
        foreach (string mouseEvent in mouseEvents) SharpHookEventStateMap.Add(mouseEvent, false);

        SharpHookEventStateMap.Add("WheelUp", false);
        SharpHookEventStateMap.Add("WheelDown", false);
        SharpHookEventStateMap.Add("WheelLeft", false);
        SharpHookEventStateMap.Add("WheelRight", false);
    }

    private static string[] SplitGodotEventName(string eventName)
    {
        return eventName.Split("+");
    }

    private static Key GetGodotKeyByName(string keyName)
    {
        return Enum.Parse<Key>(keyName);
    }
    private static Godot.MouseButton GetGodotMouseButtonByName(string keyName)
    {
        if (keyName == "Mouse Thumb Button 1") keyName = "Xbutton1";
        if (keyName == "Mouse Thumb Button 2") keyName = "Xbutton2";
        // TODO: Add mouse wheel
        return Enum.Parse<Godot.MouseButton>(keyName.Replace("Mouse Button", "").Replace("(Double Click)", "").Replace(" ", ""));
    }

    private static KeyCode GetSharpHookKeyCodeByName(string keyName)
    {
        return Enum.Parse<KeyCode>(keyName);
    }
    private static SharpHook.Data.MouseButton GetSharpHookMouseButtonByName(string keyName)
    {
        return Enum.Parse<SharpHook.Data.MouseButton>(keyName);
    }
    #endregion

    #region Signal Callbacks
    private static void OnHookEnabled(object sender, HookEventArgs e)
    {
        
    }

    private static void OnHookDisabled(object sender, HookEventArgs e)
    {
        
    }

    private static void OnKeyPressed(object sender, KeyboardHookEventArgs e)
    {
        GlobalInputEvent globalInputEvent = new(e, GlobalInputEvent.EventType.Keyboard, true);
        OnGlobalInputEvent(globalInputEvent);
    }
    private static void OnKeyReleased(object sender, KeyboardHookEventArgs e)
    {
        GlobalInputEvent globalInputEvent = new(e, GlobalInputEvent.EventType.Keyboard, false);
        OnGlobalInputEvent(globalInputEvent);
    }

    private static void OnMousePressed(object sender, MouseHookEventArgs e)
    {
        GlobalInputEvent globalInputEvent = new(e, GlobalInputEvent.EventType.Mouse, true);
        OnGlobalInputEvent(globalInputEvent);
    }
    private static void OnMouseReleased(object sender, MouseHookEventArgs e)
    {
        GlobalInputEvent globalInputEvent = new(e, GlobalInputEvent.EventType.Mouse, false);
        OnGlobalInputEvent(globalInputEvent);
    }
    private static void OnMouseWheel(object sender, MouseWheelHookEventArgs e)
    {
        
    }
    #endregion
}
