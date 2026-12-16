# Balance report

Runs per bot: 100, start seed: 1. Stub quality 3, bot spread 0,12, dose spread 2,5 g, tilt spread 0,5, temp spread 5 °C, foam spread 0,12, latte coverage spread 0,3, latte distance spread 0,12, 40 ticks per shift, 5 days per week.
Bots choose by what the player sees in the line (GuestInfo: patience, expectation, a regular's order; a stranger's order is hidden — Fast and Greedy then take the least patient). GreedyOracle sees the hidden orders: the old Greedy, for comparison only.

## Bot: Fifo

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,36 | 0 | 0,05 | 542,7 | 100 | 27 | 0,0 | 5,4 | 1,8 | 130,8 | 24 | 4 | 98 | 1,2 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,28 | 0 | 0,00 | 605,7 | 100 | 35 | 0,0 | 5,8 | 1,1 | 138,4 | 23 | 27 | 94 | 0,9 | 55 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,56 | 0 | 0,00 | 584,4 | 100 | 41 | 0,0 | 5,1 | 2,9 | 129,9 | 22 | 33 | 91 | 0,6 | 82 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,42 | 0 | 0,00 | 647,7 | 100 | 44 | 0,0 | 5,2 | 2,5 | 150,6 | 23 | 48 | 89 | 0,8 | 72 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,72 | 0 | 0,00 | 577,9 | 100 | 45 | 0,0 | 5,1 | 3,0 | 128,3 | 22 | 46 | 88 | 0,3 | 78 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,26 | 0 | 0,00 | 667,5 | 100 | 49 | 0,0 | 5,0 | 2,7 | 155,4 | 23 | 54 | 80 | 0,5 | 46 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,72 | 0 | 0,02 | 589,2 | 100 | 45 | 0,0 | 5,4 | 2,2 | 122,1 | 21 | 50 | 88 | 0,3 | 46 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,46 | 0 | 0,00 | 666,9 | 100 | 49 | 0,0 | 5,2 | 2,1 | 145,5 | 22 | 58 | 83 | 0,4 | 59 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,48 | 0 | 0,02 | 677,6 | 100 | 53 | 0,0 | 4,9 | 2,8 | 147,8 | 22 | 62 | 79 | 0,4 | 49 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,43 | 0 | 0,02 | 678,9 | 100 | 50 | 0,0 | 5,2 | 2,2 | 144,6 | 21 | 59 | 79 | 0,4 | 55 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,37 | 0 | 0,00 | 700,9 | 100 | 53 | 0,0 | 5,1 | 2,8 | 158,3 | 23 | 67 | 75 | 0,4 | 38 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,50 | 0 | 0,02 | 673,8 | 100 | 53 | 0,0 | 5,1 | 2,8 | 148,1 | 22 | 60 | 74 | 0,3 | 33 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,43 | 0 | 0,00 | 697,1 | 100 | 52 | 0,0 | 5,2 | 2,2 | 141,8 | 20 | 65 | 76 | 0,3 | 58 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,46 | 0 | 0,00 | 681,2 | 100 | 54 | 0,0 | 5,1 | 2,2 | 148,7 | 22 | 66 | 74 | 0,3 | 35 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,39 | 0 | 0,02 | 696,8 | 100 | 55 | 0,0 | 5,0 | 2,7 | 149,7 | 21 | 67 | 72 | 0,3 | 24 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,62 | 0 | 0,09 | 636,0 | 100 | 55 | 0,0 | 5,1 | 2,7 | 126,9 | 20 | 68 | 73 | 0,1 | 46 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,61 | 0 | 0,03 | 661,9 | 100 | 55 | 0,0 | 5,1 | 2,3 | 137,4 | 21 | 68 | 72 | 0,3 | 45 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,55 | 0 | 0,00 | 680,5 | 100 | 57 | 0,0 | 5,1 | 2,2 | 144,5 | 21 | 68 | 67 | 0,2 | 22 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,47 | 0 | 0,03 | 666,0 | 100 | 57 | 0,0 | 5,0 | 2,6 | 130,0 | 20 | 71 | 70 | 0,1 | 39 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,39 | 0 | 0,00 | 681,1 | 100 | 57 | 0,0 | 5,0 | 2,5 | 128,1 | 19 | 68 | 68 | 0,2 | 25 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 47,7, avg income/day 644,7, runs stuck 0%, progression: income/day in the final cafe 1,25× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 52% of level 1 cards, L2→L3 64,1% of level 2 cards, visits served 77%, invitations 1,7/day.
Regulars at the end of the run: avg 5,0 cards, by level L1 0,7 / L2 0,5 / L3 3,8.
Additives: asked with 27% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,2 pieces bought per week, 5,4% of the income, its plus 3,2 per drink served.

