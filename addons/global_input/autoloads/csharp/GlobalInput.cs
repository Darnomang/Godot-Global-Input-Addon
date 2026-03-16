using Godot;
using System;
using System.Collections.Generic;
using SharpHook;
using SharpHook.Data;

public partial class GlobalInput : Node
{
    static EventLoopGlobalHook hook;
    public static GlobalInput Instance { get; private set; }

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

    #endregion

    #region Public Methods
    public static bool IsActionPressed(string actionName)
    {
        return false;
    }
    #endregion

    #region Private Methods

    #endregion

    #region Signal Callbacks

    #endregion
}
