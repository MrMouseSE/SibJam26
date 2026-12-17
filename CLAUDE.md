# SibJam26 — кофейни Саввы → R&D-полигон

## Зачем этот проект

Прототип с SibJam26 (ветка `coffee-game-mechanics`). С 2026-12-06 — **иммерсивный пошаговый симулятор
бариста** в духе Papers Please: игрок работает за стойкой мышью, каждая операция — отдельная механика
(заказ, кофе, помол, темперовка, пролив, молоко, пар, латте-арт, подача). От Balatro осталось накопление
очков (база + плюсы, × множители). Забег — 20 кофеен Саввы: неделя в каждой, выкуп помещения, переезд.

Проект остаётся **полигоном** для трёх треков:

1. **Инструменты разработки (Editor-only).** Тулы решают реальные проблемы этого проекта: валидация данных,
   симуляция баланса, отладка стадий, сборка сцен. Тул работает только в редакторе, на выходе стандартные
   ассеты/данные, в рантайм ничего не попадает. Каждый тул — кандидат в отдельный UPM-пакет.
2. **Методика аудита Unity-проектов.** Каждый найденный класс бага → пункт чек-листа → по возможности
   автоматическая проверка (Roslyn-анализатор, editor-валидатор, тест).
3. **Девлог.** Каждая задача = короткий пост (проблема → тул/правило → результат).

Ограничения: ~10 ч/неделю. Механики делаем все из `Docs/Mechanics.md`, с возможностью добавлять новые;
каждую полирует ручным тестированием владелец.

## Документы

| Документ | О чём |
|---|---|
| `Docs/GameDesign.md` | правила игры: забег, ходы, очередь, хайп, постоянные гости, сохранение, цели баланса |
| `Docs/Mechanics.md` | станции стойки: что делает игрок, результат, заглушка, как добавить механику |
| `Docs/DevelopmentPlan.md` | что оставить / переделать / удалить в коде, этапы, тулы по ходу |
| `Docs/MissingAssets.md` | недостающий арт и звук, статус заглушек |
| `Docs/Items.md` | спрайты предметов к генерации: листы, имена, приоритет |
| `Docs/Levels.md`, `Docs/Customers.md` | лор, 20 помещений, спрайты посетителей и правила их постановки |
| `Docs/AuditChecklist.md` | чек-лист аудита по найденным классам багов |
| `Docs/Progression.md` | прогрессия забега (план 2026-12-14): открытие рецептов, карта города с выбором кофейни, наследие, правила кофеен; идеи для проверки; решения владельца |
| `Docs/Difficulty.md` | рычаги сложности (основные / второстепенные), как сложность растёт сейчас, кривая сложности по кофейням (предложение) |
| `Docs/Architecture.md` | **генерируется**: как найти что угодно, граф логики (mermaid), таблица всех членов `GameContext` — кто от кого зависит, где работает, какая сцена подключает |

**Все решения, принятые до нового геймдизайна, устарели:** если код, данные или правило противоречат
`Docs/GameDesign.md`, переделываем (план — `Docs/DevelopmentPlan.md`).

## Стек

- Unity 7000.0.0a23 (альфа Unity 7), URP 17.7, Input System, Addressables 5, UniTask (git), Test Framework 1.9.
- ~10 тыс. строк C# в `Assets/Scripts`, ~4,8 тыс. в `Assets/Tools` (с тестами тулов), ~4 тыс. в `Assets/Tests`;
  весь код авторский.
- Ветки: `main`, `develop`, `coffee-game-mechanics` (текущая), плюс старые эксперименты.

## Архитектура

```
LoadGameComponent (раннер, composition root):
  Awake  → GameCrashHandler.Install + Bootstrap (UniTaskVoid): Addressables, GameContext, сцены, flow.Run
  Update → явный покадровый список: Camera → Input → интерфейс → Clock.Tick (кадр flow); try → Crash
 ├─ GameContext: баланс (ScriptableObject), все *Component (данные) и *Mechanic (логика);
 │               зависимости через конструктор — граф игры в одном месте
 ├─ CoffeeGameFlow.Run: весь проход игры сверху вниз, прямые вызовы механик
 │   ├─ StageTracker.Stage(x): метка стадии, время, история, лог [Flow]
 │   └─ FrameClock: кадры для покадровых стадий; тикает раннер после покадрового списка
 └─ Сцены: ISceneRoot.InitializeSceneSystems(context) — контейнеры сцены передают view в механики (Set*Container)
```

