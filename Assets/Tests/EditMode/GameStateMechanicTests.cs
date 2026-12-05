using GameScripts;
using GameSystemsScripts.GameStateScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class GameStateMechanicTests
    {
        [Test]
        public void ChangeState_StoresPreviousState()
        {
            var component = new GameStateComponent();
            var mechanic = new GameStateMechanic(component);

            mechanic.SetStartState();
            mechanic.ChangeState(GameStates.DrawElements);

            Assert.AreEqual(GameStates.DrawElements, component.CurrentGameState);
            Assert.AreEqual(GameStates.StartGame, component.PreviousGameState);
        }
    }
}
