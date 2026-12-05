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

- Unity 7000.0.0a23 (альфа Unity 7), URP 17.7, Input System, Addressables 5, UniTask (git), Test Framework 1.9.
- ~4,6 тыс. строк C# в `Assets/Scripts`, весь код авторский.
- Ветки: `main`, `develop`, `coffee-game-mechanics` (текущая), плюс старые эксперименты.

## Архитектура

### Сейчас (до миграции)

```
LoadGameComponent (точка входа): Awake → GameCrashHandler.Install + Bootstrap (UniTaskVoid),
                                  Update → GameSystemsHandler.UpdateSystems (try → Crash)
 ├─ Addressables: сцены, пул звуков
 ├─ GameContext: все *Component и *Mechanic, зависимости через конструктор (граф в одном месте)
 ├─ CoffeeGameFlow: весь проход игры — линейный Run() с прямыми вызовами механик; StageTracker.Stage(x)
 │                 пишет стадию/время/историю, кадры — FrameClock (тикает в конце Update раннера)
 └─ GameSystemsHandler: системы обновляются строго в порядке регистрации (List)
     └─ оставшиеся покадровые *System (GameState, Camera, Input, InterfaceScore, GameComplete, ExitGame) — убрать в шаге 5
                             + *Component (данные)
                             + *Mechanic (логика, IGameMechanic.UpdateMechanic(deltaTime))
```

- Ход игры — enum `GameScripts/GameStates`:
  `StartGame → DrawElements → SelectElements → CompareRecipe → StartBoil → BoilingCoffee →
  CalculateValue → ApproveRecipe → CoffeeShow → CompareLevelComplete → RewardElements →
  ChangeLevel → UpdateLevelView → …`, плюс `AwaitAnimation`, `GameOver`.
- Смена состояния: `gameSystemsHandler.StateSystem.Mechanic.ChangeState(...)`.
- Зависимости механик — через конструктор, собираются в `GameStartupScripts/GameContext`; сцены получают
  контекст в `InitializeSceneSystems(handler, context)`. `GetGameSystem` больше не используется.
- Баланс в ScriptableObject: `CoffeeDescription`, `CoffeeRecipeDescription`, `CoffeeElementDescription`,
  `DaysAchievementsDescription` → `DayAchievementsDescription` → `LevelAchievementDescription`,
  `AnimationsDescription`.
- Инвентарь: статический `ElementsStaticInventory` поверх PlayerPrefs.
- Анимации: своя библиотека `TweenScripts/*`, запуск через `UniTaskAnimationLazyObject`.
- Подсчёт: `(бодрость×мн + вкус×мн + цена рецепта) × мн. рецепта × мн. варки`
  (`CalculateResultMechanic`).
- Зависимость от порядка регистрации (раньше — скрытая, через порядок `Dictionary`; теперь явный список): `Input` → `ElementSelection` → `FillRecipe`
  (передают `CurrentTouchedContainer` в одном кадре) и `BoilingProcess` → `CompleteBoiling`
  (иначе `CalculateValue` возьмёт старый `BoilMultiplier`).

### Цель миграции: линейный `CoffeeGameFlow` вместо `*System`

Игра линейная, поэтому весь проход логики записан **последовательным async-кодом в одном классе** —
человек читает игру сверху вниз, как список функций. Это сознательное упрощение ради когнитивной
нагрузки: никаких таблиц «состояние → механики» и переходов, размазанных по механикам.

```csharp
// CoffeeGameFlow.Run(ct) — эскиз
Stage(GameStates.StartGame);       await _menu.WaitStartPressed(ct);
while (true) {
    Stage(GameStates.DrawElements);   await _draw.DrawHand(ct);
    Stage(GameStates.SelectElements); var selected = await _selection.WaitForSelection(ct);
    Stage(GameStates.CompareRecipe);  var recipe   = _recipes.Match(selected);
    Stage(GameStates.BoilingCoffee);  var boilMult = await _boiling.Boil(ct);
    Stage(GameStates.CalculateValue); var score    = _score.Calculate(selected, recipe, boilMult);
    Stage(GameStates.ApproveRecipe);  _inventory.Consume(selected);
    Stage(GameStates.CoffeeShow);     await _coffeeShow.Show(recipe, score, ct);
    Stage(GameStates.CompareLevelComplete); bool won = _levels.IsCompleted(score);
    if (won) _rewards.Grant(_levels.Current);
    Stage(GameStates.ChangeLevel);    var result = _levels.Advance(won);
    if (result == LevelResult.GameComplete) { Stage(GameStates.GameOver); await _gameOver.Show(ct); return; }
    Stage(GameStates.UpdateLevelView); await _levelView.Show(_levels.Current, ct);
}
```

- Механики **возвращают данные, а не следующее состояние**; `ChangeState` из механик уходит.
  Данные между шагами — локальные переменные; долгоживущее (рука, инвентарь, уровни) — в `GameContext`.