Summary of 100 runs: days played 48,6 per run (counted, buyout weeks only: 47,7); runs stopped by the retry limit 0%. Income per played day by run: mean 647,4, median 644,0, p10 594,7, p90 701,3. Served 25108: satisfied 99,8%, defects served (a player would redo them) 0; left 24509 of 49617 guests (49,4%), sent home at closing time 14101. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 822 (L1 observations 846), of cards given that week 0; undone by failed weeks: 6 level-ups, 0 of 503 cards given. Top hype stretches: 971, ticks median 3, p90 9, max 29.

Ticks per hype band: Норма 163458, Хайп 19807, Ажиотаж 4186, Антихайп 6909

## Bot: Fast

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,25 | 0 | 0,06 | 547,4 | 99 | 27 | 0,0 | 5,4 | 1,8 | 132,3 | 24 | 4 | 96 | 1,4 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,38 | 0 | 0,00 | 600,4 | 99 | 34 | 0,0 | 5,7 | 1,2 | 138,9 | 23 | 29 | 92 | 0,9 | 42 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,68 | 0 | 0,00 | 580,0 | 100 | 41 | 0,0 | 5,2 | 2,7 | 130,9 | 23 | 34 | 92 | 0,8 | 70 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,38 | 0 | 0,00 | 649,9 | 100 | 45 | 0,0 | 5,2 | 2,3 | 151,8 | 23 | 51 | 88 | 0,6 | 63 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,76 | 0 | 0,00 | 567,1 | 100 | 46 | 0,0 | 5,1 | 3,0 | 120,0 | 21 | 49 | 89 | 0,3 | 76 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,25 | 0 | 0,00 | 657,4 | 100 | 50 | 0,0 | 5,0 | 2,8 | 153,8 | 23 | 60 | 83 | 0,4 | 54 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,83 | 0 | 0,00 | 584,5 | 99 | 46 | 0,0 | 5,3 | 2,3 | 119,9 | 21 | 54 | 89 | 0,3 | 82 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,61 | 0 | 0,03 | 631,6 | 99 | 50 | 0,0 | 5,2 | 2,1 | 136,1 | 22 | 59 | 81 | 0,3 | 61 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,54 | 0 | 0,02 | 661,5 | 100 | 52 | 0,0 | 5,0 | 2,8 | 140,0 | 21 | 62 | 79 | 0,3 | 36 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,58 | 0 | 0,02 | 663,4 | 100 | 50 | 0,0 | 5,3 | 2,1 | 140,4 | 21 | 61 | 82 | 0,3 | 57 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,63 | 0 | 0,00 | 667,3 | 100 | 53 | 0,0 | 5,1 | 2,5 | 136,0 | 20 | 63 | 76 | 0,3 | 34 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,70 | 0 | 0,05 | 638,5 | 100 | 53 | 0,0 | 5,1 | 2,6 | 132,1 | 21 | 64 | 78 | 0,3 | 30 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,45 | 0 | 0,00 | 688,8 | 99 | 52 | 0,0 | 5,3 | 2,0 | 144,3 | 21 | 62 | 76 | 0,2 | 37 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,54 | 0 | 0,00 | 680,3 | 100 | 54 | 0,0 | 5,2 | 2,2 | 144,1 | 21 | 65 | 76 | 0,3 | 25 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,63 | 0 | 0,00 | 660,2 | 100 | 55 | 0,0 | 5,0 | 2,5 | 135,3 | 20 | 63 | 72 | 0,2 | 38 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,81 | 0 | 0,09 | 617,6 | 100 | 55 | 0,0 | 5,0 | 2,7 | 121,4 | 20 | 69 | 72 | 0,1 | 58 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,70 | 0 | 0,04 | 636,3 | 100 | 55 | 0,0 | 5,2 | 2,0 | 126,6 | 20 | 67 | 73 | 0,2 | 47 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,42 | 0 | 0,06 | 656,3 | 100 | 55 | 0,0 | 5,3 | 1,9 | 131,6 | 20 | 68 | 69 | 0,3 | 24 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,65 | 0 | 0,06 | 640,2 | 100 | 55 | 0,0 | 5,1 | 2,4 | 130,9 | 20 | 68 | 71 | 0,2 | 28 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,67 | 0 | 0,00 | 652,8 | 100 | 57 | 0,0 | 5,1 | 2,4 | 136,0 | 21 | 67 | 67 | 0,2 | 29 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 48,6, avg income/day 629,4, runs stuck 0%, progression: income/day in the final cafe 1,19× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 52% of level 1 cards, L2→L3 64,5% of level 2 cards, visits served 78%, invitations 1,7/day.
Regulars at the end of the run: avg 4,9 cards, by level L1 0,7 / L2 0,4 / L3 3,8.
Additives: asked with 27% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,1 pieces bought per week, 5,1% of the income, its plus 2,9 per drink served.

