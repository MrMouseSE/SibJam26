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

Проверять на листе: фон ровный пурпурный (бледно-розовый не вырезается), нет нарисованных полос стойки
и белых промежутков между ячейками, нет читаемого текста на газетах и бейджах.
