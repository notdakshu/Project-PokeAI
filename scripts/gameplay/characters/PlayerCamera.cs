using Game.Core;
using Godot;

namespace Game.Gameplay
{
    public partial class PlayerCamera : Camera2D
    {
        [Export]
        public CharacterMovement Movement;

        [Export]
        public float ZoomInSmoothing = 1.0f;

        [Export]
        public float ZoomOutSmoothing = 4.0f;

        public override void _Ready()
        {
            // Initialize zoom to idle zoom
            float zoom = Globals.Instance.CAMERA_ZOOM_IDLE;
            Zoom = new Vector2(zoom, zoom);
        }

        public override void _Process(double delta)
        {
            if (Movement == null)
                return;

            bool isMoving = Movement.IsMoving();
            float targetZoomValue = isMoving
                ? Globals.Instance.CAMERA_ZOOM_WALK
                : Globals.Instance.CAMERA_ZOOM_IDLE;

            float smoothing = isMoving ? ZoomOutSmoothing : ZoomInSmoothing;

            Vector2 targetZoom = new Vector2(targetZoomValue, targetZoomValue);
            Zoom = Zoom.Lerp(targetZoom, (float)delta * smoothing);
        }
    }
}
