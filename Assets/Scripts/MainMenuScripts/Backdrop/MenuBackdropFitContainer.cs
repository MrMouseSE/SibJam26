using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    /// <summary>Scales the menu backdrop so it covers the menu camera view at any screen aspect.
    /// The backdrop faces the menu camera pose at Distance; VerticalFov is the game camera's.</summary>
    public class MenuBackdropFitContainer : MonoBehaviour
    {
        public SpriteRenderer Base;
        public float Distance = 26f;
        public float VerticalFov = 60f;

        private float _appliedAspect = -1f;

        private void LateUpdate()
        {
            float aspect = (float)Screen.width / Screen.height;
            if (Mathf.Approximately(aspect, _appliedAspect)) return;

            _appliedAspect = aspect;
            float scale = MenuBackdropMath.CoverScale(Base.sprite.bounds.size, Distance, VerticalFov, aspect);
            transform.localScale = Vector3.one * scale;
        }
    }
}