Summary of 100 runs: days played 49,8 per run (counted, buyout weeks only: 48,6); runs stopped by the retry limit 0%. Income per played day by run: mean 632,2, median 630,6, p10 586,3, p90 686,0. Served 25903: satisfied 99,6%, defects served (a player would redo them) 0; left 25128 of 51031 guests (49,2%), sent home at closing time 14361. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 809 (L1 observations 820), of cards given that week 0; undone by failed weeks: 12 level-ups, 2 of 488 cards given. Top hype stretches: 1042, ticks median 4, p90 12, max 36.

Ticks per hype band: Норма 164580, Хайп 20590, Ажиотаж 5384, Антихайп 8766

## Bot: Greedy

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,23 | 0 | 0,06 | 547,8 | 100 | 27 | 0,0 | 5,4 | 1,8 | 132,9 | 24 | 4 | 96 | 1,4 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,38 | 0 | 0,02 | 591,1 | 100 | 35 | 0,0 | 5,7 | 1,2 | 135,5 | 23 | 30 | 92 | 0,9 | 47 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,54 | 0 | 0,00 | 596,7 | 100 | 40 | 0,0 | 5,1 | 2,7 | 136,7 | 23 | 35 | 92 | 0,8 | 73 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,18 | 0 | 0,00 | 649,7 | 100 | 46 | 0,0 | 5,2 | 2,4 | 147,5 | 23 | 50 | 84 | 0,6 | 55 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,72 | 0 | 0,02 | 568,8 | 100 | 46 | 0,0 | 5,0 | 3,1 | 119,2 | 21 | 46 | 87 | 0,2 | 69 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,15 | 0 | 0,00 | 675,0 | 100 | 50 | 0,0 | 5,0 | 2,8 | 153,9 | 23 | 57 | 81 | 0,5 | 42 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,79 | 0 | 0,00 | 594,2 | 100 | 45 | 0,0 | 5,4 | 2,3 | 130,7 | 22 | 50 | 89 | 0,4 | 76 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,46 | 0 | 0,00 | 662,3 | 100 | 49 | 0,0 | 5,2 | 2,2 | 140,0 | 21 | 58 | 79 | 0,3 | 60 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,45 | 0 | 0,00 | 686,8 | 100 | 52 | 0,0 | 4,9 | 2,9 | 146,1 | 21 | 61 | 75 | 0,4 | 44 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,58 | 0 | 0,05 | 653,7 | 100 | 49 | 0,0 | 5,3 | 2,1 | 134,8 | 21 | 58 | 79 | 0,3 | 39 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,46 | 0 | 0,02 | 675,8 | 100 | 53 | 0,0 | 5,0 | 2,8 | 147,9 | 22 | 62 | 72 | 0,3 | 40 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,64 | 0 | 0,00 | 666,4 | 100 | 53 | 0,0 | 5,1 | 2,7 | 144,9 | 22 | 64 | 75 | 0,2 | 36 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,43 | 0 | 0,00 | 713,0 | 100 | 53 | 0,0 | 5,1 | 2,3 | 160,0 | 22 | 63 | 74 | 0,5 | 50 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,43 | 0 | 0,00 | 701,5 | 100 | 54 | 0,0 | 5,1 | 2,3 | 153,6 | 22 | 64 | 71 | 0,4 | 48 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,49 | 0 | 0,00 | 690,5 | 100 | 56 | 0,0 | 5,0 | 2,7 | 144,8 | 21 | 67 | 67 | 0,3 | 26 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,64 | 0 | 0,02 | 633,2 | 100 | 56 | 0,0 | 5,1 | 2,8 | 126,5 | 20 | 67 | 69 | 0,2 | 29 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,61 | 0 | 0,03 | 651,9 | 100 | 56 | 0,0 | 5,1 | 2,3 | 131,7 | 20 | 66 | 68 | 0,2 | 42 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,39 | 0 | 0,00 | 685,2 | 100 | 57 | 0,0 | 5,1 | 2,1 | 140,2 | 20 | 69 | 64 | 0,2 | 35 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,56 | 0 | 0,06 | 636,9 | 100 | 58 | 0,0 | 4,9 | 2,8 | 123,1 | 19 | 68 | 65 | 0,1 | 30 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,45 | 0 | 0,03 | 670,1 | 100 | 57 | 0,0 | 4,9 | 2,7 | 137,0 | 20 | 65 | 65 | 0,2 | 50 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 47,7, avg income/day 641,6, runs stuck 0%, progression: income/day in the final cafe 1,21× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 49% of level 1 cards, L2→L3 60,6% of level 2 cards, visits served 75%, invitations 1,7/day.
Regulars at the end of the run: avg 5,0 cards, by level L1 0,6 / L2 0,7 / L3 3,7.
Additives: asked with 27% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,2 pieces bought per week, 5,2% of the income, its plus 3,1 per drink served.

