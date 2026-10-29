using Godot;
// using System;

public partial class Enemy : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	// public override void _Ready()
	// {
	// 	Position = new Vector2(1088,320);
	// }
	private Vector2 ballPos;
	private int _speed = 300;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		ballPos = GetNode<CharacterBody2D>("/root/Node2D/Ball").GlobalPosition;
		if (ballPos.X > 448)
		{
			if (ballPos.Y < Position.Y)
			{
				Velocity = Transform.Y * Vector2.Up * _speed;
			}
			if (ballPos.Y > Position.Y)
			{
				Velocity = Transform.Y * Vector2.Down * _speed;
			}
		}
		
		MoveAndSlide();
	}
}
