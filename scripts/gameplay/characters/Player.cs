using System;
using Game.Utilities;
using Godot;

namespace Game.Gameplay
{
	public partial class Player : CharacterBody2D
	{
		[Export]
		public StateMachine StateMachine;

		public override void _Ready()
		{
			if (StateMachine == null)
			{
				StateMachine = GetNode<StateMachine>("StateMachine");
			}
			StateMachine.ChangeState(GetNode<State>("StateMachine/Roam"));
		}
	}
}
