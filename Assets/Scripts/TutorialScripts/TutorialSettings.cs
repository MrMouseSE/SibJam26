using System;
using System.Collections.Generic;

namespace TutorialScripts
{
    /// <summary>
    /// The tutorial shift (audit 2026-12-15, plan task 16): a playtest scenario, off by default (menu
    /// SibJam26/Playtest/Tutorial Shift). On: the first shift of a new run starts with these guests one by one instead of
    /// random arrivals; after the last one the normal line comes back. The later shifts are untouched.
    /// </summary>
    [Serializable]
    public class TutorialSettings
    {
        public bool Enabled;

        /// <summary>A lesson guest never leaves the line and expects nothing: the lesson is the steps, not the score.</summary>
        public int Patience = 999;

        /// <summary>How many times a shift a lesson with its goal missed may be tried again (the player chooses).</summary>
        public int Repeats = 3;

        public List<TutorialLesson> Lessons = new()
        {
            new() { Recipe = "Эспрессо", Detailed = true, Intro = "Обучение: рожок носят мышью от станции к станции." },
            new() { Recipe = "Американо", Intro = "Обучение: сверьтесь с талоном — у американо есть шаг, которого нет у эспрессо." },
            new() { Recipe = "Капучино", Milk = "овсяное", Intro = "Обучение: гость просит овсяное молоко — найдите его пакет." },
            new() { Recipe = "Эспрессо", Intro = "Обучение: теперь сами, без подсказок." },
        };
    }
}