Игра линейная, поэтому весь проход логики — **последовательный async-код в одном классе**
(`GameFlowScripts/CoffeeGameFlow.cs`): человек читает игру сверху вниз, как список функций. Никаких таблиц
«состояние → механики» и переходов, размазанных по механикам.

**Целевая структура (переход по `Docs/DevelopmentPlan.md`):**
- Проход: забег → помещение (неделя) → день (смена из ходов → вечер) → гость: заказ → станции → подача.
- Станции — `IStation` (`Docs/Mechanics.md`): новая механика = класс + данные, поток не меняется.
  Пока механика не готова — заглушка `Stub*Station`.
- Состояние в трёх слоях: `RunState` (сохраняется на старте недели), `PlaceState` (кошелёк, оборудование,
  хайп, сид недели), `DayState` (очередь, ходы). Без статического состояния.
- Случайность логики — только `IRandom` из сида недели (сид новый на каждом старте недели).
- Механики не меняют стадию игры; логические шаги — синхронные методы, ожидание — `async UniTask`,
  анимации ждутся через `await PlayAsync()`. Новые механики передают данные возвращаемыми значениями.

**Сейчас в коде (этапы 0–1 сделаны, 2026-12-06):** `CoffeeGameFlow` проходит забег (`RunScripts`:
`RunMechanic`, `RunState`/`PlaceState`/`DayState`, `RunSaveStore`, сид недели) на станциях
(`StationScripts`). Игрок кликает гостя (заказ, `ClickOrderStation`) и инструменты стойки (`ClickCounterInput`;
шаги в любом порядке, подача последней); клики — `PointerScripts` (`PointerMechanic`, `ClickTarget` на
коллайдере). Экран — `CounterScripts` (`CounterViewMechanic`: фон помещения, гость, подсветка станций, талон,
чек, HUD) в `GameScene`, собранной `Tools/SceneBuilder`. Данные забега —
`Assets/Descriptions/Run/RunDescription.asset` (20 помещений, 5 напитков, полосы хайпа, очередь, 8 типов
гостей; числа — черновик по отчёту симулятора). Этап 2 (v0): каждый ход очередь ждёт и уходит, приходят
новые по полосе хайпа (`QueueScripts`, `HypeScripts`); игрок выбирает любого гостя в очереди; подача
сравнивает качество с ожиданием (`ServeMechanic`: чаевые, множитель хайпа). Настоящие мини-игры: «Пролить» (`StationScripts/ExtractScripts`), «Смолоть» (`GrindScripts`: помол ручкой-крутилкой мышью,
хранится в `PlaceState`, доза удержанием) и «Спрессовать» (`TampScripts`: нажатие по пузырьку уровня, давление
удержанием), «Молоко паром» (`SteamScripts`: питчер за мышью по вертикали, пар удержанием), «Латте-арт» (`LatteArtScripts`:
выбор узора, ведение мышью по точкам; или «Без узора» — простой налив по шкале; шаг обязательный, необязательных шагов нет), «Взять кофе» и «Взять молоко» (`PantryScripts`: банки и пакеты — drag & drop мышью в любой момент, `PointerScripts/DragMechanic`; банка задаёт цель помола `DrinkValues.GrindTarget`), «Подача» (`ServeScripts`: блюдце на поднос, чашка на блюдце, ложечка и комплимент, блюдце — гостю); мини-игры открываются на весь экран: камера наезжает на станцию, зал затемняется (`FocusScripts/FocusMechanic`, кадры станций — в билдере сцены); рожок и темпер — по одному на стойке (`PortafilterScripts/EspressoTools*`): рожок, положенный на кофемолку / коврик / кофемашину, запускает «Смолоть» / «Спрессовать» / «Пролить» (`CarryRules`, клик по ним не работает), снятый рожок заканчивает шаг, крупный план держится, пока он в руке; темпер ставят на рожок (`TampBasket`); между напитками рожок пустой в группе; чашка — одна (`EspressoTools`, `Kind == Cup`): с подогревателя на крышке машины под группу (`ControlId.ExtractCup`) в проливе, потом на латте-арт / подачу — это запускает шаг (подача кликом только для воды); виды чашек по напиткам — `Tools/Data/cups.cs`; питчер — один (`Kind == Pitcher`): стоит слева от крана, пакет молока льётся в него, питчер на станцию пара запускает «Молоко паром», в латте-арте его ставят на чашку (`ControlId.LattePitcher`); капучино и макиато — шаг «Влить молоко» (`PourMilkScripts`, та же станция и панель, что латте-арт: чашка на станцию латте-арта, питчер на чашку, удержание до зелёной зоны, `CarryRules.StepFor` с напитком; данные — `Tools/Data/pour_milk.cs`); точности помола и темперовки через `DrinkInProgress.Values` сужают окно пролива; заглушек станций не осталось; шаги ждут предпосылок (`StationRules.Prerequisites`);
варка джема удалена. Запасы помещения (`PlaceState.Stock`, `PantryStock`): банки, пакеты и комплименты в порциях,
расход при засыпке / наливе / комплименте, пустой предмет не берётся; станция «Вода» (`WaterScripts`) — вместо
заказа в любой момент до подачи, гость с водой всегда разочарован (2026-12-07; данные — `Tools/Data/stock_and_water.cs`).
Вечер (`ShopScripts`, 2026-12-07): после смены без выкупа и не в последний день — отчёт дня и магазин ингредиентов
(полка основы — кофе и молоко каждый вечер сколько угодно, `ShopLot.Shelf`; плюс 6 товаров из сида недели; покупка тратит кошелёк выкупа; данные — `Tools/Data/shop.cs`). Постоянные гости
(`RegularsScripts`, 2026-12-08): бланки карт и места в картотеке — в магазине, карта выдаётся довольному незнакомцу
после подачи (панель), постоянный приходит почти каждый день с заказом с карты, штампы → уровень (черты 2–3 —
черновик, `Tools/Data/regulars.cs`), штампы остаются на карте между неделями; довольного постоянного можно пригласить на завтра (та же панель, стадия `Invite`, 2 за смену; приглашённый может прийти дважды — второй визит ждёт, пока первый уйдёт со стойки, `DayState.AtCounter`, сбрасывает `QueueMechanic.LeaveCounter`). Мусорка, отказ, добавки (2026-12-09): рожок / чашку / питчер бросают в мусорку на стойке (`TrashScripts`, шаги `TrashGrounds / TrashCup / TrashMilk`, `StationResult.Discard` снимает шаги — напиток помнит результат каждого), «Отказать гостю» под талоном (`RefuseScripts`, стадия `Refused`, хайп `HypeSettings.Refused`), гость просит добавку по шансу типа (`AdditiveScripts`, `Guest.Additive`), её кладут на блюдце в подаче, запас — `PantryStock.Additives`, данные — `Tools/Data/additives.cs`. Оборудование (2026-12-09, `EquipmentScripts`): кофемолка, кофемашина, темпер, питчер трёх уровней в вечернем магазине (`ShopLotKind.Equipment`), стоят в `PlaceState.Equipment` до конца недели; `EquipmentMechanic.AddTo` добавляет строки предмета к результату его шага (`CoffeeGameFlow.ServeGuest` и `BalanceSim.Shift`), HUD — шестая строка со звёздами; облегчает мини-игру своей станции (`EquipmentDescription.Ease` → `*Mechanic.Eased`, станции берут облегчённые настройки в начале шага, их же получает экран); в магазине при наведении разворачивается тултип товара (`ShopTooltip`, `ShopViewMechanic.Tick` в покадровом списке раннера); данные — `Tools/Data/equipment.cs`; отчёт симулятора сравнивает Greedy с оборудованием и без. Экраны забега (2026-12-10, `RunScreenScripts`): после выкупа — «выкуплена, выберите на карте следующую» (кнопка «К карте»), после 5 дней без выкупа — «неделя не удалась, не хватило X» («Ещё раз»), после последнего выкупа — победа («В меню»: главное меню, новый забег); тексты — `RunScreenMechanic` (чистые, с тестами), панель — `RunScreenView` в `GameScene`, поток ждёт кнопку (`CoffeeGameFlow.ShowRunScreen`). Кривая сложности (2026-12-11, `DifficultyScripts`, `Docs/Difficulty.md`): общая кривая по кофейням 0…1 + своя кривая у рычага поверх общей, значение рычага = Lerp(Легко, Трудно, уровень); рычаги v1 — выкуп, поток гостей, терпение, ожидание, окна мини-игр, вес проф. оборудования в магазине; `RunMechanic.StartWeek` кладёт значения кофейни в `PlaceState.Difficulty` (`DifficultyMechanic.For`), их берут очередь, станции (`WindowEase` к облегчению оборудования), магазин (`ShopMechanic.Weight`) и симулятор; данные — `Tools/Data/difficulty.cs`. Рецепты по кофейням (2026-12-14, `RecipeScripts`, `Docs/Progression.md`): меню — каталог, забег начинается со стартовых (`DrinkRecipe.Starter`), фирменный рецепт кофейни (`PlaceInfo.Recipe`) открывается в `RunMechanic.StartWeek` и остаётся до конца забега (`RunState.Recipes`), гости и карты постоянных заказывают только открытые, фирменный в своей кофейне — чаще; `RunState.Format` — старое сохранение начинает новый забег; данные — `Tools/Data/recipes.cs` (потом `cups.cs` и `pour_milk.cs`). «Добавить в чашку» (2026-12-14, `AddToCupScripts`): чашку с эспрессо — на место латте-арта (`CarryRules.LatteSpotStep`: сначала этот шаг, потом молоко), ингредиент рецепта (`DrinkRecipe.Ingredient` → `RunDescription.AddToCup.Items`) — перетащить на чашку (`DragItemKind.CupIngredient`, `ControlId.LattePitcher`), порция удержанием в зелёную зону (панель общая с латте-артом), порция из `PantryStock.CupIngredients`; рецепты шага — фирменные у 8 кофеен (гляссе — Пляж, мокко — Сдоба, кон панна — Кулисы…), в крупном плане видны только ингредиенты открытых рецептов (`AddToCupMechanic.Shown`); лот ингредиента продаётся, пока его рецепт открыт (`ShopMechanic.OnSale`); данные — `Tools/Data/add_to_cup.cs` (затем `recipes.cs`, `cups.cs`, пересборка сцены). Карта города (2026-12-15, `MapScripts`,
`Docs/Progression.md` этап 2): после выкупа — экран карты (`MapViewMechanic`, `CoffeeGameFlow.ChooseNextPlace`), игрок кликает
одну из дорог вперёд (`IMapInput`); карта — из сида забега (`RunState.Seed`, `MapMechanic.Generate`): «Первая чашка» →
шаги по 1–3 кофейни одного акта (`PlaceInfo.Act`, акты и кофейни внутри акта — в порядке города) → финал: выбор из трёх последних кофеен акта IV (`MapMechanic.Final`), путь
10–12 (`RunDescription.Map`); `RunState.Map` / `Path` / `BoughtOut`, `RunMechanic.EndDay` считает выкуп, `Choose` —
следующую кофейню; сложность — по-прежнему по кофейне; симулятор ходит случайной дорогой; данные — `Tools/Data/map.cs`.