- Зависимости — через конструктор (`GameContext`), `GetGameSystem(typeof(X))` удаляется.
- `GameStates` — только метка стадии: `Stage()` пишет историю и время в стадии (источник для
  State Machine Debugger). `AwaitAnimation` и проверки `if (state != X) return` удаляются.
- Покадровое (Input, Camera, InterfaceScore) — явный короткий список в `Update()` раннера.
- Анимации ждутся через `await PlayAsync(ct)`, а не подписку на `AnimationCompleted` после `Forget()`.
- `LoadGameComponent` — только сборка объектов (composition root).

Шаги миграции (после каждого игра рабочая, каждый — отдельный коммит):
1. Раннер: `Update()` вместо цикла через `Forget()`, крэш-обработчик, отказ от `async void`. **Сделано.**
2. `GameContext` + внедрение через конструктор. **Сделано.**
3. `CoffeeGameFlow` в режиме «зеркала»: на каждой стадии ждёт ухода старых систем из состояния, пишет лог. **Сделано**
   (`GameFlowScripts/CoffeeGameFlow`, лог `[Flow]`, подписка на `GameStateMechanic.StateChanged`).
4. Стадии по одной переводятся на прямые вызовы из `Run`, их `*System` удаляются:
   логика (Compare, Calculate, Approve, Level*, Reward, LevelView) → варка → выбор → async-стадии.
   **Сделано** (4a логика, 4b варка, 4c выбор, 4d StartGame/CoffeeShow). Выбор **сделан** (4c, `await PlayAsync()`
   вместо подписки на `AnimationCompleted`). Варка **сделана** (4b): кадры flow получает
   от `FrameClock.Tick` в конце `LoadGameComponent.Update` (после покадровых систем).
5. Удалить `GameStateSystem`, `ChangeState`, `IGameSystem`, `IGameMechanic`, `GameSystemsHandler`;
   обновить этот раздел.

## Известные баги (подтверждены 2026-12-05, не исправлены)

| # | Где | Суть | Класс для аудита |
|---|---|---|---|
| 1 | `LevelCompleteMechanic.cs` | `IsLevelCompleted` ставится в `true` и никогда не сбрасывается → после первой победы проиграть нельзя | Сброс состояния |
| 2 | `LevelHandlerMechanic.cs` | `Level++` доходит до `Count`, сравнение `== Count` и `Day < Count` вместо `Count - 1` → IndexOutOfRange в `LevelViewMechanic`, `IsGameComplete` недостижим | Граничные условия |
| 3 | `GameSystemsHandler.UpdateSystems` | **Исправлен:** цикл в `LoadGameComponent.Update()`, `GameCrashHandler` останавливает игру на первом исключении (см. «Fail-fast»), `async void` убраны | Проглоченные исключения |
| 4 | `CoffeeDescription.GetRandomElementDescription` | Пустой список → `Random.Range(0,0)` → `list[0]` → исключение (→ №3). Рантайм не трогаем, фикс — правило в Data Validator | Пустые коллекции (данные) |
| 5 | Набор в руку + `ApproveRecipeMechanic` | Набор игнорирует количество, дубли в руке, счётчик уходит в минус | Инварианты данных |
| 6 | `ElementsRedrawMechanic` | Нажатие «Заменить» без выбора оставляет флаг `true`, замена срабатывает позже сама | Залипшие флаги ввода |
| 7 | `UniTaskAnimationLazyObject` + вызовы | `Play().Forget(); obj.AnimationCompleted += …` — при длительности 0 событие уходит до подписки; отмена не вызывает Completed → вечный `AwaitAnimation` | Порядок подписки / async |
| 8 | `LoadGameComponent.Awake`, `ElementsStaticInventory` | Стартовые ингредиенты перезаписываются в PlayerPrefs на каждом запуске, сохранение не вызывается | Персистентность |
| 9 | `ElementSelectionSystem` + `FillRecipeMechanic` | Клик мимо коллайдера не сбрасывает `CurrentTouchedContainer`, а `FillRecipe` всё равно запускается → прошлый ингредиент снова добавляется/убирается из рецепта без изменения на экране | Устаревшие данные между кадрами |
| 10 | `CompleteBoilingMechanic` | Было: без проверки состояния кнопка варки в любом состоянии переводила игру в `CalculateValue`. После 4b переход ведёт flow, но флаг `IsBoilingComplete` от нажатия вне варки залипает → следующая варка завершается на первом кадре | Залипшие флаги ввода |

Чек-лист аудита по этим классам — `Docs/AuditChecklist.md`.

## Правила работы с кодом

