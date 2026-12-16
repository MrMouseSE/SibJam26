# Balance report

Runs per bot: 100, start seed: 1. Stub quality 3, bot spread 0,12, dose spread 2,5 g, tilt spread 0,5, temp spread 5 °C, foam spread 0,12, latte coverage spread 0,3, latte distance spread 0,12, 40 ticks per shift, 5 days per week.
Bots choose by what the player sees in the line (GuestInfo: patience, expectation, a regular's order; a stranger's order is hidden — Fast and Greedy then take the least patient). GreedyOracle sees the hidden orders: the old Greedy, for comparison only.

## Bot: Fifo

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,59 | 0 | 0,06 | 497,8 | 99 | 26 | 0,0 | 5,4 | 1,7 | 113,1 | 23 | 2 | 95 | 0,9 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,60 | 0 | 0,02 | 570,0 | 99 | 32 | 0,0 | 5,7 | 1,2 | 124,0 | 22 | 22 | 94 | 1,0 | 73 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,82 | 0 | 0,08 | 564,3 | 100 | 40 | 0,0 | 5,1 | 3,0 | 123,8 | 22 | 28 | 91 | 0,7 | 73 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,48 | 0 | 0,00 | 621,8 | 100 | 43 | 0,0 | 5,1 | 2,4 | 139,8 | 22 | 44 | 88 | 0,8 | 75 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,88 | 0 | 0,08 | 533,1 | 100 | 45 | 0,0 | 5,1 | 3,0 | 108,9 | 20 | 40 | 89 | 0,3 | 81 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,26 | 0 | 0,00 | 663,1 | 100 | 49 | 0,0 | 5,0 | 2,8 | 154,8 | 23 | 52 | 83 | 0,5 | 52 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,83 | 0 | 0,04 | 549,5 | 99 | 45 | 0,0 | 5,4 | 2,1 | 102,8 | 19 | 43 | 87 | 0,3 | 71 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,52 | 0 | 0,03 | 646,8 | 100 | 48 | 0,0 | 5,2 | 2,2 | 139,5 | 22 | 53 | 84 | 0,5 | 50 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,52 | 0 | 0,05 | 660,1 | 100 | 50 | 0,0 | 5,0 | 2,8 | 138,9 | 21 | 55 | 79 | 0,4 | 59 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,55 | 0 | 0,03 | 664,0 | 100 | 49 | 0,0 | 5,3 | 2,2 | 134,5 | 20 | 56 | 83 | 0,3 | 57 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,63 | 0 | 0,06 | 657,6 | 100 | 53 | 0,0 | 5,0 | 2,9 | 147,8 | 22 | 63 | 76 | 0,4 | 39 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,66 | 0 | 0,07 | 638,3 | 100 | 54 | 0,0 | 5,1 | 2,7 | 134,3 | 21 | 62 | 78 | 0,3 | 56 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,40 | 0 | 0,00 | 692,7 | 100 | 52 | 0,0 | 5,2 | 2,4 | 143,1 | 21 | 61 | 75 | 0,3 | 50 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,57 | 0 | 0,00 | 677,6 | 100 | 53 | 0,0 | 5,2 | 2,3 | 143,0 | 21 | 62 | 75 | 0,3 | 34 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,54 | 0 | 0,02 | 666,6 | 99 | 54 | 0,0 | 5,0 | 2,6 | 133,5 | 20 | 64 | 75 | 0,2 | 48 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,66 | 0 | 0,02 | 630,2 | 100 | 55 | 0,0 | 5,0 | 2,8 | 118,9 | 19 | 66 | 73 | 0,1 | 47 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,69 | 0 | 0,07 | 634,6 | 100 | 54 | 0,0 | 5,1 | 2,3 | 128,3 | 20 | 65 | 74 | 0,2 | 45 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,64 | 0 | 0,03 | 635,6 | 100 | 56 | 0,0 | 5,1 | 2,1 | 125,3 | 20 | 65 | 70 | 0,2 | 36 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,74 | 0 | 0,06 | 637,9 | 100 | 57 | 0,0 | 5,0 | 2,5 | 131,2 | 21 | 67 | 69 | 0,3 | 57 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,58 | 0 | 0,09 | 637,1 | 99 | 56 | 0,0 | 4,9 | 2,7 | 129,7 | 20 | 67 | 68 | 0,3 | 39 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 49,1, avg income/day 617,0, runs stuck 0%, progression: income/day in the final cafe 1,28× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 57% of level 1 cards, L2→L3 63,6% of level 2 cards, visits served 78%, invitations 1,6/day.
Regulars at the end of the run: avg 4,7 cards, by level L1 0,6 / L2 0,5 / L3 3,6.
Additives: asked with 27% of drinks served, missing (none left) 0,0% of those.
Equipment: 1,9 pieces bought per week, 4,6% of the income, its plus 2,8 per drink served.