Editor-тулы (`Assets/Tools`): `SceneBuilder` (сцена стойки), `DataValidator` (меню `SibJam26/Validate Data`,
блокирует Play Mode при ошибках данных), `BalanceSimulator` (боты Fifo/Fast/Greedy без сцены, отчёт
`Docs/Balance/BalanceReport.md`, меню `SibJam26/Balance Simulator/Run Report`), `StateDebugger` (окно
`SibJam26/State Debugger`: стадия, хайп, очередь, ходы, кошелёк, сид, сложность кофейни), `DifficultyCurve` (окно
`SibJam26/Difficulty Curve`: общая кривая и рычаги с своими кривыми, график уровней, таблица по кофейням, быстрый
прогон бота Fifo — «дней до выкупа» поверх кривой, подгонка выкупа «впритык» под бота), `DependencyGraph` (окно
`SibJam26/Dependency Graph/Open`: члены `GameContext`, станции и статические механики — зависимости конструктора,
вызовы чистой логики, методы потока и раннера, подключение в сцене, «ни с чем не связаны»; меню
`.../Write Architecture.md` пишет `Docs/Architecture.md`, тест `ArchitectureDoc_IsCurrent` падает, если файл устарел:
**после правки `GameContext`, потока или контейнеров сцены — перегенерировать**), `PlaytestHand` (приёмка Play Mode жестами игрока: `Hand.Run(сценарий)` шагает по кадру и действует только через
`PointerMechanic.Inject*`, мини-игры доигрывает по шкалам экрана; сценарии задачи 20 плана аудита и запуск с защитой
сохранения игрока — `Assets/Tools/PlaytestHand/Scenarios~/README.md`). Тесты тула — в
`Assets/Tools/<Tool>/Tests` со своей сборкой; прогон — по сборкам: `SibJam26.Tests.EditMode`,
`SibJam26.DataValidator.Tests`, `SibJam26.BalanceSimulator.Tests`, `SibJam26.DependencyGraph.Tests`, `SibJam26.DifficultyCurve.Tests`. Смена симулятора `BalanceSim.Shift`
повторяет `CoffeeGameFlow.Shift`/`ServeGuest`, `BalanceSim.Evening` — `CoffeeGameFlow.Evening`: правишь одно — правь другое.

