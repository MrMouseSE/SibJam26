using QueueScripts;
using UnityEngine;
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
                "Выдать (ход)", "Не сейчас", _component.Container.LevelCards[0]);
        }

        public void AskFull(GuestCardState card)
        {
            var type = _run.Guests[card.Type];
            var next = card.Level + 1 == 2 ? type.Level2 : type.Level3;
            Show($"Карта заполнена: {card.Name}",
                $"Повысить до уровня {card.Level + 1}: {next.Text}. Место в картотеке остаётся занятым.\n" +
                "Забрать карту: место освободится, гость станет обычным посетителем.",
                "Повысить", "Забрать карту", _component.Container.LevelCards[card.Level]);
        }

        public void AskInvite(GuestCardState card, DayState day)
        {
            var now = RegularsMechanic.VisitChance(_run, card, false);
            var invited = RegularsMechanic.VisitChance(_run, card, true);
            Show($"Приглашение на завтра: {card.Name}",
                $"Завтра придёт с шансом {invited:P0} вместо {now:P0}: приглашение не гарантирует визит.\n" +
                $"Приглашений на смену осталось {RegularsMechanic.InvitesLeft(_run, day)} из {_run.Regulars.InvitesPerShift}.",
                "Пригласить (ход)", "Не сейчас", _component.Container.InviteArt);
        }

        /// <summary>The tutorial: the lesson's goal missed (the panel of the cards, follow-up audit § 23).</summary>
        public void AskRepeat(string goal)
        {
            Show("Обучение", $"{goal}.\nПовторить этот урок или продолжить?", "Повторить", "Дальше", _component.Container.InviteArt);
        }

        private void Show(string title, string text, string yes, string no, Sprite art)
        {
            var c = _component.Container;
            // fit into the ArtSize square, centered on the anchor (the card and the coupon differ in size)
            c.CardArt.sprite = art;
            var b = art.bounds;
            var scale = c.ArtSize / Mathf.Max(b.size.x, b.size.y);
            c.CardArt.transform.localScale = new Vector3(scale, scale, 1f);
            c.CardArt.transform.localPosition = -b.center * scale;
            c.Root.SetActive(true);
            c.Title.text = title;
            c.Text.text = text;
            c.YesLabel.text = yes;
            c.NoLabel.text = no;
        }

        public void Close() => _component.Container.Root.SetActive(false);
    }
}
