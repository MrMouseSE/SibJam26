# Архитектура: граф зависимостей

> Сгенерировано из кода: меню `SibJam26/Dependency Graph/Write Architecture.md` или кнопка в окне
> `SibJam26/Dependency Graph`. Руками не править: тест `ArchitectureDoc_IsCurrent` падает, если файл устарел.

## Как найти что угодно

| Вопрос | Где смотреть |
|---|---|
| **Где** живёт X | `GameContext`: каждый член — поле, зависимости — параметры конструктора (таблица ниже) |
| **Когда** работает X | `CoffeeGameFlow` — весь проход игры сверху вниз; `LoadGameComponent.Update` — покадровый список (колонка «Где работает») |
| **Что** делает X | `XMechanic` рядом с `XComponent` (данные) и `XContainer` (ссылки сцены, колонка «Сцена») |

## Граф логики

Стрелка `A --> B`: A получает B в конструктор. Пунктир `A -.-> B`: A вызывает чистую логику B.
Данные, состояние и часы — только в таблице; автоигра и заглушки — в колонке «Реализации».

```mermaid
flowchart LR
  subgraph Input["Ввод"]
    CardInput["CardInput: ICardInput"]
    Counter["Counter: ICounterInput"]
    MapInput["MapInput: IMapInput"]
    OrderStation["OrderStation: IOrderStation"]
    RunScreenInput["RunScreenInput: IRunScreenInput"]
    ShopInput["ShopInput: IShopInput"]
  end
  subgraph Station["Станции"]
    AddHotWaterStation["AddHotWaterStation"]
    AddToCupStation["AddToCupStation"]
    ExtractStation["ExtractStation"]
    GrindStation["GrindStation"]
    LatteArtStation["LatteArtStation"]
    PourMilkStation["PourMilkStation"]
    RefuseStation["RefuseStation"]
    ServeStation["ServeStation"]
    Stations["Stations: Dictionary#lt;StationId, IStation#gt;"]
    SteamStation["SteamStation"]
    TakeCoffeeStation["TakeCoffeeStation"]
    TakeMilkStation["TakeMilkStation"]
    TampStation["TampStation"]
    TrashStation["TrashStation"]
    WaterStation["WaterStation"]
  end
  subgraph View["Экраны"]
    CardViewMechanic["CardViewMechanic"]
    CounterViewMechanic["CounterViewMechanic"]
    ExtractViewMechanic["ExtractViewMechanic"]
    GrindViewMechanic["GrindViewMechanic"]
    LatteArtViewMechanic["LatteArtViewMechanic"]
    MapViewMechanic["MapViewMechanic"]
    PantryViewMechanic["PantryViewMechanic"]
    RunScreenViewMechanic["RunScreenViewMechanic"]
    ServeViewMechanic["ServeViewMechanic"]
    ShopViewMechanic["ShopViewMechanic"]
    SteamViewMechanic["SteamViewMechanic"]
    TampViewMechanic["TampViewMechanic"]
  end
  subgraph Mechanic["Механики"]
    CameraMechanic["CameraMechanic: GameCameraMechanic"]
    CounterSoundMechanic["CounterSoundMechanic"]
    DragMechanic["DragMechanic"]
    EspressoToolsMechanic["EspressoToolsMechanic"]
    ExitGameMechanic["ExitGameMechanic"]
    FocusMechanic["FocusMechanic"]
    Hype["Hype: HypeMechanic"]
    Notes["Notes: FlowNotes"]
    PointerMechanic["PointerMechanic"]
    Queue["Queue: QueueMechanic"]
    RunMechanic["RunMechanic"]
    Serving["Serving: ServeMechanic"]
    StartGameMechanic["StartGameMechanic"]
  end
  subgraph Static["Чистая логика"]
    AddHotWaterMechanic["AddHotWaterMechanic"]
    AddToCupMechanic["AddToCupMechanic"]
    AdditiveMechanic["AdditiveMechanic"]
    DifficultyMechanic["DifficultyMechanic"]
    EquipmentMechanic["EquipmentMechanic"]
    ExtractMechanic["ExtractMechanic"]
    GrindMechanic["GrindMechanic"]
    LatteArtMechanic["LatteArtMechanic"]
    MapMechanic["MapMechanic"]
    PantryMechanic["PantryMechanic"]
    PortafilterMechanic["PortafilterMechanic"]
    PourMilkMechanic["PourMilkMechanic"]
    PresentationMechanic["PresentationMechanic"]
    RecipeMechanic["RecipeMechanic"]
    RegularsMechanic["RegularsMechanic"]
    RunScreenMechanic["RunScreenMechanic"]
    ShopMechanic["ShopMechanic"]
    SteamMechanic["SteamMechanic"]
    TampMechanic["TampMechanic"]
    TrashMechanic["TrashMechanic"]
    TutorialMechanic["TutorialMechanic"]
    WaterMechanic["WaterMechanic"]
  end
  Counter --> DragMechanic
  Counter --> Stations
  Counter --> FocusMechanic
  Counter --> CounterViewMechanic
  MapInput -.-> MapMechanic
  ShopInput -.-> ShopMechanic
  AddHotWaterStation --> DragMechanic
  AddHotWaterStation --> CounterSoundMechanic
  AddHotWaterStation -.-> AddHotWaterMechanic
  AddToCupStation --> DragMechanic
  AddToCupStation --> LatteArtViewMechanic
  AddToCupStation --> FocusMechanic
  AddToCupStation -.-> PantryMechanic
  AddToCupStation -.-> AddToCupMechanic
  AddToCupStation -.-> PortafilterMechanic
  ExtractStation --> DragMechanic
  ExtractStation --> ExtractViewMechanic
  ExtractStation --> FocusMechanic
  ExtractStation --> CounterSoundMechanic
  ExtractStation -.-> ExtractMechanic
  ExtractStation -.-> PortafilterMechanic
  GrindStation --> DragMechanic
  GrindStation --> GrindViewMechanic
  GrindStation --> FocusMechanic
  GrindStation --> CounterSoundMechanic
  GrindStation -.-> GrindMechanic
  LatteArtStation --> DragMechanic
  LatteArtStation --> LatteArtViewMechanic
  LatteArtStation --> FocusMechanic
  LatteArtStation -.-> PortafilterMechanic
  LatteArtStation -.-> PourMilkMechanic
  LatteArtStation -.-> LatteArtMechanic
  PourMilkStation --> DragMechanic
  PourMilkStation --> LatteArtViewMechanic
  PourMilkStation --> FocusMechanic
  PourMilkStation -.-> PortafilterMechanic
  PourMilkStation -.-> PourMilkMechanic
  RefuseStation --> FocusMechanic
  ServeStation --> DragMechanic
  ServeStation --> ServeViewMechanic
  ServeStation --> FocusMechanic
  ServeStation -.-> AdditiveMechanic
  ServeStation -.-> PresentationMechanic
  ServeStation -.-> PantryMechanic
  Stations --> AddHotWaterStation
  Stations --> AddToCupStation
  Stations --> ExtractStation
  Stations --> GrindStation
  Stations --> LatteArtStation
  Stations --> PourMilkStation
  Stations --> RefuseStation
  Stations --> ServeStation
  Stations --> SteamStation
  Stations --> TakeCoffeeStation
  Stations --> TakeMilkStation
  Stations --> TampStation
  Stations --> TrashStation
  Stations --> WaterStation
  SteamStation --> SteamViewMechanic
  SteamStation --> DragMechanic
  SteamStation --> FocusMechanic
  SteamStation -.-> SteamMechanic
  TakeCoffeeStation --> DragMechanic
  TakeCoffeeStation --> PantryViewMechanic
  TakeCoffeeStation -.-> PantryMechanic
  TakeMilkStation --> DragMechanic
  TakeMilkStation --> PantryViewMechanic
  TakeMilkStation --> CounterSoundMechanic
  TakeMilkStation -.-> PantryMechanic
  TampStation --> DragMechanic
  TampStation --> TampViewMechanic
  TampStation --> FocusMechanic
  TampStation -.-> TampMechanic
  TampStation -.-> PortafilterMechanic
  TrashStation --> DragMechanic
  TrashStation --> EspressoToolsMechanic
  TrashStation --> FocusMechanic
  TrashStation -.-> TrashMechanic
  WaterStation -.-> WaterMechanic
  CardViewMechanic -.-> RegularsMechanic
  CounterViewMechanic -.-> RegularsMechanic
  CounterViewMechanic -.-> EquipmentMechanic
  CounterViewMechanic -.-> AdditiveMechanic
  CounterViewMechanic -.-> PantryMechanic
  ExtractViewMechanic -.-> ExtractMechanic
  GrindViewMechanic -.-> GrindMechanic
  MapViewMechanic -.-> MapMechanic
  PantryViewMechanic -.-> PantryMechanic
  ShopViewMechanic --> PointerMechanic
  ShopViewMechanic -.-> ShopMechanic
  EspressoToolsMechanic --> DragMechanic
  Queue --> Hype
  Queue -.-> RegularsMechanic
  Queue -.-> TutorialMechanic
  Queue -.-> DifficultyMechanic
  Queue -.-> AdditiveMechanic
  Queue -.-> PantryMechanic
  RunMechanic -.-> MapMechanic
  RunMechanic -.-> RecipeMechanic
  RunMechanic -.-> DifficultyMechanic
  RunMechanic -.-> PantryMechanic
  Serving --> Hype
  Serving -.-> RegularsMechanic
  Serving -.-> PantryMechanic
  MapMechanic -.-> DifficultyMechanic
  RegularsMechanic -.-> RecipeMechanic
  ShopMechanic -.-> RegularsMechanic
  ShopMechanic -.-> EquipmentMechanic
  TutorialMechanic -.-> PantryMechanic
```