Анимации: своя библиотека `TweenScripts/*`, `UniTaskAnimationLazyObject.PlayAsync()` (`Play()` — обёртка
с `Forget()`).

## Найденные баги (история, подтверждены 2026-12-05)

Источник пунктов `Docs/AuditChecklist.md`. Код многих из них удаляется вместе с колодой; классы багов остаются.

| # | Где | Суть | Класс для аудита |
|---|---|---|---|
| 1 | `LevelCompleteMechanic.cs` | **Исправлен.** `IsLevelCompleted` не сбрасывался → после первой победы проиграть было нельзя | Сброс состояния |
| 2 | `LevelHandlerMechanic.cs` | **Исправлен.** Сравнение с `Count` вместо `Count - 1` → IndexOutOfRange, конец игры недостижим | Граничные условия |
| 3 | бывш. `GameSystemsHandler.UpdateSystems` | **Исправлен.** Исключения глотались; теперь `GameCrashHandler` (fail-fast), `async void` убраны | Проглоченные исключения |
| 4 | бывш. `CoffeeDescription.GetRandomElementDescription` | **Закрыт** Data Validator: пустой список → исключение; рантайм не трогали, пустые списки `RunDescription` ловит валидатор | Пустые коллекции (данные) |
| 5 | Набор в руку + `ApproveRecipeMechanic` | **Исправлен.** Дубли сверх количества, счётчик в минусе | Инварианты данных |
| 6 | `ElementsRedrawMechanic` | **Исправлен.** «Заменить» без выбора оставляло флаг, замена срабатывала позже | Залипшие флаги ввода |
| 7 | `UniTaskAnimationLazyObject` + вызовы | **Исправлен.** Подписка на завершение после `Forget()`, вечное ожидание при отмене; событие удалено | Порядок подписки / async |
| 8 | `LoadGameComponent`, `ElementsStaticInventory` | **Исправлен** (инвентарь в памяти). Решение устарело: по новому дизайну забег сохраняется на старте недели | Персистентность |
| 9 | `ElementSelectionMechanic` + `FillRecipeMechanic` | **Исправлен.** Клик мимо повторял прошлое действие | Устаревшие данные между кадрами |
| 10 | `CompleteBoilingMechanic` | **Исправлен.** Нажатие вне варки залипало и завершало следующую варку | Залипшие флаги ввода |

