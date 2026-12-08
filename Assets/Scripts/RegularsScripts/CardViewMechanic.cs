using QueueScripts;
using RunScripts;

namespace RegularsScripts
{
    /// <summary>Draws the card questions with placeholder art (Docs/MissingAssets.md).</summary>
    public class CardViewMechanic : ICardView
    {
        private readonly CardViewComponent _component;
        private readonly RunDescription _run;

        public CardViewMechanic(CardViewComponent component, RunDescription run)
        {
            _component = component;
            _run = run;
        }

        public void SetContainer(CardViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void AskOffer(Guest guest, RunState run)
        {
            var name = _run.Regulars.Names.Find(n => n.Sprite == guest.Sprite).Name;
            Show("Карта постоянного гостя",
                $"Гость доволен: {name} ({guest.Type.Name}). Выдать карту?\n" +
                "Постоянный гость приходит почти каждый день, его заказ известен заранее, в очереди он не капризничает. " +
                $"За заказы с карты — штампы, полная карта — новый уровень.\n" +
                $"Бланков {run.BlankCards}, картотека {run.Cards.Count + run.BlankCards}/{run.RegularsCap} (бланк тоже занимает место).",
                "Выдать (ход)", "Не сейчас", 1);
        }

        public void AskFull(GuestCardState card)
        {
            var type = _run.Guests[card.Type];
            var next = card.Level + 1 == 2 ? type.Level2 : type.Level3;
            Show($"Карта заполнена: {card.Name}",
                $"Повысить до уровня {card.Level + 1}: {next.Text}. Место в картотеке остаётся занятым.\n" +
                "Забрать карту: место освободится, гость станет обычным посетителем.",
                "Повысить", "Забрать карту", card.Level + 1);
        }

        private void Show(string title, string text, string yes, string no, int level)
        {
            var c = _component.Container;
            c.CardArt.sprite = c.LevelCards[level - 1];
            c.Root.SetActive(true);
            c.Title.text = title;
            c.Text.text = text;
            c.YesLabel.text = yes;
            c.NoLabel.text = no;
        }

        public void Close() => _component.Container.Root.SetActive(false);
    }
}
