using System;

namespace TutorialScripts
{
    /// <summary>One scripted guest of the tutorial shift: the order, the milk asked for, how much the ticket explains.</summary>
    [Serializable]
    public class TutorialLesson
    {
        /// <summary>The recipe by its menu name (a starter: open from the first day).</summary>
        public string Recipe;

        /// <summary>The carton asked for by its name (PantrySettings.Milks); empty — any.</summary>
        public string Milk = string.Empty;

        /// <summary>The ticket names the item and the target of the next step; false — only the intro, the highlight and the refusals.</summary>
        public bool Detailed;

        /// <summary>The first line of the ticket.</summary>
        public string Intro;
    }
}
