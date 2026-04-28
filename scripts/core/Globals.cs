using System;
using Godot;

namespace Game.Core
{
	public partial class Globals : Node
	{
		public static Globals Instance { get; private set; }

		[ExportCategory("Gameplay")]
		[Export]
		public int GRID_SIZE = 16;
		
		[Export]
		public float CAMERA_ZOOM_IDLE = 4.5f;

		[Export]
		public float CAMERA_ZOOM_WALK = 4.0f;

		public override void _Ready()
		{
			Instance = this;
			Logger.Info("Loading Globals");
		}
	}
}