## Правила работы с кодом

- Unity Editor запускает только владелец. Изменения проверяются компиляцией и EditMode-тестами через
  Unity CLI в открытом редакторе (`unity recompile`, `unity command test run --mode editor`,
  `unity command console get`); смоук — `unity command editor.playmode start` + лог `[Flow]`.
  Без открытого редактора — только компиляция: `dotnet build SibJam26.slnx` SDK из комплекта Unity
  (`<Unity 7000.0.0a23>/Editor/Data/DotNetSdk/dotnet.exe`, `DOTNET_ROOT` туда же; `global.json` требует 10.0.303),
  ~4 мин; тесты и перегенерация `Architecture.md` — только в редакторе.
- **Сцены собирает Claude** через editor-скрипты, запускаемые CLI (`script eval`), а не правкой YAML
  вручную; скрипты сборки лежат в репозитории. Владельцу — саммари: что собрано, где, чем заглушено.
- **Арт — параллельно.** Нет ассета — заглушка в префабе (примитив или UI-прямоугольник с подписью),
  запись в `Docs/MissingAssets.md`; пришёл ассет — подмена в префабе без правки кода.
- Ограничение CLI: `runtime simulate_pointer` не доходит до игрового опроса `Mouse.current`; кнопки с
  `OnMouse*` нажимаются. Смоук: «Новая игра» кликом, дальше клики по стойке подаются через `script eval`
  (контекст — приватное поле `_context` у `LoadGameComponent`): `ctx.PointerMechanic.InjectClick(ClickTarget)`
  — клик виден на следующем кадре; `ctx.PointerMechanic.InjectViewport(new Vector2(x, y) / null)` — позиция мыши в долях экрана; `ctx.PointerMechanic.InjectHold(true/false/null)` — зажатая кнопка для мини-игр (null — снова мышь; задержка CLI ~1 с, точное попадание в зону проверяют тесты); кнопки мини-игр — `ClickTarget` с `Kind == Control` и `ControlId` (`GrindDial` — ручка: `InjectClick` по ней + `InjectHold(true)`, затем `InjectViewport` по кругу вокруг `ctx.GrindView.Container.Dial`; `GrindButton` — помол); рожок и темпер — `DragItem` с `Kind == Portafilter` / `Tamper`: `InjectViewport` над предметом → `InjectHold(true)` → `InjectViewport` над `ClickTarget` станции (`Station == Grind / Tamp / Extract`) или слота `ControlId.TampBasket` (темпер) → `InjectHold(false)`; после помола и темперовки рожок снимают так же — захват заканчивает шаг; перетаскивание предмета — `InjectViewport` над банкой / пакетом → `InjectHold(true)` → `InjectViewport` над кофемолкой / паром → `InjectHold(false)`; `ctx.EnableAutoPlay()` — стойка играет сама (`AutoCounterInput`) до выкупа, тратит запас и наливает воду, когда кофе или молоко кончились, вечером закупается ботом (`AutoShopInput`, `ShopMechanic.BotChoice`); экраны забега — `ClickTarget` с `ControlId.RunScreenOk` на `ctx.RunScreenView.Container` (автоигра проходит их сразу); карта города — `ClickTarget` с `ControlId.MapNode` и `Index` — узел (`ctx.MapView.Container.Nodes`, дороги — `MapMechanic.Next(ctx.RunMechanic.Run)`; автоигра выбирает сама, чтобы увидеть карту, после `EnableAutoPlay` верни `new ClickMapInput(ctx.Pointer, ctx.Clock)` в `<MapInput>k__BackingField`; быстрый выкуп — `ctx.RunMechanic.Place.Wallet = 999999`); магазин вечером — `ClickTarget` с `ControlId.ShopLot0..5` (случайные товары), `ShopShelf0..7` (полка основы: кофе и молоко, сколько угодно) / `ShopClose` на панели `ctx.ShopView.Container`; оборудование ставится сразу `EquipmentMechanic.Install(ctx.Run.Equipment, ctx.RunMechanic.Place, index)`; тултип магазина — `InjectViewport` над слотом лота; чтобы чек автоигры оставался на экране, после `EnableAutoPlay` верни прежний `ctx.OrderStation` в `<OrderStation>k__BackingField`; мусорка — `InjectViewport` над рожком / чашкой / питчером → `InjectHold(true)` → `InjectViewport` над `ClickTarget` с `Station == Trash` → `InjectHold(false)`; отказ — `InjectClick` по `ClickTarget` с `Station == Refuse`; долив американо — чашку (`Kind == Cup`) на `ClickTarget` с `Station == Water` (клик по графину — аварийная вода); обучающая смена — меню `SibJam26/Playtest/Tutorial Shift` и новый забег; «Добавить в чашку» — чашку (`Kind == Cup`) на `ClickTarget` с `Station == LatteArt`, затем `DragItem` с `Kind == CupIngredient` (`ctx.LatteArtView.Container.Ingredients`) на `ControlId.LattePitcher`, потом `InjectHold(true/false)` — порция; добавки — `DragItem` с `Kind == Additive` в `ctx.ServeView.Container.Additives`, на поднос (`ControlId.ServeTray`) после чашки; панель карты гостя — `ControlId.CardYes` / `CardNo` на `ctx.CardView.Container` (автоигра выдаёт все карты, всегда повышает уровень и берёт постоянных из очереди первыми; чтобы увидеть панель, после `EnableAutoPlay` верни `ClickCardInput` в `<CardInput>k__BackingField` и дай `Run.BlankCards = 1`); картотека — `ctx.RunMechanic.Run.Cards` / `BlankCards`; запас читается и правится через `ctx.RunMechanic.Place.Stock`.
  Состояние и экран (`ctx.CounterView.Container`) читаются тем же `script eval`, лог `[Flow]` проверяется по
  стадиям. После прогона удалить тестовое сохранение (`Application.persistentDataPath/run.json`), иначе игра
  продолжит тестовый забег.