Summary of 100 runs: days played 48,6 per run (counted, buyout weeks only: 47,7); runs stopped by the retry limit 0%. Income per played day by run: mean 643,9, median 645,6, p10 594,7, p90 695,7. Served 24992: satisfied 100,0%, defects served (a player would redo them) 0; left 24564 of 49556 guests (49,6%), sent home at closing time 13773. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 823 (L1 observations 917), of cards given that week 0; undone by failed weeks: 10 level-ups, 3 of 506 cards given. Top hype stretches: 927, ticks median 4, p90 11, max 33.

Ticks per hype band: Норма 160498, Хайп 18300, Ажиотаж 4658, Антихайп 11024

## Bot: GreedyOracle

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1604 | 3,0 | 4,35 | 0 | 0,07 | 539,0 | 100 | 27 | 0,0 | 5,4 | 1,7 | 130,6 | 24 | 5 | 97 | 1,4 | 0 | 0 |
| 1 | Бирюзовая аптека | 50 | 2,0 | 0,05 | 1773 | 4,0 | 4,26 | 0 | 0,02 | 608,0 | 100 | 35 | 0,0 | 5,8 | 0,9 | 141,6 | 23 | 29 | 94 | 0,9 | 54 | 0 |
| 2 | Синяя пластинка | 50 | 2,0 | 0,11 | 1856 | 4,0 | 4,70 | 0 | 0,00 | 576,1 | 100 | 43 | 0,0 | 5,0 | 3,2 | 126,1 | 22 | 35 | 91 | 0,5 | 65 | 0 |
| 3 | Оранжерея | 50 | 3,0 | 0,16 | 1881 | 5,0 | 4,30 | 0 | 0,00 | 657,1 | 100 | 46 | 0,0 | 5,0 | 2,6 | 160,6 | 24 | 49 | 85 | 0,7 | 59 | 0 |
| 4 | Перрон | 50 | 3,0 | 0,21 | 1881 | 5,0 | 4,64 | 0 | 0,06 | 568,0 | 100 | 45 | 0,0 | 5,1 | 3,2 | 120,6 | 21 | 46 | 88 | 0,3 | 74 | 0 |
| 5 | Сдоба | 53 | 4,0 | 0,26 | 1913 | 6,0 | 4,32 | 0 | 0,00 | 662,5 | 100 | 50 | 0,0 | 4,8 | 3,0 | 161,2 | 24 | 55 | 78 | 0,6 | 53 | 0 |
| 6 | Читальня | 47 | 4,0 | 0,32 | 1955 | 6,0 | 4,81 | 0 | 0,02 | 561,6 | 100 | 47 | 0,0 | 5,2 | 2,4 | 112,5 | 20 | 52 | 85 | 0,2 | 66 | 0 |
| 7 | Старая мельница | 67 | 5,0 | 0,37 | 2023 | 7,0 | 4,54 | 0 | 0,00 | 658,3 | 100 | 51 | 0,0 | 5,1 | 2,3 | 145,9 | 22 | 59 | 79 | 0,3 | 46 | 0 |
| 8 | Урожайный амбар | 56 | 5,4 | 0,42 | 2097 | 7,4 | 4,46 | 0 | 0,04 | 683,1 | 100 | 53 | 0,0 | 4,8 | 3,0 | 152,2 | 22 | 59 | 75 | 0,6 | 57 | 0 |
| 9 | Причал | 65 | 6,0 | 0,47 | 2108 | 8,0 | 4,62 | 0 | 0,02 | 654,6 | 100 | 51 | 0,0 | 5,2 | 2,2 | 142,0 | 22 | 59 | 79 | 0,3 | 51 | 0 |
| 10 | Шестерёнка | 52 | 6,9 | 0,53 | 2108 | 8,9 | 4,44 | 0 | 0,00 | 684,4 | 100 | 53 | 0,0 | 5,0 | 2,9 | 145,9 | 21 | 65 | 74 | 0,3 | 51 | 0 |
| 11 | Ратуша | 44 | 6,9 | 0,58 | 2108 | 8,9 | 4,57 | 0 | 0,14 | 630,7 | 100 | 53 | 0,0 | 5,0 | 2,8 | 125,9 | 20 | 60 | 73 | 0,2 | 26 | 0 |
| 12 | Кампус | 40 | 7,8 | 0,63 | 2133 | 9,8 | 4,47 | 0 | 0,00 | 696,2 | 100 | 55 | 0,0 | 5,1 | 2,3 | 151,8 | 22 | 66 | 74 | 0,3 | 46 | 0 |
| 13 | Пляж | 54 | 7,9 | 0,68 | 2133 | 9,9 | 4,43 | 0 | 0,00 | 681,1 | 100 | 54 | 0,0 | 5,1 | 2,3 | 144,1 | 21 | 65 | 75 | 0,3 | 30 | 0 |
| 14 | Каток | 41 | 8,7 | 0,74 | 2133 | 10,7 | 4,54 | 0 | 0,02 | 669,2 | 100 | 56 | 0,0 | 4,8 | 2,7 | 142,5 | 21 | 67 | 67 | 0,2 | 31 | 0 |
| 15 | Стадион | 47 | 8,8 | 0,79 | 2133 | 10,8 | 4,62 | 0 | 0,11 | 632,8 | 100 | 56 | 0,0 | 5,0 | 2,9 | 128,9 | 20 | 65 | 71 | 0,2 | 44 | 0 |
| 16 | За кулисами | 100 | 9,7 | 0,84 | 2133 | 11,7 | 4,52 | 0 | 0,04 | 659,9 | 100 | 56 | 0,0 | 5,0 | 2,4 | 138,6 | 21 | 66 | 70 | 0,3 | 36 | 0 |
| 17 | Аэроклуб | 33 | 10,7 | 0,89 | 2133 | 12,7 | 4,55 | 0 | 0,00 | 667,2 | 100 | 57 | 0,0 | 5,0 | 2,2 | 135,2 | 20 | 67 | 64 | 0,3 | 33 | 0 |
| 18 | Облако | 34 | 10,6 | 0,95 | 2133 | 12,6 | 4,76 | 0 | 0,03 | 637,6 | 100 | 57 | 0,0 | 4,8 | 2,8 | 131,2 | 21 | 68 | 67 | 0,3 | 36 | 0 |
| 19 | Звездочёт | 33 | 10,6 | 1,00 | 2148 | 12,6 | 4,76 | 0 | 0,00 | 665,3 | 100 | 58 | 0,0 | 4,8 | 2,9 | 142,2 | 21 | 64 | 63 | 0,3 | 30 | 0 |

