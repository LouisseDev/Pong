using Godot;
// using System;

public partial class Player1 : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	// public override void _Ready()
	// {
	// }
	private int _speed = 300;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void GetInput()
	{
		Velocity = Transform.Y * Input.GetAxis("up", "down") * _speed;
	}
	public override void _Process(double delta)
	{
		GetInput();
		MoveAndSlide();
	}
}
