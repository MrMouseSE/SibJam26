namespace RunScreenScripts
{
    /// <summary>Draws a run screen (RunScreenMechanic) with placeholder art (Docs/MissingAssets.md).</summary>
    public class RunScreenViewMechanic
    {
        private readonly RunScreenViewComponent _component;

        public RunScreenViewMechanic(RunScreenViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(RunScreenViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Show(RunScreen screen)
        {
            var c = _component.Container;
            c.Title.text = screen.Title;
            c.Body.text = screen.Body;
            c.ButtonLabel.text = screen.Button;
            c.Root.SetActive(true);
        }

        public void Hide() => _component.Container.Root.SetActive(false);
    }
}
