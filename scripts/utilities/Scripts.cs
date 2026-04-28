using Game.Core;
using Godot;
using Logger = Game.Core.Logger;

namespace Game.Utilities
{
    public abstract partial class State : Node
    {
        [Export]
        public Node StateOwner;

        public virtual void EnterState()
        {
            Logger.Info($"Entering: {GetType().Name} state...");
        }

        public virtual void ExitState()
        {
            Logger.Info($"Exiting: {GetType().Name} state...");
        }
    }
}