Summary of 100 runs: days played 51,4 per run (counted, buyout weeks only: 49,1); runs stopped by the retry limit 0%. Income per played day by run: mean 620,0, median 618,4, p10 574,3, p90 664,3. Served 26485: satisfied 99,6%, defects served (a player would redo them) 0; left 24764 of 51249 guests (48,3%), sent home at closing time 14393. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 804 (L1 observations 760), of cards given that week 0; undone by failed weeks: 30 level-ups, 1 of 469 cards given. Top hype stretches: 919, ticks median 3, p90 10, max 29.

Ticks per hype band: Норма 170697, Хайп 19541, Ажиотаж 4148, Антихайп 11054

## Bot: Fast

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,56 | 0 | 0,07 | 506,1 | 98 | 26 | 0,0 | 5,4 | 1,8 | 117,1 | 23 | 4 | 99 | 1,0 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,56 | 0 | 0,00 | 564,5 | 99 | 33 | 0,0 | 5,7 | 1,2 | 122,5 | 22 | 24 | 94 | 0,9 | 61 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,84 | 0 | 0,00 | 549,9 | 100 | 38 | 0,0 | 5,1 | 3,0 | 116,9 | 21 | 29 | 93 | 0,6 | 83 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,42 | 0 | 0,00 | 629,5 | 100 | 44 | 0,0 | 5,2 | 2,4 | 141,6 | 23 | 46 | 87 | 0,7 | 69 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,82 | 0 | 0,12 | 542,0 | 99 | 43 | 0,0 | 5,1 | 3,1 | 110,8 | 20 | 40 | 91 | 0,3 | 85 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,49 | 0 | 0,00 | 642,4 | 100 | 50 | 0,0 | 5,0 | 2,8 | 150,4 | 23 | 54 | 83 | 0,5 | 46 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,83 | 0 | 0,11 | 551,6 | 99 | 43 | 0,0 | 5,4 | 2,2 | 110,6 | 20 | 45 | 89 | 0,3 | 58 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,69 | 0 | 0,01 | 606,5 | 99 | 48 | 0,0 | 5,2 | 2,0 | 126,6 | 21 | 55 | 82 | 0,3 | 60 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,64 | 0 | 0,07 | 617,5 | 100 | 51 | 0,0 | 5,0 | 2,8 | 122,0 | 20 | 57 | 81 | 0,3 | 51 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,66 | 0 | 0,06 | 627,8 | 99 | 48 | 0,0 | 5,3 | 2,2 | 129,4 | 21 | 54 | 83 | 0,3 | 50 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,69 | 0 | 0,02 | 643,2 | 100 | 52 | 0,0 | 5,0 | 2,8 | 134,2 | 21 | 60 | 76 | 0,3 | 48 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,75 | 0 | 0,14 | 605,7 | 100 | 51 | 0,0 | 5,1 | 2,7 | 122,0 | 20 | 59 | 80 | 0,3 | 52 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,55 | 0 | 0,00 | 682,0 | 100 | 51 | 0,0 | 5,2 | 2,2 | 148,7 | 22 | 61 | 79 | 0,5 | 48 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,67 | 0 | 0,02 | 657,2 | 100 | 53 | 0,0 | 5,2 | 2,2 | 136,1 | 21 | 59 | 77 | 0,4 | 41 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,68 | 0 | 0,02 | 645,1 | 100 | 54 | 0,0 | 5,1 | 2,4 | 133,9 | 21 | 64 | 73 | 0,2 | 36 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,81 | 0 | 0,02 | 610,1 | 100 | 54 | 0,0 | 5,1 | 2,6 | 114,4 | 19 | 65 | 76 | 0,1 | 42 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,68 | 0 | 0,05 | 646,2 | 100 | 55 | 0,0 | 5,2 | 2,2 | 133,1 | 21 | 64 | 74 | 0,2 | 48 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,64 | 0 | 0,03 | 656,6 | 100 | 57 | 0,0 | 5,2 | 1,9 | 140,5 | 21 | 66 | 70 | 0,5 | 37 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,88 | 0 | 0,12 | 608,6 | 100 | 56 | 0,0 | 5,1 | 2,4 | 123,5 | 20 | 67 | 74 | 0,2 | 62 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,73 | 0 | 0,15 | 629,8 | 100 | 56 | 0,0 | 5,0 | 2,5 | 132,0 | 21 | 67 | 70 | 0,2 | 37 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 49,8, avg income/day 605,7, runs stuck 0%, progression: income/day in the final cafe 1,25× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 55% of level 1 cards, L2→L3 65,1% of level 2 cards, visits served 79%, invitations 1,6/day.
Regulars at the end of the run: avg 4,6 cards, by level L1 0,6 / L2 0,5 / L3 3,5.
Additives: asked with 27% of drinks served, missing (none left) 0,1% of those.
Equipment: 1,8 pieces bought per week, 4,4% of the income, its plus 2,5 per drink served.

