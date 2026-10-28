using Godot;
// using System;

public partial class EnemyGoal : Area2D
{
	[Signal]
	public delegate void EnemyScoreEventHandler();

	public void OnEnemyGoalBodyEntered(Node2D body)
	{
		EmitSignal(SignalName.EnemyScore);
		GD.Print("Enemy score :(");
	}
}