Totals: avg cafes on the path 10,7, avg days for the run (bought-out weeks) 48,1, avg income/day 634,7, runs stuck 0%, progression: income/day in the final cafe 1,22× the first (goal ≥ 2×).

Regulars over the run: L1→L2 within a week 50% of level 1 cards, L2→L3 62,7% of level 2 cards, visits served 75%, invitations 1,7/day.
Regulars at the end of the run: avg 5,0 cards, by level L1 0,8 / L2 0,4 / L3 3,8.
Additives: asked with 28% of drinks served, missing (none left) 0,1% of those.
Equipment: 2,2 pieces bought per week, 5,3% of the income, its plus 3,2 per drink served.

Summary of 100 runs: days played 49,7 per run (counted, buyout weeks only: 48,1); runs stopped by the retry limit 0%. Income per played day by run: mean 638,2, median 633,3, p10 582,5, p90 696,4. Served 25275: satisfied 100,0%, defects served (a player would redo them) 0; left 25303 of 50578 guests (50,0%), sent home at closing time 13286. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 822 (L1 observations 874), of cards given that week 0; undone by failed weeks: 19 level-ups, 0 of 499 cards given. Top hype stretches: 607, ticks median 3, p90 9, max 21.

Ticks per hype band: Норма 167440, Хайп 13821, Ажиотаж 2553, Антихайп 15106