Summary of 100 runs: days played 52,4 per run (counted, buyout weeks only: 49,8); runs stopped by the retry limit 0%. Income per played day by run: mean 610,1, median 613,9, p10 550,2, p90 666,4. Served 27140: satisfied 99,5%, defects served (a player would redo them) 0; left 25212 of 52352 guests (48,2%), sent home at closing time 15029. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 789 (L1 observations 741), of cards given that week 0; undone by failed weeks: 33 level-ups, 2 of 465 cards given. Top hype stretches: 1114, ticks median 4, p90 11, max 33.

Ticks per hype band: Норма 173963, Хайп 21238, Ажиотаж 5667, Антихайп 8652

## Bot: Greedy

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,57 | 0 | 0,07 | 507,0 | 100 | 26 | 0,0 | 5,4 | 1,8 | 116,4 | 23 | 4 | 98 | 1,1 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,56 | 0 | 0,00 | 567,7 | 100 | 32 | 0,0 | 5,7 | 1,2 | 123,8 | 22 | 22 | 94 | 1,0 | 64 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,80 | 0 | 0,00 | 573,4 | 100 | 38 | 0,0 | 5,1 | 2,9 | 129,6 | 23 | 29 | 91 | 0,8 | 73 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,34 | 0 | 0,00 | 650,5 | 100 | 43 | 0,0 | 5,2 | 2,4 | 149,4 | 23 | 47 | 86 | 0,7 | 61 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,74 | 0 | 0,04 | 543,9 | 100 | 45 | 0,0 | 5,1 | 3,0 | 110,5 | 20 | 42 | 89 | 0,3 | 72 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,32 | 0 | 0,00 | 656,2 | 100 | 51 | 0,0 | 4,9 | 3,0 | 155,3 | 24 | 55 | 81 | 0,5 | 50 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,83 | 0 | 0,02 | 576,4 | 100 | 44 | 0,0 | 5,4 | 2,3 | 113,3 | 20 | 46 | 89 | 0,3 | 73 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,58 | 0 | 0,00 | 635,9 | 100 | 49 | 0,0 | 5,2 | 2,1 | 134,6 | 21 | 57 | 81 | 0,3 | 56 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,54 | 0 | 0,02 | 654,7 | 100 | 51 | 0,0 | 4,9 | 2,8 | 139,9 | 21 | 57 | 76 | 0,4 | 49 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,51 | 0 | 0,02 | 660,9 | 100 | 49 | 0,0 | 5,3 | 2,1 | 134,0 | 20 | 55 | 79 | 0,3 | 54 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,52 | 0 | 0,04 | 670,4 | 100 | 52 | 0,0 | 5,0 | 2,8 | 141,8 | 21 | 63 | 76 | 0,4 | 44 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,75 | 0 | 0,07 | 629,5 | 100 | 52 | 0,0 | 5,1 | 2,8 | 129,4 | 21 | 58 | 77 | 0,2 | 52 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,50 | 0 | 0,05 | 663,2 | 100 | 53 | 0,0 | 5,1 | 2,4 | 129,6 | 20 | 63 | 73 | 0,2 | 51 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,54 | 0 | 0,04 | 680,0 | 100 | 53 | 0,0 | 5,2 | 2,2 | 145,8 | 21 | 61 | 74 | 0,4 | 40 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,56 | 0 | 0,00 | 668,7 | 100 | 54 | 0,0 | 5,0 | 2,6 | 138,7 | 21 | 64 | 71 | 0,2 | 42 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,81 | 0 | 0,09 | 629,5 | 100 | 55 | 0,0 | 4,9 | 2,8 | 129,6 | 21 | 65 | 72 | 0,3 | 31 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,64 | 0 | 0,04 | 645,0 | 100 | 55 | 0,0 | 5,1 | 2,3 | 134,3 | 21 | 65 | 71 | 0,2 | 50 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,39 | 0 | 0,00 | 666,0 | 100 | 57 | 0,0 | 5,2 | 2,1 | 132,0 | 20 | 66 | 67 | 0,2 | 38 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,65 | 0 | 0,12 | 624,7 | 100 | 56 | 0,0 | 4,9 | 2,6 | 126,1 | 20 | 62 | 69 | 0,2 | 44 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,70 | 0 | 0,06 | 633,9 | 100 | 56 | 0,0 | 4,9 | 2,7 | 126,3 | 20 | 65 | 66 | 0,3 | 37 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 48,9, avg income/day 620,9, runs stuck 0%, progression: income/day in the final cafe 1,26× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 54% of level 1 cards, L2→L3 61,3% of level 2 cards, visits served 76%, invitations 1,6/day.
Regulars at the end of the run: avg 4,7 cards, by level L1 0,6 / L2 0,6 / L3 3,5.
Additives: asked with 27% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,0 pieces bought per week, 4,8% of the income, its plus 2,8 per drink served.

