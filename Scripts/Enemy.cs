using Godot;
// using System;

public partial class Enemy : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Position = new Vector2(1088,320);
	}
	private int _speed = 300;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var ballPos = GetNode<CharacterBody2D>("/root/Node2D/Ball").Position;
		Velocity = Transform.Y * ballPos * _speed;
		GD.Print(ballPos);
		MoveAndSlide();
	}
}
