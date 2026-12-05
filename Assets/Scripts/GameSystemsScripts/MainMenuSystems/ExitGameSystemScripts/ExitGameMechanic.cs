using Cysharp.Threading.Tasks;
using MainMenuScripts;
using UnityEngine;

namespace GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts
{
    public class ExitGameMechanic
    {
        public ExitGameComponent Component;
        public ExitGameMechanic(ExitGameComponent component)
        {
            Component = component;
        }

        /// <summary>Called by the main menu scene container once its button exists.</summary>
        public void SetButtonContainer(MenuButtonContainer container)
        {
            Component.Container = container;
            Component.Container.OnButtonPushed += ExitGameMethod;
        }

        private void ExitGameMethod()
        {
            Component.IsGameExitProcess = true;
        }

        public void Exit()
        {
            Component.Container.OnButtonPushed -= ExitGameMethod;
            ExitApplication().Forget();
        }

        private async UniTaskVoid ExitApplication()
        {
            await UniTask.WaitForSeconds(1f);
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}