Summary of 100 runs: days played 50,7 per run (counted, buyout weeks only: 48,9); runs stopped by the retry limit 0%. Income per played day by run: mean 624,6, median 621,7, p10 570,0, p90 684,6. Served 26030: satisfied 99,9%, defects served (a player would redo them) 0; left 24532 of 50562 guests (48,5%), sent home at closing time 14686. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 777 (L1 observations 784), of cards given that week 0; undone by failed weeks: 19 level-ups, 2 of 469 cards given. Top hype stretches: 996, ticks median 4, p90 11, max 33.

Ticks per hype band: Норма 166314, Хайп 19460, Ажиотаж 5089, Антихайп 11857

## Bot: GreedyOracle

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,52 | 0 | 0,08 | 511,2 | 100 | 27 | 0,0 | 5,4 | 1,8 | 118,2 | 23 | 4 | 99 | 1,1 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,38 | 0 | 0,00 | 588,8 | 100 | 35 | 0,0 | 5,8 | 1,0 | 134,5 | 23 | 28 | 93 | 1,0 | 68 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,76 | 0 | 0,00 | 566,3 | 100 | 40 | 0,0 | 5,0 | 3,3 | 122,5 | 22 | 28 | 90 | 0,5 | 70 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,30 | 0 | 0,00 | 658,9 | 100 | 46 | 0,0 | 5,0 | 2,8 | 153,3 | 23 | 48 | 86 | 0,8 | 61 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,80 | 0 | 0,14 | 536,9 | 100 | 44 | 0,0 | 5,0 | 3,3 | 114,8 | 21 | 41 | 89 | 0,3 | 78 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,34 | 0 | 0,00 | 663,9 | 100 | 50 | 0,0 | 4,9 | 2,9 | 158,4 | 24 | 54 | 81 | 0,5 | 52 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,81 | 0 | 0,13 | 560,3 | 100 | 46 | 0,0 | 5,3 | 2,5 | 114,0 | 20 | 45 | 87 | 0,3 | 57 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,60 | 0 | 0,04 | 626,4 | 100 | 50 | 0,0 | 5,1 | 2,4 | 129,8 | 21 | 55 | 81 | 0,4 | 58 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,48 | 0 | 0,04 | 667,8 | 100 | 53 | 0,0 | 4,8 | 3,1 | 144,2 | 22 | 58 | 76 | 0,4 | 50 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,63 | 0 | 0,03 | 648,1 | 100 | 50 | 0,0 | 5,2 | 2,3 | 131,2 | 20 | 57 | 78 | 0,3 | 47 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,58 | 0 | 0,04 | 659,3 | 100 | 53 | 0,0 | 4,9 | 3,0 | 137,8 | 21 | 62 | 74 | 0,3 | 50 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,64 | 0 | 0,07 | 638,9 | 100 | 53 | 0,0 | 5,0 | 2,9 | 135,2 | 21 | 62 | 76 | 0,3 | 49 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,45 | 0 | 0,00 | 675,1 | 100 | 53 | 0,0 | 5,0 | 2,4 | 138,1 | 20 | 64 | 76 | 0,2 | 40 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,50 | 0 | 0,00 | 693,7 | 100 | 54 | 0,0 | 5,1 | 2,4 | 152,4 | 22 | 63 | 75 | 0,4 | 42 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,59 | 0 | 0,02 | 658,8 | 100 | 56 | 0,0 | 4,8 | 2,9 | 143,6 | 22 | 65 | 70 | 0,3 | 19 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,77 | 0 | 0,17 | 610,6 | 100 | 56 | 0,0 | 5,0 | 2,8 | 121,5 | 20 | 66 | 70 | 0,3 | 57 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,63 | 0 | 0,06 | 639,8 | 100 | 56 | 0,0 | 5,0 | 2,4 | 127,9 | 20 | 66 | 69 | 0,2 | 39 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,58 | 0 | 0,00 | 672,4 | 100 | 58 | 0,0 | 5,0 | 2,5 | 136,8 | 20 | 69 | 68 | 0,2 | 50 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,53 | 0 | 0,03 | 651,6 | 100 | 58 | 0,0 | 4,8 | 2,8 | 129,8 | 20 | 68 | 68 | 0,1 | 38 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,67 | 0 | 0,03 | 652,3 | 100 | 58 | 0,0 | 4,9 | 2,8 | 139,2 | 21 | 65 | 65 | 0,3 | 45 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 48,8, avg income/day 620,9, runs stuck 0%, progression: income/day in the final cafe 1,29× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 53% of level 1 cards, L2→L3 61,9% of level 2 cards, visits served 76%, invitations 1,6/day.
Regulars at the end of the run: avg 4,8 cards, by level L1 0,6 / L2 0,6 / L3 3,6.
Additives: asked with 28% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,0 pieces bought per week, 4,8% of the income, its plus 3,0 per drink served.

