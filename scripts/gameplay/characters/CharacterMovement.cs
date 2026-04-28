using System;
using Game.Core;
using Godot;
using Logger = Game.Core.Logger;

namespace Game.Gameplay
{
	public partial class CharacterMovement : Node
	{
		[Signal]
		public delegate void AnimationEventHandler(string animationType);

		[ExportCategory("Nodes")]
		[Export]
		public Node2D Character;

		[Export]
		public CharacterInput CharacterInput;

		[ExportCategory("Movement")]
		[Export]
		public Vector2 TargetPosition = Vector2.Down;

		[Export]
		public bool IsWalking = false;

		public override void _Ready()
		{
			CharacterInput.Walk += StartWalking;
			CharacterInput.Turn += Turn;

			// Snap to grid immediately so any off-grid spawn is corrected before first move
			SnapPositionToGrid();

			Logger.Info("Loading player movement component");
		}

		public override void _Process(double delta)
		{
			Walk(delta);
		}

		public bool IsMoving()
		{
			return IsWalking;
		}

		public void StartWalking()
		{
			if (!IsMoving())
			{
				EmitSignal(SignalName.Animation, "walk");
				TargetPosition =
					Character.Position + CharacterInput.Direction * Globals.Instance.GRID_SIZE;
				Logger.Info($"Moving from {Character.Position} to {TargetPosition}");
				IsWalking = true;
			}
		}

		public void Walk(double delta)
		{
			if (IsWalking)
			{
				Character.Position = Character.Position.MoveToward(
					TargetPosition,
					(float)delta * Globals.Instance.GRID_SIZE * 4
				);

				// Use exact equality check after MoveToward to avoid sub-pixel pop
				if (Character.Position == TargetPosition)
				{
					StopWalking();
				}
			}
		}

		public void StopWalking()
		{
			IsWalking = false;
			// Snap directly to the exact target — no rounding drift
			Character.Position = TargetPosition;
			CallDeferred(nameof(CheckIdleAnimation));
		}

		private void CheckIdleAnimation()
		{
			if (!IsWalking)
			{
				EmitSignal(SignalName.Animation, "idle");
			}
		}

		public void Turn()
		{
			EmitSignal(SignalName.Animation, "turn");
		}

		public void SnapPositionToGrid()
		{
			Character.Position = new Vector2(
				(float)Math.Round(Character.Position.X / Globals.Instance.GRID_SIZE)
					* Globals.Instance.GRID_SIZE,
				(float)Math.Round(Character.Position.Y / Globals.Instance.GRID_SIZE)
					* Globals.Instance.GRID_SIZE
			);
		}
	}
}
