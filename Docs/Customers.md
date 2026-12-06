# Посетители (очередь у стойки)

Спрайты клиентов, которые стоят в очереди за стойкой и заказывают кофе. Фигуры по пояс на прозрачном фоне:
срез по поясу прячет стойка. Лежат в `Assets/Content/Textures/Sprites/Customers/`.

| № | Спрайт | Архетип | № | Спрайт | Архетип |
|---|---|---|---|---|---|
| 01 | `Customer01_Grandma` | Пенсионер | 09 | `Customer09_GourmetMan` | Гурман |
| 02 | `Customer02_Grandpa` | Пенсионер | 10 | `Customer10_GourmetWoman` | Гурман |
| 03 | `Customer03_ChatterboxWoman` | Болтун | 11 | `Customer11_GossipWoman` | Сплетница |
| 04 | `Customer04_ChatterboxMan` | Болтун | 12 | `Customer12_GossipMan` | Сплетница |
| 05 | `Customer05_OfficeWoman` | Офисный | 13 | `Customer13_BloggerWoman` | Блогер |
| 06 | `Customer06_OfficeMan` | Офисный | 14 | `Customer14_BloggerMan` | Блогер |
| 07 | `Customer07_StudentBoy` | Студент | 15 | `Customer15_FriendMan` | Друг детства |
| 08 | `Customer08_StudentGirl` | Студент | 16 | `Customer16_FriendWoman` | Друг детства |

### Эмоции: гнев и радость

У каждого из 16 посетителей основного варианта есть ещё два спрайта — реакция на поданный заказ:
`Customers/Emotions/<имя>_Angry` (плохой заказ: хмурится, возмущается, жест в характере — палец, руки в боки,
дизлайк) и `<имя>_Happy` (хороший заказ: улыбка, большой палец, аплодисменты). Человек, одежда, масштаб и линия
пояса те же, что у нейтрального спрайта, поэтому эмоция подменяет спрайт на месте без сдвига. Нормали лежат в
`Customers/Emotions/Normals/`.

Получены правкой основного листа (тот же лист как `--ref`, меняются только лицо и жест):
промпты `customers_emotion_angry.md` и `customers_emotion_happy.md`, модель Pro, 4K. У Flash на этих правках
пятна пурпура на фигурах и потерянные детали (очки, телефон). Дальше нарезка и нормали как у основного листа:
```powershell
uv run --quiet --with pillow --with numpy --with scipy python -I Tools/ImageGen/compose/slice_sheet.py <лист_гнева.jpg> Assets/Content/Textures/Sprites/Customers/Emotions --peel-white 12 --names Grandma_Angry,Grandpa_Angry,...,FriendWoman_Angry
```
```powershell
uv run --quiet --with pillow --with numpy --with scipy python -I Tools/ImageGen/compose/normals.py Assets/Content/Textures/Sprites/Customers/Emotions Assets/Content/Textures/Sprites/Customers/Emotions/Normals
```
Для альтернативного варианта эмоций пока нет: сделаем, если выберем его.

### Альтернативный вариант (грубее) — не финализирован

`Customers/Alternative/Customer01_Grandma_Alt` … `Customer16_FriendWoman_Alt` — те же 16 архетипов в более
грубой манере: почти карандашный незамкнутый контур, акварель пятнами, местами не докрашено. Оставлен для
сравнения, выбор между основным и альтернативным — позже. Известное: в тёмных залах фигуры выглядят слишком
светлыми, по краю местами тонкая розовая кайма от фона, на газете сплетника проступает надпись.

Получен так: промпт `customers_sheet_03_rougher.md` (Flash, 4K, те же задники как образец) рисует на бежевой
бумаге — фон заменён правкой `customers_sheet_03_fix_magenta.md` с листом как `--ref` (рисунок не меняется),
дальше та же нарезка с `--names <Имя>_Alt,...`.

## Правила постановки в сцену

- Масштаб у всех одинаковый: размеры персонажей относительно друг друга берутся с листа как есть.
- Глубина — только через перспективу: посетитель на глубине `s` (1 = у стойки) уменьшается в `s` раз
  и смещается к линии горизонта зала: `y = H + (y_у_стойки − H) · s`. Горизонт залов 1–4 ≈ 550 px из 1536.
- Очередь — не ровная линия: каждый следующий чуть глубже и сбоку, соседи перекрываются на 15–25 % ширины.
- Пивот спрайта — низ по центру (линия пояса).