Summary of 100 runs: days played 51,3 per run (counted, buyout weeks only: 48,8); runs stopped by the retry limit 0%. Income per played day by run: mean 625,2, median 625,4, p10 572,5, p90 685,1. Served 26043: satisfied 100,0%, defects served (a player would redo them) 0; left 25644 of 51687 guests (49,6%), sent home at closing time 13502. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 821 (L1 observations 819), of cards given that week 0; undone by failed weeks: 45 level-ups, 2 of 477 cards given. Top hype stretches: 629, ticks median 3, p90 9, max 24.

Ticks per hype band: Норма 172882, Хайп 14382, Ажиотаж 2515, Антихайп 15301

## Руки бота: контроль и новичок

Fifo, the same 100 seeds. Control: the dial on the target, the cup in the centre. Novice (an assumption, no playtest measurements yet): the dial off by up to 0,12, the cup up to 50 % of the reach.

**Control.** Summary of 100 runs: days played 51,4 per run (counted, buyout weeks only: 49,1); runs stopped by the retry limit 0%. Income per played day by run: mean 620,0, median 618,4, p10 574,3, p90 664,3. Served 26485: satisfied 99,6%, defects served (a player would redo them) 0; left 24764 of 51249 guests (48,3%), sent home at closing time 14393. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 804 (L1 observations 760), of cards given that week 0; undone by failed weeks: 30 level-ups, 1 of 469 cards given. Top hype stretches: 919, ticks median 3, p90 10, max 29.

