using System;
using GameScripts;
using UnityEngine;

namespace GameSystemsScripts.GameStateScripts
{
    public class GameStateMechanic : IGameMechanic
    {
        public GameStateComponent Component;
        public event Action<GameStates> StateChanged;

        public GameStateMechanic(GameStateComponent component)
        {
            Component = component;
        }
        
        public void SetStartState()
        {
            ChangeState(GameStates.StartGame);
        }

        public void ChangeState(GameStates newState)
        {
            Component.PreviousGameState = Component.CurrentGameState;
            Component.CurrentGameState = newState;
            var transition = $"{Component.PreviousGameState} -> {newState} (frame {Time.frameCount})";
            Component.History.Enqueue(transition);
            if (Component.History.Count > GameStateComponent.HistoryLength) Component.History.Dequeue();
            Debug.Log($"[GameState] {transition}");
            StateChanged?.Invoke(newState);
        }

        /// <summary>Crash report context: current state and recent transitions.</summary>
        public string Describe()
        {
            return $"State: {Component.CurrentGameState}. Recent transitions: {string.Join("; ", Component.History)}";
        }

        public void UpdateMechanic(float deltaTime)
        {
        }

        public void DisposeMechanic()
        {
        }
    }
}