- Сцена стойки собирается `Assets/Tools/SceneBuilder/Editor/CounterSceneBuilder.Build()` (меню
  `SibJam26/Build Counter Scene`), сборка идемпотентна: правки раскладки — в билдере, затем пересборка.
  Play Mode стартует с открытой в редакторе сцены: для смоука должна быть открыта `StartScene` (если скрипт
  открывал `GameScene` — вернуть `StartScene`). Камеру создаёт игра: в режиме редактора `capture game_view` чёрный.
- Не менять `.meta` файлы и GUID. Новые скрипты — без .meta (Unity создаст сам).
- Каждый фикс бага — отдельный коммит + EditMode-тест, воспроизводящий баг, + пункт в чек-листе аудита.
- Editor-тулы — в `Assets/Tools/<ToolName>/` с собственным `.asmdef` (Editor-only платформа),
  без ссылок из рантайм-сборок. Потом выносим в `Packages/`.
- Стиль: нейминг `*Component` (данные) / `*Mechanic` (логика), станции `*Station`, namespace по папке.
  Новых `*System` не создаём — весь проход игры только в `CoffeeGameFlow`.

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
- Фикс бага чинит логику, а не прячет симптом проверкой.

## Дорожная карта

Этапы, тулы по ходу и открытые вопросы — `Docs/DevelopmentPlan.md`. Коротко:
0. Основа (удалить колоду, слои состояния, сид недели, сохранение, `IStation`) →
1. проход на заглушках со сценой стойки → 2. ядро-модель (очередь, хайп) + Balance Simulator,
Data Validator, State Machine Debugger → 3. настоящие мини-игры станций по одной с ручным тестом →
4. гости, экономика, 20 помещений → 5. глубина и плейтест.

## Открытые вопросы

- Вывод денег из РФ (Asset Store, Steam) — проверить до вложений в товарный вид тулов.
- Какие рутины пайплайна на основной работе раздражают больше всего → приоритет тулов.
