using System;
using Game.Core;
using Godot;
using Logger = Game.Core.Logger;

namespace Game.Gameplay
{
	public partial class CharacterAnimation : AnimatedSprite2D
	{
		[ExportCategory("Nodes")]
		[Export]
		public CharacterInput CharacterInput;

		[Export]
		public CharacterMovement CharacterMovement;

		[ExportCategory("Animations Vars")]
		[Export]
		public ECharacterAnimation ECharacterAnimation = ECharacterAnimation.idle_Down;

		public override void _Ready()
		{
			CharacterMovement.Animation += PlayAnimation;
			Logger.Info("Loading player animation component");
		}

		public void PlayAnimation(string animationType)
		{
			ECharacterAnimation previousAnimation = ECharacterAnimation;

			switch (animationType)
			{
				case "walk":
					if (CharacterInput.Direction == Vector2.Up)
						ECharacterAnimation = ECharacterAnimation.walk_Up;
					else if (CharacterInput.Direction == Vector2.Down)
						ECharacterAnimation = ECharacterAnimation.walk_Down;
					else if (CharacterInput.Direction == Vector2.Left)
						ECharacterAnimation = ECharacterAnimation.walk_Left;
					else if (CharacterInput.Direction == Vector2.Right)
						ECharacterAnimation = ECharacterAnimation.walk_Right;
					break;
				case "turn":
					if (CharacterInput.Direction == Vector2.Up)
						ECharacterAnimation = ECharacterAnimation.turn_Up;
					else if (CharacterInput.Direction == Vector2.Down)
						ECharacterAnimation = ECharacterAnimation.turn_Down;
					else if (CharacterInput.Direction == Vector2.Left)
						ECharacterAnimation = ECharacterAnimation.turn_Left;
					else if (CharacterInput.Direction == Vector2.Right)
						ECharacterAnimation = ECharacterAnimation.turn_Right;
					break;
				case "idle":
					if (CharacterInput.Direction == Vector2.Up)
						ECharacterAnimation = ECharacterAnimation.idle_Up;
					else if (CharacterInput.Direction == Vector2.Down)
						ECharacterAnimation = ECharacterAnimation.idle_Down;
					else if (CharacterInput.Direction == Vector2.Left)
						ECharacterAnimation = ECharacterAnimation.idle_Left;
					else if (CharacterInput.Direction == Vector2.Right)
						ECharacterAnimation = ECharacterAnimation.idle_Right;
					break;
			}

			if (previousAnimation != ECharacterAnimation)
			{
				string animName = ECharacterAnimation.ToString().ToLower();
				Logger.Info("Playing animation: " + animName);
				Play(animName);
			}
		}
	}
}
