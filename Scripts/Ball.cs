using Godot;
// using System;

public partial class Ball : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var topLeft = new Vector2(-1,1);
		Velocity = topLeft * 400;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var collision = MoveAndCollide(Velocity * (float)delta);
		if (collision != null)
		{
			Velocity = Velocity.Bounce(collision.GetNormal());
		}
	}

	// Resets Ball Position
	public void Reset()
	{
		Position = new Vector2(576,320);
		_Ready();
	}

	// Called when Player scores
	public void OnPlayerGoalPlayerScore()
	{
		Reset();
	}
	
	// Called when Enemy scores
	public void OnEnemyGoalEnemyScore()
	{
		Reset();
	}
}
