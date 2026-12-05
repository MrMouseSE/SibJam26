using System;
using System.Collections.Generic;
using GameSystemsScripts;
using GameSystemsScripts.GameStateScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemsHandler
    {
        public GameStateSystem StateSystem;

        // Systems update strictly in registration order: some of them pass data to each other
        // within one frame (Input -> ElementSelection -> FillRecipe, BoilingProcess -> CompleteBoiling).
        private readonly List<IGameSystem> _orderedSystems = new List<IGameSystem>();
        private readonly HashSet<Type> _registeredTypes = new HashSet<Type>();

        public bool IsRunning { get; private set; } = true;

        public void AddStateSystem(GameStateSystem stateSystem)
        {
            StateSystem = stateSystem;
            AddGameSystem(stateSystem);
        }

        public void AddGameSystem(IGameSystem gameSystem)
        {
            if (!_registeredTypes.Add(gameSystem.GetType()))
                throw new InvalidOperationException($"System {gameSystem.GetType().Name} is already registered");
            _orderedSystems.Add(gameSystem);
        }

        public void RemoveGameSystem(IGameSystem gameSystem)
        {
            _registeredTypes.Remove(gameSystem.GetType());
            _orderedSystems.Remove(gameSystem);
        }

        public void InitializeSystems()
        {
            foreach (var gameSystem in _orderedSystems)
            {
                gameSystem.Initialize(this);
            }
        }

        /// <summary>One frame of the game. Called from the runner's Update; exceptions are not caught here.</summary>
        public void UpdateSystems(float deltaTime)
        {
            foreach (var gameSystem in _orderedSystems)
            {
                if (!IsRunning) return;
                gameSystem.UpdateSystem(this, deltaTime);
            }
        }

        public void DisposeSystems()
        {
            IsRunning = false;
            foreach (var gameSystem in _orderedSystems)
            {
                gameSystem.DisposeSystem();
            }
        }
    }
}
