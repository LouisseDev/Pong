using Godot;
// using System;

public partial class PlayerGoal : Area2D
{
	[Signal]
	public delegate void PlayerScoreEventHandler();

	public void OnPlayerGoalBodyEntered(Node2D body)
	{
		EmitSignal(SignalName.PlayerScore);
	}
}