## Все узлы

| Узел | Вид | Зависит от | От него зависят | Вызывает | Данные | Реализации | Где работает | Сцена |
|---|---|---|---|---|---|---|---|---|
| `Run: RunDescription` | Данные |  | `ShopInput`, `AddToCupStation`, `CardViewMechanic`, `CounterViewMechanic`, `MapViewMechanic`, `ShopViewMechanic`, `Queue`, `RunMechanic`, `Serving` |  |  |  | `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.Evening`, `CoffeeGameFlow.Shift`, `CoffeeGameFlow.NoteStock`, `CoffeeGameFlow.ServeGuest`, `CoffeeGameFlow.LessonGoal`, `CoffeeGameFlow.Invite`, `CoffeeGameFlow.OfferCard`, `CoffeeGameFlow.CardFull` |  |
| `Camera: GameCameraComponent` | Состояние |  | `GrindViewMechanic`, `LatteArtViewMechanic`, `CameraMechanic`, `DragMechanic`, `FocusMechanic`, `PointerMechanic`, `StartGameMechanic` |  | `CameraContainer` |  | `LoadGameComponent.Update`, `LoadGameComponent.SetMenuSceneActive` |  |
| `CardView: CardViewComponent` | Состояние |  | `CardViewMechanic` |  |  |  |  |  |
| `CounterSound: CounterSoundComponent` | Состояние |  | `CounterSoundMechanic` |  |  |  |  |  |
| `CounterView: CounterViewComponent` | Состояние |  | `CounterViewMechanic` |  |  |  |  |  |
| `Drag: DragComponent` | Состояние |  | `DragMechanic` |  |  |  | `LoadGameComponent.Update` |  |
| `EspressoTools: EspressoToolsComponent` | Состояние |  | `EspressoToolsMechanic` |  |  |  |  |  |
| `ExitGame: ExitGameComponent` | Состояние |  | `ExitGameMechanic` |  |  |  | `LoadGameComponent.Update` |  |
| `ExtractView: ExtractViewComponent` | Состояние |  | `ExtractViewMechanic` |  |  |  |  |  |
| `Focus: FocusComponent` | Состояние |  | `FocusMechanic` |  |  |  |  |  |
| `GrindView: GrindViewComponent` | Состояние |  | `GrindViewMechanic` |  |  |  |  |  |
| `LatteArtView: LatteArtViewComponent` | Состояние |  | `LatteArtViewMechanic` |  |  |  |  |  |
| `MapView: MapViewComponent` | Состояние |  | `MapViewMechanic` |  |  |  |  |  |
| `PantryView: PantryViewComponent` | Состояние |  | `PantryViewMechanic` |  |  |  |  |  |
| `Pointer: PointerComponent` | Состояние |  | `CardInput`, `Counter`, `MapInput`, `OrderStation`, `RunScreenInput`, `ShopInput`, `AddToCupStation`, `ExtractStation`, `GrindStation`, `LatteArtStation`, `PourMilkStation`, `SteamStation`, `TampStation`, `DragMechanic`, `PointerMechanic` |  |  |  |  |  |
| `RunScreenView: RunScreenViewComponent` | Состояние |  | `RunScreenViewMechanic` |  |  |  |  |  |
| `ServeView: ServeViewComponent` | Состояние |  | `ServeViewMechanic` |  |  |  |  |  |
| `ShopView: ShopViewComponent` | Состояние |  | `ShopViewMechanic` |  |  |  |  |  |
| `StartGame: StartGameComponent` | Состояние |  | `StartGameMechanic` |  |  |  |  |  |
| `SteamView: SteamViewComponent` | Состояние |  | `SteamViewMechanic` |  |  |  |  |  |
| `TampView: TampViewComponent` | Состояние |  | `TampViewMechanic` |  |  |  |  |  |
| `ActionClock` | Инфраструктура |  |  |  |  |  | `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.Shift`, `CoffeeGameFlow.PassTicks`, `CoffeeGameFlow.ShowHud`, `CoffeeGameFlow.ServeGuest`, `CoffeeGameFlow.LessonGoal`, `CoffeeGameFlow.Invite` |  |
| `Clock: FrameClock` | Инфраструктура |  | `CardInput`, `Counter`, `MapInput`, `OrderStation`, `RunScreenInput`, `ShopInput`, `AddHotWaterStation`, `AddToCupStation`, `ExtractStation`, `GrindStation`, `LatteArtStation`, `PourMilkStation`, `RefuseStation`, `ServeStation`, `SteamStation`, `TakeCoffeeStation`, `TakeMilkStation`, `TampStation`, `TrashStation`, `WaterStation`, `ServeViewMechanic`, `FocusMechanic`, `StartGameMechanic` |  |  |  | `CoffeeGameFlow.IdleTick`, `LoadGameComponent.Update` |  |
| `CardInput: ICardInput` | Ввод | `Pointer`, `Clock` |  |  |  | `AutoCardInput (автоигра)`, `ClickCardInput` | `CoffeeGameFlow.LessonGoal`, `CoffeeGameFlow.Invite`, `CoffeeGameFlow.OfferCard`, `CoffeeGameFlow.CardFull` |  |
| `Counter: ICounterInput` | Ввод | `Pointer`, `Clock`, `DragMechanic`, `Stations`, `FocusMechanic`, `CounterViewMechanic` |  |  | `PantryStock`, `AddToCupSettings` | `AutoCounterInput (автоигра)`, `ClickCounterInput` | `CoffeeGameFlow.ServeGuest` |  |
| `MapInput: IMapInput` | Ввод | `Pointer`, `Clock` |  | `MapMechanic` |  | `AutoMapInput (автоигра)`, `ClickMapInput` | `CoffeeGameFlow.ChooseNextPlace` |  |
| `OrderStation: IOrderStation` | Ввод | `Pointer`, `Clock` |  |  |  | `ClickOrderStation`, `StubOrderStation (автоигра)` | `CoffeeGameFlow.ServeGuest` |  |
| `RunScreenInput: IRunScreenInput` | Ввод | `Pointer`, `Clock` |  |  |  | `AutoRunScreenInput (автоигра)`, `ClickRunScreenInput` | `CoffeeGameFlow.ShowRunScreen` |  |
| `ShopInput: IShopInput` | Ввод | `Pointer`, `Clock`, `Run` |  | `ShopMechanic` |  | `AutoShopInput (автоигра)`, `ClickShopInput` | `CoffeeGameFlow.Evening` |  |
| `AddHotWaterStation` | Станции | `Clock`, `DragMechanic`, `CounterSoundMechanic` | `Stations` | `AddHotWaterMechanic` |  |  |  |  |
| `AddToCupStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `Run`, `LatteArtViewMechanic`, `FocusMechanic` | `Stations` | `PantryMechanic`, `AddToCupMechanic`, `PortafilterMechanic` | `RunState`, `PlaceState` |  |  |  |
| `ExtractStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `ExtractViewMechanic`, `FocusMechanic`, `CounterSoundMechanic` | `Stations` | `ExtractMechanic`, `PortafilterMechanic` | `ExtractSettings`, `IRandom` |  |  |  |
| `GrindStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `GrindViewMechanic`, `FocusMechanic`, `CounterSoundMechanic` | `Stations` | `GrindMechanic` | `GrindSettings`, `PlaceState` |  |  |  |
| `LatteArtStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `LatteArtViewMechanic`, `FocusMechanic` | `Stations` | `PortafilterMechanic`, `PourMilkMechanic`, `LatteArtMechanic` | `LatteArtSettings`, `PourMilkSettings` |  |  |  |
| `PourMilkStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `LatteArtViewMechanic`, `FocusMechanic` | `Stations` | `PortafilterMechanic`, `PourMilkMechanic` | `PourMilkSettings` |  |  |  |
| `RefuseStation` | Станции | `Clock`, `FocusMechanic` | `Stations` |  |  |  |  |  |
| `ServeStation` | Станции | `Clock`, `DragMechanic`, `ServeViewMechanic`, `FocusMechanic` | `Stations` | `AdditiveMechanic`, `PresentationMechanic`, `PantryMechanic` | `PlaceState`, `ServeSettings`, `AdditiveSettings` |  |  |  |
| `Stations: Dictionary<StationId, IStation>` | Станции | `AddHotWaterStation`, `AddToCupStation`, `ExtractStation`, `GrindStation`, `LatteArtStation`, `PourMilkStation`, `RefuseStation`, `ServeStation`, `SteamStation`, `TakeCoffeeStation`, `TakeMilkStation`, `TampStation`, `TrashStation`, `WaterStation` | `Counter` |  |  | `AutoAddToCupStation (автоигра)`, `AutoPantryStation (автоигра)`, `AutoServeStation (автоигра)`, `StubStation (автоигра)` |  |  |
| `SteamStation` | Станции | `Pointer`, `Clock`, `SteamViewMechanic`, `DragMechanic`, `FocusMechanic` | `Stations` | `SteamMechanic` | `SteamSettings`, `IRandom` |  |  |  |
| `TakeCoffeeStation` | Станции | `Clock`, `DragMechanic`, `PantryViewMechanic` | `Stations` | `PantryMechanic` | `PantrySettings`, `PlaceState` |  |  |  |
| `TakeMilkStation` | Станции | `Clock`, `DragMechanic`, `PantryViewMechanic`, `CounterSoundMechanic` | `Stations` | `PantryMechanic` | `PantrySettings`, `PlaceState` |  |  |  |
| `TampStation` | Станции | `Pointer`, `DragMechanic`, `Clock`, `TampViewMechanic`, `FocusMechanic` | `Stations` | `TampMechanic`, `PortafilterMechanic` | `TampSettings`, `IRandom` |  |  |  |
| `TrashStation` | Станции | `Clock`, `DragMechanic`, `EspressoToolsMechanic`, `FocusMechanic` | `Stations` | `TrashMechanic` |  |  |  |  |
| `WaterStation` | Станции | `Clock` | `Stations` | `WaterMechanic` | `DrinkRecipe` |  |  |  |
| `CardViewMechanic` | Экраны | `CardView`, `Run` |  | `RegularsMechanic` |  |  | `CoffeeGameFlow.LessonGoal`, `CoffeeGameFlow.Invite`, `CoffeeGameFlow.OfferCard`, `CoffeeGameFlow.CardFull` | `GameScene: SetContainer(CardView)` |
| `CounterViewMechanic` | Экраны | `CounterView`, `Run` | `Counter` | `RegularsMechanic`, `EquipmentMechanic`, `AdditiveMechanic`, `PantryMechanic` |  |  | `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.Shift`, `CoffeeGameFlow.PassTicks`, `CoffeeGameFlow.ShowHud`, `CoffeeGameFlow.ServeGuest` | `GameScene: SetContainer(CounterView)` |
| `ExtractViewMechanic` | Экраны | `ExtractView` | `ExtractStation` | `ExtractMechanic` |  |  |  | `GameScene: SetContainer(ExtractView)` |
| `GrindViewMechanic` | Экраны | `GrindView`, `Camera` | `GrindStation` | `GrindMechanic` |  |  |  | `GameScene: SetContainer(GrindView)` |
| `LatteArtViewMechanic` | Экраны | `LatteArtView`, `Camera` | `AddToCupStation`, `LatteArtStation`, `PourMilkStation` |  |  |  |  | `GameScene: SetContainer(LatteArtView)` |
| `MapViewMechanic` | Экраны | `MapView`, `Run` |  | `MapMechanic` |  |  | `CoffeeGameFlow.ChooseNextPlace` | `GameScene: SetContainer(MapView)` |
| `PantryViewMechanic` | Экраны | `PantryView` | `TakeCoffeeStation`, `TakeMilkStation` | `PantryMechanic` |  |  | `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.Evening`, `CoffeeGameFlow.ServeGuest` | `GameScene: SetContainer(PantryView)` |
| `RunScreenViewMechanic` | Экраны | `RunScreenView` |  |  |  |  | `CoffeeGameFlow.ShowRunScreen` | `GameScene: SetContainer(RunScreenView)` |
| `ServeViewMechanic` | Экраны | `ServeView`, `Clock` | `ServeStation` |  |  |  |  | `GameScene: SetContainer(ServeView)` |
| `ShopViewMechanic` | Экраны | `ShopView`, `Run`, `PointerMechanic` |  | `ShopMechanic` |  |  | `CoffeeGameFlow.Evening`, `LoadGameComponent.Update` | `GameScene: SetContainer(ShopView)` |
| `SteamViewMechanic` | Экраны | `SteamView` | `SteamStation` |  |  |  |  | `GameScene: SetContainer(SteamView)` |
| `TampViewMechanic` | Экраны | `TampView` | `TampStation` |  |  |  |  | `GameScene: SetContainer(TampView)` |
| `CameraMechanic: GameCameraMechanic` | Механики | `Camera` |  |  |  |  | `LoadGameComponent.Update` |  |
| `CounterSoundMechanic` | Механики | `CounterSound` | `AddHotWaterStation`, `ExtractStation`, `GrindStation`, `TakeMilkStation` |  |  |  |  | `GameScene: SetContainer(CounterSound)` |
| `DragMechanic` | Механики | `Drag`, `Pointer`, `Camera` | `Counter`, `AddHotWaterStation`, `AddToCupStation`, `ExtractStation`, `GrindStation`, `LatteArtStation`, `PourMilkStation`, `ServeStation`, `SteamStation`, `TakeCoffeeStation`, `TakeMilkStation`, `TampStation`, `TrashStation`, `EspressoToolsMechanic` |  |  |  | `CoffeeGameFlow.ServeGuest`, `LoadGameComponent.Update` | `GameScene: Register(PantryView.Items)`, `GameScene: Register(context.ServeViewMechanic.Items)`, `GameScene: Register(context.LatteArtViewMechanic.Items)`, `GameScene: Register(new[] { EspressoTools.Portafilter, EspressoTools.Tamper, EspressoTools.Pitcher })` |
| `EspressoToolsMechanic` | Механики | `EspressoTools`, `DragMechanic` | `TrashStation` |  |  |  | `CoffeeGameFlow.ServeGuest` | `GameScene: SetContainer(EspressoTools)` |
| `ExitGameMechanic` | Механики | `ExitGame` |  |  |  |  | `LoadGameComponent.Update` | `MainMenuScene: SetButtonContainer(ExitButtonContainer)` |
| `FocusMechanic` | Механики | `Focus`, `Camera`, `Clock` | `Counter`, `AddToCupStation`, `ExtractStation`, `GrindStation`, `LatteArtStation`, `PourMilkStation`, `RefuseStation`, `ServeStation`, `SteamStation`, `TampStation`, `TrashStation` |  |  |  | `LoadGameComponent.Update` | `GameScene: SetContainer(Focus)` |
| `Hype: HypeMechanic` | Механики |  | `Queue`, `Serving` |  | `HypeSettings` |  | `CoffeeGameFlow.ShowHud` |  |
| `Notes: FlowNotes` | Механики |  |  |  | `Action<String>` |  | `CoffeeGameFlow.NoteStock`, `CoffeeGameFlow.ServeGuest`, `LoadGameComponent.Update` |  |
| `PointerMechanic` | Механики | `Pointer`, `Camera` | `ShopViewMechanic` |  |  |  | `LoadGameComponent.Update` |  |
| `Queue: QueueMechanic` | Механики | `Run`, `Hype` |  | `RegularsMechanic`, `TutorialMechanic`, `DifficultyMechanic`, `AdditiveMechanic`, `PantryMechanic` | `RunState` |  | `CoffeeGameFlow.Shift`, `CoffeeGameFlow.PassTicks`, `CoffeeGameFlow.ServeGuest` |  |
| `RunMechanic` | Механики | `Run` |  | `MapMechanic`, `RecipeMechanic`, `DifficultyMechanic`, `PantryMechanic` | `RunSaveStore`, `ISeedSource` |  | `CoffeeGameFlow.Run`, `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.ChooseNextPlace`, `CoffeeGameFlow.Evening`, `CoffeeGameFlow.Shift`, `CoffeeGameFlow.PassTicks`, `CoffeeGameFlow.ShowHud`, `CoffeeGameFlow.NoteStock`, `CoffeeGameFlow.ServeGuest`, `CoffeeGameFlow.LessonGoal`, `CoffeeGameFlow.Invite`, `CoffeeGameFlow.OfferCard`, `CoffeeGameFlow.CardFull`, `LoadGameComponent.Bootstrap` |  |
| `Serving: ServeMechanic` | Механики | `Run`, `Hype` |  | `RegularsMechanic`, `PantryMechanic` |  |  | `CoffeeGameFlow.ServeGuest` |  |
| `StartGameMechanic` | Механики | `StartGame`, `Camera`, `Clock` |  |  |  |  | `CoffeeGameFlow.Run` | `MainMenuScene: SetButtonContainer(StartButtonContainer)` |
| `AddHotWaterMechanic` | Чистая логика |  | `AddHotWaterStation` |  |  |  |  |  |
| `AddToCupMechanic` | Чистая логика |  | `AddToCupStation` |  |  |  |  |  |
| `AdditiveMechanic` | Чистая логика |  | `ServeStation`, `CounterViewMechanic`, `Queue` |  |  |  |  |  |
| `DifficultyMechanic` | Чистая логика |  | `Queue`, `RunMechanic`, `MapMechanic` |  |  |  |  |  |
| `EquipmentMechanic` | Чистая логика |  | `CounterViewMechanic`, `ShopMechanic` |  |  |  | `CoffeeGameFlow.ServeGuest` |  |
| `ExtractMechanic` | Чистая логика |  | `ExtractStation`, `ExtractViewMechanic` |  |  |  |  |  |
| `GrindMechanic` | Чистая логика |  | `GrindStation`, `GrindViewMechanic` |  |  |  |  |  |
| `LatteArtMechanic` | Чистая логика |  | `LatteArtStation` |  |  |  |  |  |
| `MapMechanic` | Чистая логика |  | `MapInput`, `MapViewMechanic`, `RunMechanic` | `DifficultyMechanic` |  |  |  |  |
| `PantryMechanic` | Чистая логика |  | `AddToCupStation`, `ServeStation`, `TakeCoffeeStation`, `TakeMilkStation`, `CounterViewMechanic`, `PantryViewMechanic`, `Queue`, `RunMechanic`, `Serving`, `TutorialMechanic` |  |  |  | `CoffeeGameFlow.NoteStock` |  |
| `PortafilterMechanic` | Чистая логика |  | `AddToCupStation`, `ExtractStation`, `LatteArtStation`, `PourMilkStation`, `TampStation` |  |  |  |  |  |
| `PourMilkMechanic` | Чистая логика |  | `LatteArtStation`, `PourMilkStation` |  |  |  |  |  |
| `PresentationMechanic` | Чистая логика |  | `ServeStation` |  |  |  |  |  |
| `RecipeMechanic` | Чистая логика |  | `RunMechanic`, `RegularsMechanic` |  |  |  |  |  |
| `RegularsMechanic` | Чистая логика |  | `CardViewMechanic`, `CounterViewMechanic`, `Queue`, `Serving`, `ShopMechanic` | `RecipeMechanic` |  |  | `CoffeeGameFlow.ServeGuest`, `CoffeeGameFlow.Invite`, `CoffeeGameFlow.OfferCard`, `CoffeeGameFlow.CardFull` |  |
| `RunScreenMechanic` | Чистая логика |  |  |  |  |  | `CoffeeGameFlow.PlayRun` |  |
| `ShopMechanic` | Чистая логика |  | `ShopInput`, `ShopViewMechanic` | `RegularsMechanic`, `EquipmentMechanic` |  |  | `CoffeeGameFlow.PlayRun`, `CoffeeGameFlow.Evening` |  |
| `SteamMechanic` | Чистая логика |  | `SteamStation` |  |  |  |  |  |
| `TampMechanic` | Чистая логика |  | `TampStation` |  |  |  |  |  |
| `TrashMechanic` | Чистая логика |  | `TrashStation` |  |  |  |  |  |
| `TutorialMechanic` | Чистая логика |  | `Queue` | `PantryMechanic` |  |  | `CoffeeGameFlow.ServeGuest`, `CoffeeGameFlow.LessonGoal` |  |
| `WaterMechanic` | Чистая логика |  | `WaterStation` |  |  |  |  |  |

## Ни с чем не связаны

Узлы без зависимых, без вызова из потока и раннера и без подключения в сцене — кандидаты на удаление
или на проверку, что их используют иначе (рефлексия, тесты, editor-тулы).

Нет.