- Unity Editor запускает только владелец. Изменения в коде проверяются компиляцией и EditMode-тестами
  через Unity CLI в открытом редакторе (`unity recompile`, `unity command test run --mode editor`,
  `unity command console get`); смоук — `unity command editor.playmode start` + лог `[GameState]`.
  Сцены/префабы/ассеты без явной просьбы не трогать (YAML Unity легко сломать).
- Ограничение CLI: `runtime simulate_pointer` не доходит до игрового опроса `Mouse.current` (выбор
  ингредиентов); кнопка «Новая игра» (`OnMouse*`) нажимается. Полный раунд прогоняется через
  `script eval`: выбор — добавить контейнер руки в `FillRecipe.RecipeContainers` + `CompleteSelection.IsButtonPressedThisFrame`,
  варка — `CompleteBoiling.IsBoilingComplete` (контекст — приватное поле `_context` у `LoadGameComponent`).
  Лог `[GameState]`/`[Flow]` сравнивается с эталонным раундом до изменений.
- Не менять `.meta` файлы и GUID. Новые скрипты — без .meta (Unity создаст сам).
- Каждый фикс бага — отдельный коммит + EditMode-тест, воспроизводящий баг, + пункт в чек-листе аудита.
- Editor-тулы — в `Assets/Tools/<ToolName>/` с собственным `.asmdef` (Editor-only платформа),
  без ссылок из рантайм-сборок. Потом выносим в `Packages/`.
- Стиль: нейминг `*Component` (данные) / `*Mechanic` (логика), namespace по папке. Новых `*System`
  не создаём — весь проход игры только в `CoffeeGameFlow` (см. «Архитектура»).

### Fail-fast: игра падает на ошибках

Игра останавливается на первом исключении, а не пишет лог и продолжает — так баг виден в месте
возникновения, это упрощает ручное тестирование.

- **Не писать защитный код в рантайме:** никаких проверок на null/пустые списки, подстановок
  значений по умолчанию, `try/catch` вокруг механик ради продолжения работы.
- Единственный `catch` — крэш-обработчик верхнего уровня: `Debug.LogException` с текущей стадией и
  историей переходов → `Debug.Break()` в редакторе / выход в билде. К нему же подключён
  `UniTaskScheduler.UnobservedTaskException`, чтобы падали и задачи из `Forget()`.
- Глотать можно только `OperationCanceledException` при штатном выходе/смене сцены.
- Никаких `async void` — исключение из них не доходит до обработчика.
- Плохие данные ScriptableObject ловит Editor-only Data Validator до запуска, а не рантайм.
- Фикс бага чинит логику, а не прячет симптом проверкой. Тест на сам fail-fast: исключение в механике
  и в задаче из `Forget()` доходит до обработчика.

## Дорожная карта (черновик)

**Этап 0 (1–2 нед.) — стабилизация и тестовый контур**
- asmdef для рантайма (+ отдельный для `TweenScripts/Editor`) + EditMode-тесты; лог переходов
  и эталонная запись прохождения для сравнения после каждого шага миграции.
- Крэш-обработчик (fail-fast), отказ от `async void`.
- Миграция на `CoffeeGameFlow` (шаги в «Архитектура»); фиксы багов 1, 2, 5–10 — отдельными коммитами
  с тестами, удобнее после перевода логических стадий в чистые классы.

**Этап 1 (3–4 нед.) — первые тулы**
- *Data Validator*: проверка всех ScriptableObject (пустые списки, рецепты с несуществующими
  ингредиентами, недостижимые пороги, дубли имён) — меню + кнопка + CI-режим. Единственное место
  проверки данных (рантайм не защищается, см. «Fail-fast»); закрывает баг №4.
- *Score / Balance Simulator*: прогон N забегов без сцены → таблица распределения очков по уровням,
  поиск недостижимых порогов. Цель — гонять настоящий `CoffeeGameFlow` с ботом вместо игрока и
  мгновенными анимациями (view-зависимости за интерфейсами), а не копию логики.
- *State Machine Debugger*: окно редактора — текущая стадия `CoffeeGameFlow`, история переходов,
  сколько времени висит в стадии (по данным `Stage()`).

**Этап 2 (3–4 нед.) — аудит как продукт**
- Чек-лист аудита из таблицы багов выше + общие пункты (асинхронность, PlayerPrefs, Addressables).
- Roslyn-анализаторы для 2–3 самых частых классов. Главный — проглоченные исключения: `catch` без
  повторного `throw`, `async void`, `Forget()` без подключённого крэш-обработчика; плюс подписка
  после `Forget()`.
- Прогнать чек-лист на старом проекте SGJNOV2025 → сравнение «до/после» для девлога.

**Параллельно:** девлог по каждой закрытой задаче; геймдизайн (инструменты бариста, магазин, колода)
только после стабилизации.

## Открытые вопросы

- Вывод денег из РФ (Asset Store, Steam) — проверить до вложений в товарный вид тулов.
- Какие рутины пайплайна на основной работе раздражают больше всего → приоритет тулов.
