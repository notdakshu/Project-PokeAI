# Project PokeAI (v1.0)

A modular C# framework built in Godot 4 for top-down creature games. This project provides a clean, state-based foundation for grid movement and immersive environments, designed to be easily extended with AI-driven behaviors.

## 👀 Demo Video
[![Watch the demo](https://img.youtube.com/vi/XprWS9bY0Cc/0.jpg)](https://youtu.be/XprWS9bY0Cc)

## 🚀 Release Highlights (v1.0)
*   **Modular C# Architecture:** Clean separation of concerns using a State Machine and component-based design.
*   **Dynamic Day-Night Cycle:** Real-time atmospheric lighting transitions with synchronized particle systems (Clouds/Night particles).
*   **Atmospheric Audio System:** Playlist-based music player with smooth cross-fading and a dedicated playback UI.
*   **Grid Movement Engine:** Snap-to-grid movement system with integrated animation state handling.

## 📂 Project Structure

### 🧠 Core & Utilities
*   `scripts/core/`: Contains global managers, custom logging system, and shared enums.
*   `scripts/utilities/`: Generic State Machine implementation and base state classes.

### 🎮 Gameplay Logic
*   `scripts/gameplay/`:
    *   `DayNightCycle.cs`: Manages world environment colors and light energy.
    *   `MusicPlayer.cs`: Handles playlist logic and audio transitions.
    *   `MusicUI.cs`: User interface for controlling the soundtrack.
*   `scripts/gameplay/characters/`:
    *   `CharacterMovement.cs`: Handles the grid-based position logic.
    *   `CharacterAnimation.cs`: Directs sprite animations based on state/direction.
    *   `PlayerRoamState.cs`: Processes player input and triggers movement signals.

### 🗺️ Scenes & Resources
*   `scenes/core/`: The `GameManager` root scene.
*   `scenes/levels/`: Game world maps (Small Town and starting regions).
*   `scenes/characters/`: Player and NPC scene templates.
*   `resources/tilesets/`: Optimized TileSet resources with layer configurations.

## 🧠 AI Integration Roadmap
The project is built to support a tiered NPC intelligence system, moving from simple scripts to dynamic LLM-driven interactions:

*   **Tier 1: Deterministic Logic (Scripted):** Basic state-based movement (Patrol, Stationary, Random Wander) and standard trigger-based interactions.
*   **Tier 2: Predictive Decision Trees (ML):** Implementation of Decision Trees/Random Forests for environment-aware pathfinding and reactive behaviors.
*   **Tier 3: LLM-Integrated NPCs (Generative AI):** Full conversational capabilities via Hugging Face API integration and personality-driven dynamic dialogue.

## 🛠️ Technology Stack
*   **Engine:** Godot 4.6+
*   **Language:** C# (.NET 8/9)
*   **Rendering:** GL Compatibility (Web-ready)

## 🗺️ Roadmap (Upcoming Features)
- [ ] **v1.1 - Physics Update:** Implement collision detection for buildings and boundaries.
- [ ] **v1.2 - Scaling Update:** Finalize the sub-viewport resolution scaling for pixel-perfect display.
- [ ] **v2.0 - AI Integration:** Deploy LLM-driven NPCs using the Hugging Face API integration.
