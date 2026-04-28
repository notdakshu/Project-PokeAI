using Godot;
using System.Collections.Generic;
using Logger = Game.Core.Logger;

namespace Game.Gameplay
{
	public partial class DayNightCycle : CanvasModulate
	{
		[ExportCategory("Cycle Settings")]
		[Export] public float TotalCycleDuration = 120.0f; // 2 minutes total
		
		[ExportCategory("Colors")]
		[Export] public Color DayColor = Colors.White;
		[Export] public Color EveningColor = new Color(0.85f, 0.55f, 0.35f, 1.0f); // Orange sunset
		[Export] public Color NightColor = new Color(0.45f, 0.50f, 0.65f, 1.0f); // Slightly darker moody blue
		[Export] public Color MorningColor = new Color(0.65f, 0.75f, 0.90f, 1.0f); // Pale Blue/Pinkish sunrise

		[ExportCategory("Environment References")]
		[Export] public GpuParticles2D NightParticles;
		[Export] public GpuParticles2D DayClouds;
		[Export] public Vector2 CloudScrollSpeed = new Vector2(30.0f, 15.0f);

		private float currentTime = 0.0f;
		private Dictionary<PointLight2D, float> originalEnergies = new Dictionary<PointLight2D, float>();

		public override void _Ready()
		{
			Color = DayColor;
			CallDeferred(nameof(InitializeLights));
			Logger.Info("DayNightCycle initialized with continuous transition.");
		}

		private void InitializeLights()
		{
			UpdateLightsList();
			foreach (var light in originalEnergies.Keys)
			{
				light.Energy = 0;
				light.Visible = false;
			}
		}

		public override void _Process(double delta)
		{
			currentTime += (float)delta;
			if (currentTime >= TotalCycleDuration)
			{
				currentTime -= TotalCycleDuration;
			}

			float timeRatio = currentTime / TotalCycleDuration;

			// Continuously update color and light energy
			Color = GetTimeColor(timeRatio);
			UpdateLightsEnergy(timeRatio);

			// Handle Particles (Night only) and Clouds (Day only)
			// Day: 0.0 -> 0.35 and 0.85 -> 1.0
			// Night: 0.35 -> 0.85
			bool isNight = timeRatio >= 0.35f && timeRatio < 0.85f;
			
			if (NightParticles != null)
				NightParticles.Emitting = isNight;
			
			if (DayClouds != null)
			{
				DayClouds.Emitting = !isNight;
				// Also toggle visibility of the parent layer if needed
				if (DayClouds.GetParent() is CanvasLayer layer)
				{
					layer.Visible = !isNight;
				}
			}
		}

		private void UpdateLightsEnergy(float t)
		{
			UpdateLightsList();
			
			float energyRatio = 0.0f;

			if (t < 0.2f) {
				energyRatio = 0.0f;
			} else if (t < 0.35f) {
				// Sunset (White -> Orange): 0% to 50% brightness
				energyRatio = (t - 0.2f) / 0.15f * 0.5f;
			} else if (t < 0.5f) {
				// Dusk (Orange -> Night Blue): 50% to 100% brightness
				energyRatio = 0.5f + (t - 0.35f) / 0.15f * 0.5f;
			} else if (t < 0.7f) {
				// Night: 100% brightness
				energyRatio = 1.0f;
			} else if (t < 0.85f) {
				// Dawn (Night Blue -> Morning Blue): 100% to 50% brightness
				energyRatio = 1.0f - (t - 0.7f) / 0.15f * 0.5f;
			} else if (t < 1.0f) {
				// Sunrise (Morning Blue -> White): 50% to 0% brightness
				energyRatio = 0.5f - (t - 0.85f) / 0.15f * 0.5f;
			}

			foreach (var kvp in originalEnergies)
			{
				var light = kvp.Key;
				if (IsInstanceValid(light))
				{
					light.Energy = kvp.Value * energyRatio;
					light.Visible = light.Energy > 0.001f;
				}
			}
		}

		private Color GetTimeColor(float t)
		{
			// Natural rhythm schedule:
			// 0.00 -> 0.20 (24s): Full Day (White)
			// 0.20 -> 0.35 (18s): Sunset (White -> Orange)
			// 0.35 -> 0.50 (18s): Dusk (Orange -> Night Blue)
			// 0.50 -> 0.70 (24s): Full Night (Night Blue)
			// 0.70 -> 0.85 (18s): Dawn (Night Blue -> Pale Morning Blue)
			// 0.85 -> 1.00 (18s): Sunrise (Pale Morning Blue -> White)
			
			if (t < 0.2f)
				return DayColor;
			else if (t < 0.35f)
				return DayColor.Lerp(EveningColor, (t - 0.2f) / 0.15f);
			else if (t < 0.5f)
				return EveningColor.Lerp(NightColor, (t - 0.35f) / 0.15f);
			else if (t < 0.7f)
				return NightColor;
			else if (t < 0.85f)
				return NightColor.Lerp(MorningColor, (t - 0.7f) / 0.15f);
			else
				return MorningColor.Lerp(DayColor, (t - 0.85f) / 0.15f);
		}

		private void UpdateLightsList()
		{
			var nodes = GetTree().GetNodesInGroup("Lights");
			foreach (var node in nodes)
			{
				if (node is PointLight2D light && !originalEnergies.ContainsKey(light))
				{
					originalEnergies[light] = light.Energy;
				}
			}
		}
	}
}
