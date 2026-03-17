using Godot;
using System;
using System.Collections.Generic;
using SharpHook;
using SharpHook.Data;
using System.Linq;
using SharpHook.Native;

public partial class GlobalInput : Node2D
{
    static EventLoopGlobalHook hook;
    public static GlobalInput Instance { get; private set; }

    [Signal] public delegate void GlobalInputEventEventHandler(Godot.InputEvent inputEvent);

    public struct InputEvent
    {
        public enum Type
        {
            Key,
            MouseButton,
            MouseWheel,
            MouseMotion
        }
        
        public bool Pressed;
        public Type EventType;
        public Vector2 MousePosition;
        public Vector2 MouseVelocity;

        public string[] GodotNames;
        public string[] SharpHookNames;
        public Godot.InputEvent GodotInputEvent;
        public HookEventArgs[] SharpHookHookEventArgs;

        public InputEvent(Type eventType, bool pressed, string[] godotNames, string[] sharpHookNames, Godot.InputEvent godotInputEvent, HookEventArgs[] sharpHookHookEventArgs) 
        {
            EventType = eventType;
            Pressed = pressed;
            GodotNames = godotNames;
            SharpHookNames = sharpHookNames;
            GodotInputEvent = godotInputEvent;
            SharpHookHookEventArgs = sharpHookHookEventArgs;
        }
        public InputEvent(Type eventType, bool pressed, string eventName)
        {
            EventType = eventType;
            Pressed = pressed;
            if (SharpHookEventToGodotEventMap.TryGetValue(eventName, out string godotName)) // is a sharp hook event
            {
                GodotNames = [godotName];
                SharpHookNames = [eventName];

                if (eventType == Type.Key)
                {
                    // create a godot InputEventKey from the event name
                    InputEventKey inputEventKey = new()
                    {
                        Keycode = GetGodotKeyEnumFromEventName(godotName),
                        PhysicalKeycode = GetGodotKeyEnumFromEventName(godotName),
                        Pressed = pressed
                    };
                    GodotInputEvent = inputEventKey;
                    // create a sharp hook KeyboardHookEventArgs from the event name
                    UioHookEvent rawEvent = new();
                    rawEvent.Keyboard.KeyCode = GetSharpHookKeyCodeEnumFromEventName(eventName);
                    KeyboardHookEventArgs keyboardHookEventArgs = new(rawEvent);
                    SharpHookHookEventArgs = [keyboardHookEventArgs];
                }
                else
                {
                    MousePosition = (Vector2)MouseDict["Position"];
                    MouseVelocity = (Vector2)MouseDict["Velocity"];
                    if (eventType == Type.MouseButton)
                    {
                        // create a godot InputEventMouseButton from the event name
                        InputEventMouseButton inputEventMouseButton = new()
                        {
                            ButtonIndex = GetGodotMouseButtonEnumFromEventName(godotName),
                            Pressed = pressed,
                            Position = MousePosition
                        };
                        GodotInputEvent = inputEventMouseButton;
                        // create a sharp hook MouseHookEventArgs from the event name
                        UioHookEvent rawEvent = new();
                        rawEvent.Mouse.Button = GetSharpHookMouseButtonEnumFromEventName(eventName);
                        rawEvent.Mouse.X = (short)MousePosition.X;
                        rawEvent.Mouse.Y = (short)MousePosition.Y;
                        MouseHookEventArgs mouseHookEventArgs = new(rawEvent);
                        SharpHookHookEventArgs = [mouseHookEventArgs];
                    }
                    else if (eventType == Type.MouseWheel)
                    {
                        // create a godot InputEventMouseMotion from the event name
                        InputEventMouseButton inputEventMouseButton = new();
                        if (godotName == Godot.MouseButton.WheelUp.ToString()) inputEventMouseButton.ButtonIndex = Godot.MouseButton.WheelUp;
                        else if (godotName == Godot.MouseButton.WheelDown.ToString()) inputEventMouseButton.ButtonIndex = Godot.MouseButton.WheelDown;
                        else if (godotName == Godot.MouseButton.WheelLeft.ToString()) inputEventMouseButton.ButtonIndex = Godot.MouseButton.WheelLeft;
                        else if (godotName == Godot.MouseButton.WheelRight.ToString()) inputEventMouseButton.ButtonIndex = Godot.MouseButton.WheelRight;
                        // inputEventMouseButton.Pressed = pressed;
                        GodotInputEvent = inputEventMouseButton;
                        // create a sharp hook MouseHookEventArgs from the event name
                        UioHookEvent rawEvent = new();
                        rawEvent.Mouse.Button = GetSharpHookMouseButtonEnumFromEventName(eventName);
                        rawEvent.Mouse.X = (short)MousePosition.X;
                        rawEvent.Mouse.Y = (short)MousePosition.Y;
                        MouseHookEventArgs mouseHookEventArgs = new(rawEvent);
                        SharpHookHookEventArgs = [mouseHookEventArgs];
                    }
                    else if (eventType == Type.MouseMotion)
                    {
                        // create a godot InputEventMouseMotion from the event name
                        InputEventMouseMotion inputEventMouseMotion = new()
                        {
                            Position = MousePosition
                        };
                        GodotInputEvent = inputEventMouseMotion;
                        // create a sharp hook MouseHookEventArgs from the event name
                        UioHookEvent rawEvent = new();
                        rawEvent.Mouse.X = (short)MousePosition.X;
                        rawEvent.Mouse.Y = (short)MousePosition.Y;
                        MouseHookEventArgs mouseHookEventArgs = new(rawEvent);
                        SharpHookHookEventArgs = [mouseHookEventArgs];
                    }
                }
            }
            else // is a godot event
            {
                GodotNames = GetIndividualGodotEventName(eventName);
                SharpHookNames = GetSharpHookEventName(eventName);

                if (eventType == Type.Key)
                {
                    // create a godot InputEventKey from the event name
                    string keyName;

                    if (GodotNames.Length == 1) keyName = GodotNames[0];
                    else keyName = GodotNames[^1];

                    InputEventKey inputEventKey = new()
                    {
                        Keycode = GetGodotKeyEnumFromEventName(keyName),
                        PhysicalKeycode = GetGodotKeyEnumFromEventName(keyName),
                        Pressed = pressed
                    };
                    if (GodotNames.Contains("Shift") && keyName != "Shift") inputEventKey.ShiftPressed = true;
                    if (GodotNames.Contains("Alt") && keyName != "Alt") inputEventKey.AltPressed = true;
                    if (GodotNames.Contains("Ctrl") && keyName != "Ctrl") inputEventKey.CtrlPressed = true;
                    if (GodotNames.Contains("Meta") && keyName != "Meta") inputEventKey.MetaPressed = true;
                    
                    GodotInputEvent = inputEventKey;
                    // create a sharp hook KeyboardHookEventArgs from the event name
                    List<HookEventArgs> keyboardHookEventArgs = [];
                    foreach (var sharpHookName in SharpHookNames)
                    {
                        UioHookEvent rawData = new();
                        rawData.Keyboard.KeyCode = GetSharpHookKeyCodeEnumFromEventName(sharpHookName);
                        KeyboardHookEventArgs keyboardHookEventArg = new(rawData);
                        keyboardHookEventArgs.Add(keyboardHookEventArg);
                    }
                    SharpHookHookEventArgs = [.. keyboardHookEventArgs];
                }
                else // event is mouse
                {
                    MousePosition = (Vector2)MouseDict["Position"];
                    MouseVelocity = (Vector2)MouseDict["Velocity"];
                    if (eventType == Type.MouseButton)
                    {
                        // create a godot InputEventMouseButton from the event name
                        string mouseButtonName;

                        if (GodotNames.Length == 1) mouseButtonName = GodotNames[0];
                        else mouseButtonName = GodotNames[^1];

                        InputEventMouseButton inputEventMouseButton = new()
                        {
                            ButtonIndex = GetGodotMouseButtonEnumFromEventName(mouseButtonName),
                            Pressed = pressed,
                            Position = MousePosition,
                        };

                        if (GodotNames.Contains("Shift") && mouseButtonName != "Shift") inputEventMouseButton.ShiftPressed = true;
                        if (GodotNames.Contains("Alt") && mouseButtonName != "Alt") inputEventMouseButton.AltPressed = true;
                        if (GodotNames.Contains("Ctrl") && mouseButtonName != "Ctrl") inputEventMouseButton.CtrlPressed = true;
                        if (GodotNames.Contains("Meta") && mouseButtonName != "Meta") inputEventMouseButton.MetaPressed = true;
                        
                        GodotInputEvent = inputEventMouseButton;
                        // create a sharp hook MouseHookEventArgs from the event name
                        List<HookEventArgs> mouseHookEventArgs = [];
                        foreach (var sharpHookName in SharpHookNames)
                        {
                            UioHookEvent rawData = new();
                            rawData.Mouse.Button = GetSharpHookMouseButtonEnumFromEventName(sharpHookName);
                            rawData.Mouse.X = (short)MousePosition.X;
                            rawData.Mouse.Y = (short)MousePosition.Y;
                            MouseHookEventArgs mouseHookEventArg = new(rawData);
                            mouseHookEventArgs.Add(mouseHookEventArg);
                        }
                        SharpHookHookEventArgs = [.. mouseHookEventArgs];
                    }
                    else if (eventType == Type.MouseWheel)
                    {
                        // create a godot InputEventMouseWheel from the event name
                        string mouseWheelName;

                        if (GodotNames.Length == 1) mouseWheelName = GodotNames[0];
                        else mouseWheelName = GodotNames[^1];

                        InputEventMouseButton inputEventMouseButton = new()
                        {
                            ButtonIndex = GetGodotMouseButtonEnumFromEventName(eventName),
                            Pressed = pressed,
                            Position = MousePosition,
                        };

                        if (GodotNames.Contains("Shift") && mouseWheelName != "Shift") inputEventMouseButton.ShiftPressed = true;
                        if (GodotNames.Contains("Alt") && mouseWheelName != "Alt") inputEventMouseButton.AltPressed = true;
                        if (GodotNames.Contains("Ctrl") && mouseWheelName != "Ctrl") inputEventMouseButton.CtrlPressed = true;
                        if (GodotNames.Contains("Meta") && mouseWheelName != "Meta") inputEventMouseButton.MetaPressed = true;
                        
                        GodotInputEvent = inputEventMouseButton;
                        // create a sharp hook MouseHookEventArgs from the event name
                        List<HookEventArgs> mouseWheelHookEventArgs = [];
                        foreach (var sharpHookName in SharpHookNames)
                        {
                            UioHookEvent rawData = new();
                            switch (sharpHookName)
                            {
                                case "MouseWheelUp":
                                    rawData.Wheel.Direction = MouseWheelScrollDirection.Vertical;
                                    rawData.Wheel.Rotation = -360;
                                    rawData.Wheel.Delta = 120;
                                    break;
                                case "MouseWheelDown":
                                    rawData.Wheel.Direction = MouseWheelScrollDirection.Vertical;
                                    rawData.Wheel.Rotation = 360;
                                    rawData.Wheel.Delta = 120;
                                    break;
                                case "MouseWheelLeft":
                                    rawData.Wheel.Direction = MouseWheelScrollDirection.Horizontal;
                                    rawData.Wheel.Rotation = -360;
                                    rawData.Wheel.Delta = 120;
                                    break;
                                case "MouseWheelRight":
                                    rawData.Wheel.Direction = MouseWheelScrollDirection.Horizontal;
                                    rawData.Wheel.Rotation = 360;
                                    rawData.Wheel.Delta = 120;
                                    break;
                            }
                            rawData.Mouse.X = (short)MousePosition.X;
                            rawData.Mouse.Y = (short)MousePosition.Y;
                            MouseWheelHookEventArgs mouseWheelHookEventArg = new(rawData);
                            mouseWheelHookEventArgs.Add(mouseWheelHookEventArg);
                        }
                        SharpHookHookEventArgs = [.. mouseWheelHookEventArgs];
                    }
                    else if (eventType == Type.MouseMotion)
                    {
                        // create a godot InputEventMouseMotion from the event name
                        InputEventMouseMotion inputEventMouseMotion = new()
                        {
                            Position = MousePosition,
                            Velocity = MouseVelocity,
                        };
                        GodotInputEvent = inputEventMouseMotion;
                        // create a sharp hook MouseHookEventArgs from the event name
                        List<HookEventArgs> mouseMotionHookEventArgs = [];
                        foreach (var sharpHookName in SharpHookNames)
                        {
                            UioHookEvent rawData = new();
                            rawData.Mouse.X = (short)MousePosition.X;
                            rawData.Mouse.Y = (short)MousePosition.Y;
                            MouseHookEventArgs mouseMotionHookEventArg = new(rawData);
                            mouseMotionHookEventArgs.Add(mouseMotionHookEventArg);
                        }
                        SharpHookHookEventArgs = [.. mouseMotionHookEventArgs];
                    }
                }
            }
        }
        public InputEvent(Type eventType, bool pressed, Godot.InputEvent godotInputEvent)
        {
            EventType = eventType;
            Pressed = pressed;
            GodotNames = GetIndividualGodotEventName(GetGodotEventName(godotInputEvent));
            SharpHookNames = GetSharpHookEventName(GetGodotEventName(godotInputEvent));
            GodotInputEvent = godotInputEvent;
            if (EventType == Type.Key)
            {
                List<HookEventArgs> keyboardHookEventArgs = [];
                foreach (var sharpHookName in SharpHookNames)
                {
                    UioHookEvent rawData = new();
                    rawData.Keyboard.KeyCode = GetSharpHookKeyCodeEnumFromEventName(sharpHookName);
                    KeyboardHookEventArgs keyboardHookEventArg = new(rawData);
                    keyboardHookEventArgs.Add(keyboardHookEventArg);
                }
                SharpHookHookEventArgs = [.. keyboardHookEventArgs];
            }
            else
            {
                if (EventType == Type.MouseButton)
                {
                    List<HookEventArgs> mouseButtonHookEventArgs = [];
                    foreach (var sharpHookName in SharpHookNames)
                    {
                        UioHookEvent rawData = new();
                        rawData.Mouse.Button = GetSharpHookMouseButtonEnumFromEventName(sharpHookName);
                        rawData.Mouse.X = (short)MousePosition.X;
                        rawData.Mouse.Y = (short)MousePosition.Y;
                        MouseHookEventArgs mouseButtonHookEventArg = new(rawData);
                        mouseButtonHookEventArgs.Add(mouseButtonHookEventArg);
                    }
                    SharpHookHookEventArgs = [.. mouseButtonHookEventArgs];
                }
                else if (EventType == Type.MouseMotion)
                {
                    List<HookEventArgs> mouseMotionHookEventArgs = [];
                    foreach (var sharpHookName in SharpHookNames)
                    {
                        UioHookEvent rawData = new();
                        rawData.Mouse.X = (short)MousePosition.X;
                        rawData.Mouse.Y = (short)MousePosition.Y;
                        MouseHookEventArgs mouseMotionHookEventArg = new(rawData);
                        mouseMotionHookEventArgs.Add(mouseMotionHookEventArg);
                    }
                    SharpHookHookEventArgs = [.. mouseMotionHookEventArgs];
                }
                else if (EventType == Type.MouseWheel)
                {
                    List<HookEventArgs> mouseWheelHookEventArgs = [];
                    foreach (var sharpHookName in SharpHookNames)
                    {
                        UioHookEvent rawData = new();
                        switch (sharpHookName)
                        {
                            case "MouseWheelUp":
                                rawData.Wheel.Direction = MouseWheelScrollDirection.Vertical;
                                rawData.Wheel.Rotation = -360;
                                rawData.Wheel.Delta = 120;
                                break;
                            case "MouseWheelDown":
                                rawData.Wheel.Direction = MouseWheelScrollDirection.Vertical;
                                rawData.Wheel.Rotation = 360;
                                rawData.Wheel.Delta = 120;
                                break;
                            case "MouseWheelLeft":
                                rawData.Wheel.Direction = MouseWheelScrollDirection.Horizontal;
                                rawData.Wheel.Rotation = -360;
                                rawData.Wheel.Delta = 120;
                                break;
                            case "MouseWheelRight":
                                rawData.Wheel.Direction = MouseWheelScrollDirection.Horizontal;
                                rawData.Wheel.Rotation = 360;
                                rawData.Wheel.Delta = 120;
                                break;
                        }
                        rawData.Mouse.X = (short)MousePosition.X;
                        rawData.Mouse.Y = (short)MousePosition.Y;
                        MouseWheelHookEventArgs mouseWheelHookEventArg = new(rawData);
                        mouseWheelHookEventArgs.Add(mouseWheelHookEventArg);
                    }
                    SharpHookHookEventArgs = [.. mouseWheelHookEventArgs];
                }
            }
        }
        public InputEvent(Type eventType, bool pressed, HookEventArgs hookEventArgs)
        {
            EventType = eventType;
            Pressed = pressed;
            if (eventType == Type.Key)
            {
                GodotNames = [GetGodotEventName(hookEventArgs.RawEvent.Keyboard.KeyCode.ToString())];
                SharpHookNames = GetSharpHookEventName(GodotNames[0]);
                // create godot input event
                InputEventKey inputEventKey = new()
                {
                    Keycode = GetGodotKeyEnumFromEventName(GodotNames[0]),
                    PhysicalKeycode = GetGodotKeyEnumFromEventName(GodotNames[0])
                };
                GodotInputEvent = inputEventKey;
            }
            else
            {
                if (eventType == Type.MouseButton)
                {
                    GodotNames = [GetGodotEventName(hookEventArgs.RawEvent.Mouse.Button.ToString())];
                    SharpHookNames = GetSharpHookEventName(GodotNames[0]);
                    // create godot input event
                    InputEventMouseButton inputEventMouseButton = new()
                    {
                        ButtonIndex = GetGodotMouseButtonEnumFromEventName(GodotNames[0]),
                        Position = new Vector2(hookEventArgs.RawEvent.Mouse.X, hookEventArgs.RawEvent.Mouse.Y),
                    };
                    GodotInputEvent = inputEventMouseButton;
                }
                else if (eventType == Type.MouseMotion)
                {
                    GodotNames = ["MouseMotion"];
                    SharpHookNames = GetSharpHookEventName(GodotNames[0]);
                    // create godot input event
                    InputEventMouseMotion inputEventMouseMotion = new()
                    {
                        Position = new Vector2(hookEventArgs.RawEvent.Mouse.X, hookEventArgs.RawEvent.Mouse.Y),
                    };
                    GodotInputEvent = inputEventMouseMotion;
                }
                else if (eventType == Type.MouseWheel)
                {
                    GodotNames = [GetGodotEventName(hookEventArgs.RawEvent.Wheel.Direction.ToString())];
                    SharpHookNames = GetSharpHookEventName(GodotNames[0]);
                    // create godot input event
                    InputEventMouseButton inputEventMouseWheel = new()
                    {
                        ButtonIndex = GetGodotMouseButtonEnumFromEventName(GodotNames[0]),
                        Position = new Vector2(hookEventArgs.RawEvent.Mouse.X, hookEventArgs.RawEvent.Mouse.Y),
                    };
                    GodotInputEvent = inputEventMouseWheel;
                }
            }
            SharpHookHookEventArgs = [hookEventArgs];
        }
        public override readonly string ToString()
        {
            string s = "";
            s += $"EventType: {EventType}\n";
            s += $"Pressed: {Pressed}\n";

            s += $"GodotNames: [";
            foreach (var name in GodotNames)
            {
                s += $"{name} ";
            }
            s += "]\n";
            s += $"SharpHookNames: [";
            foreach (var name in SharpHookNames)
            {
                s += $"{name} ";
                
            }
            s += "]\n";
            s += $"GodotInputEvent: {GodotInputEvent?.AsText()}\n";
            s += $"SharpHookHookEventArgs: [";
            foreach (var hookEventArgs in SharpHookHookEventArgs)
            {
                s += $"{hookEventArgs.RawEvent} ";
                
            }
            s += "]\n";
            return s;
        }
    }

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
        {Key.Scrolllock.ToString(), new string[] {KeyCode.VcScrollLock.ToString()}},
        {Key.Pause.ToString(), new string[] {KeyCode.VcPause.ToString()}},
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
        {"MouseMotion", new string[] {"VcMouseMotion"}},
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
        {KeyCode.VcScrollLock.ToString(), Key.Scrolllock.ToString()},
        {KeyCode.VcPause.ToString(), Key.Pause.ToString()},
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