**Novice.** Summary of 100 runs: days played 77,6 per run (counted, buyout weeks only: 50,9); runs stopped by the retry limit 5%. Income per played day by run: mean 533,1, median 528,3, p10 484,0, p90 587,3. Served 40088: satisfied 99,0%, defects served (a player would redo them) 0; left 31648 of 71736 guests (44,1%), sent home at closing time 20849. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 812 (L1 observations 637), of cards given that week 0; undone by failed weeks: 284 level-ups, 12 of 329 cards given. Top hype stretches: 1290, ticks median 3, p90 11, max 34.

## Рецепты: доход за ход

Fifo, control hands, drinks served as ordered. Ticks from taking the order to the serve. Supplies: a portion of coffee, milk and the cup ingredient at the cheapest shop price per portion.

| Recipe | served | income/drink | ticks/drink | supplies/drink | net/tick |
|---|---|---|---|---|---|
| Эспрессо | 3872 | 99,7 | 6,3 | 11,7 | 14,05 |
| Американо | 3807 | 65,4 | 7,3 | 11,7 | 7,38 |
| Макиато | 346 | 114,5 | 9,3 | 22,7 | 9,91 |
| Капучино | 3979 | 112,2 | 9,3 | 22,7 | 9,67 |
| Латте | 1670 | 147,7 | 9,3 | 22,7 | 13,48 |
| Ристретто | 1747 | 109,0 | 6,3 | 11,7 | 15,54 |
| Кортадо | 1428 | 125,5 | 9,3 | 22,7 | 11,11 |
| Лунго | 1157 | 87,6 | 6,3 | 11,7 | 12,09 |
| Доппио | 973 | 120,8 | 6,3 | 11,7 | 17,34 |
| Большой латте | 572 | 165,7 | 9,3 | 22,7 | 15,42 |
| Флэт уайт | 544 | 142,0 | 9,3 | 22,7 | 12,84 |
| Гляссе | 461 | 138,1 | 7,3 | 15,8 | 16,84 |
| Лавандовый латте | 1261 | 196,1 | 10,3 | 26,0 | 16,57 |
| Мокко | 1112 | 180,4 | 10,3 | 25,6 | 15,05 |
| Медовый латте | 938 | 194,1 | 10,3 | 26,4 | 16,33 |
| Пряный капучино | 287 | 167,8 | 10,3 | 25,2 | 13,87 |
| Кон панна | 512 | 131,6 | 7,3 | 15,4 | 15,94 |
| Эспрессо-тоник | 84 | 129,5 | 7,3 | 14,6 | 15,80 |
| Бамбл | 332 | 141,7 | 7,2 | 14,6 | 17,62 |
| Кофе жерновами | 1244 | 115,1 | 7,3 | 11,7 | 14,22 |
| Раф | 80 | 178,3 | 10,2 | 26,4 | 14,82 |
| Звёздный латте | 79 | 204,6 | 10,3 | 26,4 | 17,31 |

## Цели баланса

Greedy income/day 620,9 vs Fast 605,7 (neither should dominate).
Equipment pays back: Greedy runs 48,9 days with it, 50,3 without (income/day 624,6 vs 579,6).
L1→L2 within a week: Fifo 57%, Fast 55%, Greedy 54%, GreedyOracle 53% (goal 60–70%, allowed 50–80%).

- Fifo: progression 1,28× — income/day in the final cafe below 2× the first
- Fast: progression 1,25× — income/day in the final cafe below 2× the first
- Greedy: progression 1,26× — income/day in the final cafe below 2× the first
- GreedyOracle: progression 1,29× — income/day in the final cafe below 2× the first
