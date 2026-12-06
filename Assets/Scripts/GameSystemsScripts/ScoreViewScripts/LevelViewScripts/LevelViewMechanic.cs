namespace GameSystemsScripts.ScoreViewScripts.LevelViewScripts
{
    public class LevelViewMechanic
    {
        public LevelViewComponent Component;

        public LevelViewMechanic(LevelViewComponent component)
        {
            Component = component;
        }

        public void SetViewContainer(LevelViewContainer container)
        {
            Component.Container = container;
            Component.Container.DayIndex.text = "1";
            Component.Container.LevelIndex.text = "1";
        }

        public void Show(int placeNumber, int dayNumber)
        {
            Component.Container.LevelIndex.text = placeNumber.ToString();
            Component.Container.DayIndex.text = dayNumber.ToString();
        }
    }
}