## Руки бота: контроль и новичок

Fifo, the same 100 seeds. Control: the dial on the target, the cup in the centre. Novice (an assumption, no playtest measurements yet): the dial off by up to 0,12, the cup up to 50 % of the reach.

**Control.** Summary of 100 runs: days played 48,6 per run (counted, buyout weeks only: 47,7); runs stopped by the retry limit 0%. Income per played day by run: mean 647,4, median 644,0, p10 594,7, p90 701,3. Served 25108: satisfied 99,8%, defects served (a player would redo them) 0; left 24509 of 49617 guests (49,4%), sent home at closing time 14101. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 822 (L1 observations 846), of cards given that week 0; undone by failed weeks: 6 level-ups, 0 of 503 cards given. Top hype stretches: 971, ticks median 3, p90 9, max 29.

**Novice.** Summary of 100 runs: days played 64,1 per run (counted, buyout weeks only: 51,2); runs stopped by the retry limit 0%. Income per played day by run: mean 555,6, median 551,2, p10 504,9, p90 612,1. Served 33010: satisfied 99,2%, defects served (a player would redo them) 0; left 28396 of 61406 guests (46,2%), sent home at closing time 17767. Water 0 (one per guest) — ran out of: none. Cards: level-ups of week-start cards 736 (L1 observations 592), of cards given that week 0; undone by failed weeks: 131 level-ups, 3 of 345 cards given. Top hype stretches: 1115, ticks median 3, p90 10, max 29.

