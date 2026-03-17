using Godot;
using System;

public partial class Sprite2d : Sprite2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (GlobalInput.IsActionPressed("up"))
		{
			GlobalPosition -= new Vector2(0, 10);
		}

		if (GlobalInput.IsActionPressed("down"))
		{
			GlobalPosition += new Vector2(0, 10);
		}

		if (GlobalInput.IsActionPressed("left"))
		{
			GlobalPosition -= new Vector2(10, 0);
		}

		if (GlobalInput.IsActionPressed("right"))
		{
			GlobalPosition += new Vector2(10, 0);
		}
	}
}
