using TMPro;
using UnityEngine;

namespace RunScreenScripts
{
    /// <summary>Scene references of the run screen: a panel over everything with one button (ControlId.RunScreenOk).</summary>
    public class RunScreenViewContainer : MonoBehaviour
    {
        /// <summary>The panel, active only while a screen is shown.</summary>
        public GameObject Root;
        public TMP_Text Title;
        public TMP_Text Body;
        public TMP_Text ButtonLabel;
    }
}
