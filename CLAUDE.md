# SibJam26 — Coffee Roguelike → R&D-полигон

## Зачем этот проект

Прототип с SibJam26 (ветка `coffee-game-mechanics`) — карточный рогалик в духе Balatro про варку кофе.
Дальше он служит **полигоном** для трёх треков:

1. **Инструменты разработки (Editor-only).** Делаем тулы, которые решают реальные проблемы этого проекта:
   валидация данных, симуляция баланса, отладка машины состояний. Требование: тул работает только в
   редакторе, на выходе стандартные ассеты/данные, в рантайм и на устройство ничего не попадает.
   Каждый тул проектируем как отдельный UPM-пакет (кандидат на портфолио/Asset Store).
2. **Методика аудита Unity-проектов.** Каждый найденный здесь класс бага → пункт чек-листа →
   по возможности автоматическая проверка (Roslyn-анализатор, editor-валидатор, тест).
3. **Девлог.** Побочный продукт треков 1–2: каждая задача = короткий пост (проблема → тул/правило → результат).

Ограничения: ~10 ч/неделю, горизонт 2–3 месяца. Игра — средство, а не цель; механики добавляем только
если они нужны для проверки тулов или удержания на плейтесте.

## Стек

- Unity 6.3, URP 17.7, Input System, Addressables 5, UniTask (git), Test Framework 1.9.
- ~4,6 тыс. строк C# в `Assets/Scripts`, весь код авторский.
- Ветки: `main`, `develop`, `coffee-game-mechanics` (текущая), плюс старые эксперименты.

## Архитектура

```
LoadGameComponent.Awake (точка входа, async void)
 ├─ Addressables: сцены, пул звуков
 └─ GameSystemsHandler: Dictionary<Type, IGameSystem>, цикл UniTask.Yield каждый кадр
     └─ ~27 систем, каждая = *System (условие запуска по GameState)
                             + *Component (данные)
                             + *Mechanic (логика, IGameMechanic.UpdateMechanic)
```

- Ход игры — enum `GameScripts/GameStates`:
  `StartGame → DrawElements → SelectElements → CompareRecipe → StartBoil → BoilingCoffee →
  CalculateValue → ApproveRecipe → CoffeeShow → CompareLevelComplete → RewardElements →
  ChangeLevel → UpdateLevelView → …`, плюс `AwaitAnimation`, `GameOver`.
- Смена состояния: `gameSystemsHandler.StateSystem.Mechanic.ChangeState(...)`.
- Зависимости между системами сейчас через `GetGameSystem(typeof(X))` + каст (план: конструктор).
- Баланс в ScriptableObject: `CoffeeDescription`, `CoffeeRecipeDescription`, `CoffeeElementDescription`,
  `DaysAchievementsDescription` → `DayAchievementsDescription` → `LevelAchievementDescription`,
  `AnimationsDescription`.
- Инвентарь: статический `ElementsStaticInventory` поверх PlayerPrefs.
- Анимации: своя библиотека `TweenScripts/*`, запуск через `UniTaskAnimationLazyObject`.
- Подсчёт: `(бодрость×мн + вкус×мн + цена рецепта) × мн. рецепта × мн. варки`
  (`CalculateResultMechanic`).

## Известные баги (подтверждены 2026-12-05, не исправлены)

| # | Где | Суть | Класс для аудита |
|---|---|---|---|
| 1 | `LevelCompleteMechanic.cs` | `IsLevelCompleted` ставится в `true` и никогда не сбрасывается → после первой победы проиграть нельзя | Сброс состояния |
| 2 | `LevelHandlerMechanic.cs` | `Level++` доходит до `Count`, сравнение `== Count` и `Day < Count` вместо `Count - 1` → IndexOutOfRange в `LevelViewMechanic`, `IsGameComplete` недостижим | Граничные условия |
| 3 | `GameSystemsHandler.UpdateSystems` | Цикл запущен через `.Forget()` без try/catch → любое исключение навсегда останавливает игру | Проглоченные исключения в главном цикле |
| 4 | `CoffeeDescription.GetRandomElementDescription` | Пустой список → `Random.Range(0,0)` → `list[0]` → исключение (→ №3) | Пустые коллекции |
| 5 | Набор в руку + `ApproveRecipeMechanic` | Набор игнорирует количество, дубли в руке, счётчик уходит в минус | Инварианты данных |
| 6 | `ElementsRedrawMechanic` | Нажатие «Заменить» без выбора оставляет флаг `true`, замена срабатывает позже сама | Залипшие флаги ввода |
| 7 | `UniTaskAnimationLazyObject` + вызовы | `Play().Forget(); obj.AnimationCompleted += …` — при длительности 0 событие уходит до подписки; отмена не вызывает Completed → вечный `AwaitAnimation` | Порядок подписки / async |
| 8 | `LoadGameComponent.Awake`, `ElementsStaticInventory` | Стартовые ингредиенты перезаписываются в PlayerPrefs на каждом запуске, сохранение не вызывается | Персистентность |

Также: `async void Awake` в точке входа (исключения теряются).

## Правила работы с кодом

- Unity Editor запускает только владелец. Изменения в коде проверяются компиляцией и EditMode-тестами;
  сцены/префабы/ассеты без явной просьбы не трогать (YAML Unity легко сломать).
- Не менять `.meta` файлы и GUID. Новые скрипты — без .meta (Unity создаст сам).
- Каждый фикс бага — отдельный коммит + EditMode-тест, воспроизводящий баг, + пункт в чек-листе аудита.
- Editor-тулы — в `Assets/Tools/<ToolName>/` с собственным `.asmdef` (Editor-only платформа),
  без ссылок из рантайм-сборок. Потом выносим в `Packages/`.
- Стиль: существующий нейминг (`*System/*Component/*Mechanic`), namespace по папке.

## Дорожная карта (черновик)

**Этап 0 (1–2 нед.) — стабилизация и тестовый контур**
- asmdef для рантайма + EditMode-тесты; фиксы багов 1–4, 7 с тестами.
- try/catch + лог в главном цикле, отказ от `async void`.

**Этап 1 (3–4 нед.) — первые тулы**
- *Data Validator*: проверка всех ScriptableObject (пустые списки, рецепты с несуществующими
  ингредиентами, недостижимые пороги, дубли имён) — меню + кнопка + CI-режим.
- *Score / Balance Simulator*: прогон N забегов без сцены (чистая логика подсчёта и набора) → таблица
  распределения очков по уровням, поиск недостижимых порогов.
- *State Machine Debugger*: окно редактора, показывающее текущий `GameState`, историю переходов,
  какая система ждёт/зависла.

**Этап 2 (3–4 нед.) — аудит как продукт**
- Чек-лист аудита из таблицы багов выше + общие пункты (асинхронность, PlayerPrefs, Addressables).
- Roslyn-анализаторы для 2–3 самых частых классов (подписка после `Forget()`, `async void`,
  `Forget()` без обработки ошибок).
- Прогнать чек-лист на старом проекте SGJNOV2025 → сравнение «до/после» для девлога.

**Параллельно:** девлог по каждой закрытой задаче; геймдизайн (инструменты бариста, магазин, колода)
только после стабилизации.

## Открытые вопросы

- Вывод денег из РФ (Asset Store, Steam) — проверить до вложений в товарный вид тулов.
- Какие рутины пайплайна на основной работе раздражают больше всего → приоритет тулов.
