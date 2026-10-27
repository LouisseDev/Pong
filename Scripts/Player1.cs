using Godot;
using System;

public partial class Player1 : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	// public override void _Ready()
	// {
	// }
	private int Speed = 300;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("up"))
		{
			Velocity = Vector2.Up * Speed;
		}
		if (Input.IsActionPressed("down"))
		{
			Velocity = Vector2.Down * Speed;
		}
		
		MoveAndSlide();
	}
}
