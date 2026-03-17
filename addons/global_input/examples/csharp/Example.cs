using Godot;
using ImGuiNET;
using System;
using System.Linq;

public partial class Example : Node2D
{
    public override void _Ready()
    {
        GlobalInput.Instance.GlobalInputEvent += OnGlobalInputEvent;
    }

    private void OnGlobalInputEvent(InputEvent inputEvent)
    {
        if (GlobalInput.IsActionJustReleased("ui_accept")) GD.Print("Just Released");
        if (GlobalInput.IsActionPressed("ui_accept")) GD.Print("Pressed");
        if (GlobalInput.IsActionJustPressed("ui_accept")) GD.Print("Just Pressed");
    }


    public override void _Process(double delta)
    {
        
        ImGui.Begin("Global Input");
        if (ImGui.TreeNodeEx("SharpHook Event State Map"))
        {
            foreach (var entry in GlobalInput.SharpHookEventStateMap)
            {
                ImGui.Text($"{entry.Key}: {entry.Value}");
            }
            ImGui.TreePop();

        }
        foreach (var entry in GlobalInput.InputEventStateMap)
        {
            var actionName = entry.Key;
            ImGui.Text($"{actionName}:");
            ImGui.Indent();
            foreach (var eventEntry in entry.Value)
            {
                ImGui.Text($"{eventEntry.Key}: {eventEntry.Value["PrevState"]} => {eventEntry.Value["State"]}");
            }
            ImGui.Unindent();
        }
        ImGui.End();
    }
}