Макет постановки: `Tools/ImageGen/compose/compose_queue.py` (таблица `CAFES`).

## Как получен лист

1. Промпт `Tools/ImageGen/prompts/customers_sheet_02_rough.md`, Flash, 4K, 1:1, в качестве образца стиля —
   задники `Level01_FirstCup` и `Level04_Orangery`:
   ```powershell
   uv run --quiet python -I Tools/ImageGen/imagegen.py "@Tools/ImageGen/prompts/customers_sheet_02_rough.md" --model flash -n 2 --ref Assets/Content/Textures/Sprites/Levels/Level01_FirstCup.jpg --ref Assets/Content/Textures/Sprites/Levels/Level04_Orangery.jpg --aspect 1:1 --size 4K --out Tools/ImageGen/out/customers_rough2/fresh_flash
   ```
   Стиль задников: тонкие линии сепией (не чёрные), неровные акварельные размывки, штриховка. Первый лист
   (`customers_sheet_01.md`) получился слишком ровным и контрастным; перерисовка готового листа по образцу
   (`customers_sheet_01_restyle.md`) почти ничего не меняет — нужен новый лист.
2. Нарезка: пурпурный фон → прозрачность, линии сетки срезаются отступом, белая «наклеечная» обводка вокруг
   фигур снимается `--peel-white`:
   ```powershell
   uv run --quiet --with pillow --with numpy --with scipy python -I Tools/ImageGen/compose/slice_sheet.py <лист.jpg> Assets/Content/Textures/Sprites/Customers --peel-white 12 --names Grandma,Grandpa,ChatterboxWoman,ChatterboxMan,OfficeWoman,OfficeMan,StudentBoy,StudentGirl,GourmetMan,GourmetWoman,GossipWoman,GossipMan,BloggerWoman,BloggerMan,FriendMan,FriendWoman
   ```
3. Импорт в открытом редакторе: `unity command script eval --file Tools/ImageGen/unity/import_customers.cs --result-only`.

## Нормали и реакция на свет

Чтобы посетители реагировали на источники света (и одни и те же спрайты выглядели по-разному в приходе,
покупке и айдле под разными лампами), у каждого спрайта есть карта нормалей:
`Customers/Normals/<имя>_Normal.png` и `Customers/Alternative/Normals/<имя>_Normal.png`. Формат — tangent space,
OpenGL (зелёный = вверх), как ждёт Unity для Normal map.

Рисунок плоский, поэтому высота строится из формы (`Tools/ImageGen/compose/normals.py`):
- **тело** — силуэт «надувается» подушкой: свет обтекает фигуру; срез по поясу не скругляется (тело идёт ниже);
- **части** — области между линиями туши надуваются отдельно и слабо: лицо, руки, рукава читаются как объёмы;
- **деталь** — немного фактуры мазков (темнее = глубже).

Веса подобраны мягкие под акварель (`BODY_W, PARTS_W, DETAIL_W = 1.0, 0.22, 2.0`); если поднять части и деталь,
получается рельеф «как резьба» — для этого стиля не подходит.

```powershell
uv run --quiet --with pillow --with numpy --with scipy python -I Tools/ImageGen/compose/normals.py Assets/Content/Textures/Sprites/Customers Assets/Content/Textures/Sprites/Customers/Normals
```

**Симуляция:** `Tools/ImageGen/compose/light_demo.py out.html` собирает одну HTML-страницу (WebGL): очередь
приходит и стоит в айдле, лампа следует за мышью, подвесная лампа качается и мерцает, свет из окна; кафе 1 и 3,
основной и альтернативный вариант, режим «карта нормалей» и «свет без нормалей» для сравнения. Страницу больше
~5 МБ открывать через локальный сервер (`python -m http.server`).

**В Unity:** `import_customers.cs` импортирует нормали как Normal map и вешает их на свой спрайт вторичной
текстурой `_NormalMap`. Проект остаётся на 3D Universal Renderer (`Assets/Settings/PC_Renderer.asset`, решено
2026-12-06): 2D-свет (`Light2D`) не используем, для спрайтов посетителей пишем свой шейдер, который читает
`_NormalMap` и освещается обычными источниками света URP (ещё не сделан).

Проверять на листе: фон ровный пурпурный (бледно-розовый не вырезается), нет нарисованных полос стойки
и белых промежутков между ячейками, нет читаемого текста на газетах и бейджах.