        {"VcMouseMotion", "MouseMotion"},
    };

    public static Dictionary<string, bool> SharpHookEventStateMap = [];
    public static Dictionary<string, Dictionary<string, Dictionary<string, Variant>>> InputEventStateMap = [];
    public static Dictionary<string, Variant> MouseDict = new()
    {
        {"MinRefFrame", 0.1},
        {"MaxRefFrame", 3.0},

        {"PrevTick", Time.GetTicksMsec()},
        {"AccumVelocity", new Vector2(0, 0)},
        {"AccumTicks", 0},

        {"Position", new Vector2(0, 0)},
        {"Velocity", new Vector2(0, 0)},
        {"Relative", new Vector2(0, 0)},
    };

    #region Godot Methods
    public override void _EnterTree()
    {
        // check if there's already a GlobalInput
        if (hook != null || Instance != null)
        {
            GD.PushError("GlobalInput already exists");
            QueueFree();
        }

        hook = new EventLoopGlobalHook();
        Instance = this;
    }
    public override void _ExitTree()
    {
        hook.Dispose();
        hook = null;
        Instance = null;
    }

    public override void _Ready()
    {
        InitializeSignalCallbacks();
        InitializeSharpHookEventStateMap();

        hook.RunAsync();
    }

    public override void _Input(Godot.InputEvent godotInputEvent)
    {
        if (godotInputEvent is InputEventKey godotInputEventKey)
        {
            InputEvent inputEvent = new(InputEvent.Type.Key, godotInputEventKey.Pressed, GetGodotEventName(godotInputEventKey));
            OnGlobalInputEvent(inputEvent);
        }
        if (godotInputEvent is InputEventMouseButton godotInputEventMouseButton)
        {
            InputEvent inputEvent = new(InputEvent.Type.MouseButton, godotInputEventMouseButton.Pressed, GetGodotEventName(godotInputEventMouseButton));
            OnGlobalInputEvent(inputEvent);
        }
        if (godotInputEvent is InputEventMouseMotion godotInputEventMouseMotion)
        {
            InputEvent inputEvent = new(InputEvent.Type.MouseMotion, false, GetGodotEventName(godotInputEventMouseMotion));
            OnGlobalInputEvent(inputEvent);
        }
    }

    #endregion

    #region Public Methods
    public static void OnGlobalInputEvent(InputEvent inputEvent)
    {
        foreach (var sharpHookEventName in inputEvent.SharpHookNames)
        {
            if (SharpHookEventStateMap.ContainsKey(sharpHookEventName))
            {
                SharpHookEventStateMap[sharpHookEventName] = inputEvent.Pressed;
            }
        }
        Instance.CallDeferred("emit_signal", "GlobalInputEvent", inputEvent.GodotInputEvent);
    }

    public static bool IsActionJustPressed(string actionName)
    {
        if (!InputEventStateMap.ContainsKey(actionName)) InputEventStateMap[actionName] = new()
        {
            {
                "Overall", new()
                {
                    {"UpdateFrame", 0},
                    {"PrevState", false},
                    {"State", false}
                }
            }
        };

        int updateFrame = (int)InputEventStateMap[actionName]["Overall"]["UpdateFrame"];
        
        InputEventStateMap[actionName]["Overall"]["PrevState"] = false;
        InputEventStateMap[actionName]["Overall"]["State"] = false;
        if (updateFrame != Engine.GetFramesDrawn()) // if not updated this frame
        {
            InputEventStateMap[actionName]["Overall"]["UpdateFrame"] = Engine.GetFramesDrawn();
            // add input event for every event in action
            foreach (Godot.InputEvent godotinputEvent in InputMap.ActionGetEvents(actionName))
            {
                string godotEventName = GetGodotEventName(godotinputEvent);

                if (!InputEventStateMap[actionName].TryGetValue(godotEventName, out Dictionary<string, Variant> eventDict))
                {
                    eventDict = new()
                    {
                        {"PrevState", false},
                        {"State", false}
                    };
                    InputEventStateMap[actionName][godotEventName] = eventDict;
                }

                eventDict["PrevState"] = eventDict["State"];
                foreach (var sharpHookEventName in GetSharpHookEventName(godotEventName))
                {
                    eventDict["State"] = SharpHookEventStateMap[sharpHookEventName];
                }
            }
        }

        foreach (var eventDict in InputEventStateMap[actionName].Values)
        {
            if ((bool)eventDict["PrevState"]) InputEventStateMap[actionName]["Overall"]["PrevState"] = true;
            if ((bool)eventDict["State"]) InputEventStateMap[actionName]["Overall"]["State"] = true;
        }

        bool prevState = (bool)InputEventStateMap[actionName]["Overall"]["PrevState"];
        bool state = (bool)InputEventStateMap[actionName]["Overall"]["State"];
        return !prevState && state;
    }
    public static bool IsActionPressed(string actionName) 
    { 
        if (!InputEventStateMap.ContainsKey(actionName)) InputEventStateMap[actionName] = new()
        {
            {
                "Overall", new()
                {
                    {"UpdateFrame", 0},
                    {"PrevState", false},
                    {"State", false}
                }
            }
        };

        int updateFrame = (int)InputEventStateMap[actionName]["Overall"]["UpdateFrame"];
        
        InputEventStateMap[actionName]["Overall"]["PrevState"] = false;
        InputEventStateMap[actionName]["Overall"]["State"] = false;
        if (updateFrame != Engine.GetFramesDrawn()) // if not updated this frame
        {
            InputEventStateMap[actionName]["Overall"]["UpdateFrame"] = Engine.GetFramesDrawn();
            // add input event for every event in action
            foreach (Godot.InputEvent godotinputEvent in InputMap.ActionGetEvents(actionName))
            {
                string godotEventName = GetGodotEventName(godotinputEvent);

                if (!InputEventStateMap[actionName].TryGetValue(godotEventName, out Dictionary<string, Variant> eventDict))
                {
                    eventDict = new()
                    {
                        {"PrevState", false},
                        {"State", false}
                    };
                    InputEventStateMap[actionName][godotEventName] = eventDict;
                }

                eventDict["PrevState"] = eventDict["State"];
                foreach (var sharpHookEventName in GetSharpHookEventName(godotEventName))
                {
                    eventDict["State"] = SharpHookEventStateMap[sharpHookEventName];
                }
            }
        }

        foreach (var eventDict in InputEventStateMap[actionName].Values)
        {
            if ((bool)eventDict["PrevState"]) InputEventStateMap[actionName]["Overall"]["PrevState"] = true;
            if ((bool)eventDict["State"]) InputEventStateMap[actionName]["Overall"]["State"] = true;
        }

        bool prevState = (bool)InputEventStateMap[actionName]["Overall"]["PrevState"];
        bool state = (bool)InputEventStateMap[actionName]["Overall"]["State"];

        return state && prevState; 
    }
    public static bool IsActionJustReleased(string actionName)
    {
        if (!InputEventStateMap.ContainsKey(actionName)) InputEventStateMap[actionName] = new()
        {
            {
                "Overall", new()
                {
                    {"UpdateFrame", 0},
                    {"PrevState", false},
                    {"State", false}
                }
            }
        };

        int updateFrame = (int)InputEventStateMap[actionName]["Overall"]["UpdateFrame"];
        
        InputEventStateMap[actionName]["Overall"]["PrevState"] = false;
        InputEventStateMap[actionName]["Overall"]["State"] = false;
        if (updateFrame != Engine.GetFramesDrawn()) // if not updated this frame
        {
            InputEventStateMap[actionName]["Overall"]["UpdateFrame"] = Engine.GetFramesDrawn();
            // add input event for every event in action
            foreach (Godot.InputEvent godotinputEvent in InputMap.ActionGetEvents(actionName))
            {
                string godotEventName = GetGodotEventName(godotinputEvent);

                if (!InputEventStateMap[actionName].TryGetValue(godotEventName, out Dictionary<string, Variant> eventDict))
                {
                    eventDict = new()
                    {
                        {"PrevState", false},
                        {"State", false}
                    };
                    InputEventStateMap[actionName][godotEventName] = eventDict;
                }

                eventDict["PrevState"] = eventDict["State"];
                foreach (var sharpHookEventName in GetSharpHookEventName(godotEventName))
                {
                    eventDict["State"] = SharpHookEventStateMap[sharpHookEventName];
                }
            }
        }

        foreach (var eventDict in InputEventStateMap[actionName].Values)
        {
            if ((bool)eventDict["PrevState"]) InputEventStateMap[actionName]["Overall"]["PrevState"] = true;
            if ((bool)eventDict["State"]) InputEventStateMap[actionName]["Overall"]["State"] = true;
        }

        bool prevState = (bool)InputEventStateMap[actionName]["Overall"]["PrevState"];
        bool state = (bool)InputEventStateMap[actionName]["Overall"]["State"];

        return prevState && !state;
    }

    public static Vector2 GetMousePosition()
    {
        Vector2 godotGlobalMousePosition = Instance.GetGlobalMousePosition();
        Vector2 screenPosition = DisplayServer.ScreenGetPosition(DisplayServer.GetPrimaryScreen()); 
        Vector2 framePosition = DisplayServer.WindowGetPosition(0);

        Vector2 mousePosition = framePosition - screenPosition + godotGlobalMousePosition;
        return mousePosition;
    }

    public static string GetGodotEventName(Key key)
    {
        return key.ToString();
    }
    public static string GetGodotEventName(Godot.MouseButton button)
    {
        return "Mouse" + button.ToString();
    }
    public static string GetGodotEventName(InputEventKey godotInputEventKey)
    {
        string name = "";
        // add modifier names
        if (godotInputEventKey.ShiftPressed) name += "Shift+";
        if (godotInputEventKey.CtrlPressed) name += "Ctrl+";
        if (godotInputEventKey.AltPressed) name += "Alt+";
        if (godotInputEventKey.MetaPressed) name += "Meta+";
        // add key name
        if (godotInputEventKey.Keycode != Key.None) name += GetGodotEventName(godotInputEventKey.Keycode);
        else if (godotInputEventKey.PhysicalKeycode != Key.None) name += GetGodotEventName(godotInputEventKey.PhysicalKeycode);
        return name;
    }
    public static string GetGodotEventName(InputEventMouseButton godotInputEventMouseButton)
    {
        return GetGodotEventName(godotInputEventMouseButton.ButtonIndex);
    }
    public static string GetGodotEventName(InputEventMouseMotion godotInputEventMouseMotion) 
    { 
        return "MouseMotion"; 
    }
    public static string GetGodotEventName(Godot.InputEvent godotInputEvent)
    {
        if (godotInputEvent is InputEventKey godotInputEventKey) return GetGodotEventName(godotInputEventKey);
        if (godotInputEvent is InputEventMouseButton godotInputEventMouseButton) return GetGodotEventName(godotInputEventMouseButton);
        if (godotInputEvent is InputEventMouseMotion godotInputEventMouseMotion) return GetGodotEventName(godotInputEventMouseMotion);
        return "None";
    }
    public static string GetGodotEventName(string sharpHookEventName)
    {
        if (SharpHookEventToGodotEventMap.ContainsKey(sharpHookEventName)) return SharpHookEventToGodotEventMap[sharpHookEventName];
        return "None";
    }

    public static string[] GetIndividualGodotEventName(Godot.InputEvent inputEvent) 
    { 
        return GetIndividualGodotEventName(GetGodotEventName(inputEvent)); 
    }
    public static string[] GetIndividualGodotEventName(string godotEventName)
    {
        string[] eventNames = godotEventName.Split('+');
        return eventNames;
    }

    public static string GetSharpHookEventName(KeyboardHookEventArgs keyboardHookEventArgs)
    {
        return keyboardHookEventArgs.Data.KeyCode.ToString();
    }
    public static string GetSharpHookEventName(MouseHookEventArgs mouseHookEventArgs)
    {
        if (mouseHookEventArgs.Data.Button == SharpHook.Data.MouseButton.NoButton) return "VcMouseMotion";
        return mouseHookEventArgs.Data.Button.ToString();
    }
    public static string GetSharpHookEventName(MouseWheelHookEventArgs mouseWheelHookEventArgs)
    {
        var direction = mouseWheelHookEventArgs.Data.Direction;
        var rotation = mouseWheelHookEventArgs.Data.Rotation;

        if (direction == SharpHook.Data.MouseWheelScrollDirection.Vertical)
        {
            if (rotation == -360) return "MouseWheelUp";
            if (rotation == 360) return "MouseWheelDown";
        }
        if (direction == SharpHook.Data.MouseWheelScrollDirection.Horizontal)
        {
            if (rotation == -360) return "MouseWheelLeft";
            if (rotation == 360) return "MouseWheelRight";
        }
        return "Undefined";
    }
    public static string GetSharpHookEventName(HookEventArgs hookEventArgs)
    {
        if (hookEventArgs is KeyboardHookEventArgs keyboardHookEventArgs) return GetSharpHookEventName(keyboardHookEventArgs);
        if (hookEventArgs is MouseHookEventArgs mouseHookEventArgs) return GetSharpHookEventName(mouseHookEventArgs);
        if (hookEventArgs is MouseWheelHookEventArgs mouseWheelHookEventArgs) return GetSharpHookEventName(mouseWheelHookEventArgs);
        return "Undefined";
    }
    public static string[] GetSharpHookEventName(string godotEventName)
    {
        List<string> sharpHookEventNames = [];
        string[] eventNames = GetIndividualGodotEventName(godotEventName);

        for(int i = 0; i < eventNames.Length; i++)
        {
            GodotEventToSharpHookEventMap.TryGetValue(eventNames[i], out string[] sharpHookEventName);
            sharpHookEventNames.AddRange(sharpHookEventName);
        }

        return [.. sharpHookEventNames];
    }
    
    public static Key GetGodotKeyEnumFromEventName(string eventName)
    {
        return Enum.Parse<Key>(eventName);
    }
    public static Godot.MouseButton GetGodotMouseButtonEnumFromEventName(string eventName)
    {
        eventName = eventName.Replace("Mouse", "");
        return Enum.Parse<Godot.MouseButton>(eventName);
    }

    public static KeyCode GetSharpHookKeyCodeEnumFromEventName(string eventName)
    {
        return Enum.Parse<KeyCode>(eventName);
    }
    public static SharpHook.Data.MouseButton GetSharpHookMouseButtonEnumFromEventName(string eventName)
    {
        if (eventName.Contains("Wheel")) return SharpHook.Data.MouseButton.NoButton;
        return Enum.Parse<SharpHook.Data.MouseButton>(eventName);
    }

    #endregion

    #region Private Methods
    private static void InitializeSignalCallbacks()
    {
        hook.HookEnabled += OnHookEnabled;
        hook.HookDisabled += OnHookDisabled;
        
        hook.KeyPressed += OnHookKeyPressed;
        hook.KeyReleased += OnHookKeyReleased;

        hook.MousePressed += OnHookMousePressed;
        hook.MouseReleased += OnHookMouseReleased;
        hook.MouseMoved += OnHookMouseMoved;
        hook.MouseWheel += OnHookMouseWheel;

    }
    private static void InitializeSharpHookEventStateMap()
    {
        string[] keyNames = Enum.GetNames(typeof(KeyCode));
        string[] mouseButtonNames = Enum.GetNames(typeof(SharpHook.Data.MouseButton));
        foreach (var keyName in keyNames)
        {
            SharpHookEventStateMap.Add(keyName, false);
        }
        foreach (var mouseButtonName in mouseButtonNames)
        {
            SharpHookEventStateMap.Add(mouseButtonName, false);
        }

        SharpHookEventStateMap.Add("MouseWheelUp", false);
        SharpHookEventStateMap.Add("MouseWheelDown", false);
        SharpHookEventStateMap.Add("MouseWheelLeft", false);
        SharpHookEventStateMap.Add("MouseWheelRight", false);
    }
    
    #endregion

    #region Signal Callbacks
    private static void OnHookEnabled(object _, HookEventArgs hookEventArgs) {}
    private static void OnHookDisabled(object _, HookEventArgs hookEventArgs) {}

    private static void OnHookKeyPressed(object _, KeyboardHookEventArgs keyboardHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.Key, true, keyboardHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    private static void OnHookKeyReleased(object _, KeyboardHookEventArgs keyboardHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.Key, false, keyboardHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    
    private static void OnHookMousePressed(object _, MouseHookEventArgs mouseHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.MouseButton, true, mouseHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    private static void OnHookMouseReleased(object _, MouseHookEventArgs mouseHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.MouseButton, false, mouseHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    private static void OnHookMouseMoved(object _, MouseHookEventArgs mouseHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.MouseMotion, false, mouseHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    private static void OnHookMouseWheel(object _, MouseWheelHookEventArgs mouseWheelHookEventArgs)
    {
        InputEvent inputEvent = new(InputEvent.Type.MouseWheel, false, mouseWheelHookEventArgs);
        OnGlobalInputEvent(inputEvent);
    }
    #endregion
}