## Рецепты: доход за ход

Fifo, control hands, drinks served as ordered. Ticks from taking the order to the serve. Supplies: a portion of coffee, milk and the cup ingredient at the cheapest shop price per portion.

| Recipe | served | income/drink | ticks/drink | supplies/drink | net/tick |
|---|---|---|---|---|---|
| Эспрессо | 3796 | 102,0 | 6,3 | 11,7 | 14,42 |
| Американо | 3697 | 88,4 | 7,3 | 11,7 | 10,54 |
| Макиато | 317 | 116,2 | 9,2 | 22,7 | 10,12 |
| Капучино | 3763 | 115,4 | 9,3 | 22,7 | 9,99 |
| Латте | 1591 | 148,7 | 9,3 | 22,7 | 13,59 |
| Ристретто | 1592 | 109,5 | 6,3 | 11,7 | 15,65 |
| Кортадо | 1254 | 129,2 | 9,3 | 22,7 | 11,50 |
| Лунго | 1064 | 88,6 | 6,3 | 11,7 | 12,30 |
| Доппио | 969 | 122,2 | 6,3 | 11,7 | 17,62 |
| Большой латте | 555 | 170,5 | 9,3 | 22,7 | 15,90 |
| Флэт уайт | 539 | 148,4 | 9,3 | 22,7 | 13,58 |
| Гляссе | 443 | 144,0 | 7,3 | 15,8 | 17,60 |
| Лавандовый латте | 1168 | 197,2 | 10,3 | 26,0 | 16,69 |
| Мокко | 1029 | 182,9 | 10,3 | 25,6 | 15,32 |
| Медовый латте | 865 | 199,4 | 10,3 | 26,4 | 16,81 |
| Пряный капучино | 278 | 167,5 | 10,3 | 25,2 | 13,86 |
| Кон панна | 439 | 135,3 | 7,3 | 15,4 | 16,53 |
| Эспрессо-тоник | 73 | 135,2 | 7,3 | 14,6 | 16,52 |
| Бамбл | 364 | 140,9 | 7,3 | 14,6 | 17,37 |
| Кофе жерновами | 1147 | 117,1 | 7,3 | 11,7 | 14,50 |
| Раф | 93 | 169,9 | 10,2 | 26,4 | 14,05 |
| Звёздный латте | 72 | 206,0 | 10,2 | 26,4 | 17,52 |

## Цели баланса

Greedy income/day 641,6 vs Fast 629,4 (neither should dominate).
Equipment pays back: Greedy runs 47,7 days with it, 49,5 without (income/day 643,9 vs 597,8).
L1→L2 within a week: Fifo 52%, Fast 52%, Greedy 49%, GreedyOracle 50% (goal 60–70%, allowed 50–80%).

- Fifo: progression 1,25× — income/day in the final cafe below 2× the first
- Fast: progression 1,19× — income/day in the final cafe below 2× the first
- Greedy: progression 1,21× — income/day in the final cafe below 2× the first
- GreedyOracle: progression 1,22× — income/day in the final cafe below 2× the first
- Greedy: level 2 within a week for 49% of level 1 cards (goal 60–70%)
- GreedyOracle: level 2 within a week for 50% of level 1 cards (goal 60–70%)
