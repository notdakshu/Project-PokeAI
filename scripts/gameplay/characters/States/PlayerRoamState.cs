using System;
using Game.Core;
using Game.Utilities;
using Godot;
using Logger = Game.Core.Logger;

namespace Game.Gameplay
{
	public partial class PlayerRoamState : State
	{
		[ExportCategory("State Vars")]
		[Export]
		public PlayerInput PlayerInput;

		public override void _Process(double delta)
		{
			Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

			if (inputDir != Vector2.Zero)
			{
				// Snap to 4-way movement
				if (Math.Abs(inputDir.X) > Math.Abs(inputDir.Y))
				{
					inputDir = new Vector2(Math.Sign(inputDir.X), 0);
				}
				else
				{
					inputDir = new Vector2(0, Math.Sign(inputDir.Y));
				}

				// Reset hold time if changing direction
				if (PlayerInput.Direction != inputDir)
				{
					PlayerInput.Direction = inputDir;
					PlayerInput.TargetPosition = inputDir * Globals.Instance.GRID_SIZE;
					PlayerInput.HoldTime = 0;
				}

				PlayerInput.HoldTime += delta;

				if (PlayerInput.HoldTime > PlayerInput.HoldThreshold)
				{
					PlayerInput.EmitSignal(CharacterInput.SignalName.Walk);
				}
			}
			else
			{
				// No keys are pressed, check for quick tap to turn
				if (PlayerInput.HoldTime > 0 && PlayerInput.HoldTime <= PlayerInput.HoldThreshold)
				{
					PlayerInput.EmitSignal(CharacterInput.SignalName.Turn);
				}
				PlayerInput.HoldTime = 0;
			}
		}
	}
}
