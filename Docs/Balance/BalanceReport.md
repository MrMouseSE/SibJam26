# Balance report

Runs per bot: 100, start seed: 1. Stub quality 3, bot spread 0,12, dose spread 2,5 g, tilt spread 0,5, temp spread 5 °C, foam spread 0,12, latte coverage spread 0,3, latte distance spread 0,12, 40 ticks per shift, 5 days per week.
Bots choose by what the player sees in the line (GuestInfo: patience, expectation, a regular's order; a stranger's order is hidden — Fast and Greedy then take the least patient). GreedyOracle sees the hidden orders: the old Greedy, for comparison only.

## Bot: Fifo

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,72 | 0 | 0,21 | 477,8 | 96 | 26 | 3,1 | 5,3 | 1,7 | 93,4 | 20 | 2 | 97 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,35 | 0 | 0,00 | 579,0 | 98 | 31 | 0,4 | 5,8 | 1,1 | 113,2 | 20 | 20 | 95 | 0,9 | 97 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,77 | 0 | 0,07 | 563,5 | 99 | 37 | 1,2 | 5,1 | 3,1 | 112,2 | 20 | 19 | 93 | 0,6 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,45 | 0 | 0,03 | 628,3 | 98 | 40 | 1,4 | 5,0 | 2,7 | 109,7 | 17 | 30 | 90 | 0,5 | 96 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,93 | 0 | 0,22 | 526,9 | 96 | 41 | 4,0 | 4,9 | 3,0 | 97,8 | 19 | 34 | 91 | 0,4 | 100 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,55 | 0 | 0,05 | 626,3 | 96 | 46 | 4,0 | 4,8 | 2,9 | 125,0 | 20 | 43 | 85 | 0,7 | 95 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,67 | 0 | 0,05 | 560,0 | 96 | 40 | 2,5 | 5,4 | 2,0 | 96,4 | 17 | 35 | 91 | 0,4 | 100 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,62 | 0 | 0,10 | 587,8 | 97 | 47 | 2,6 | 5,0 | 2,5 | 107,9 | 18 | 47 | 86 | 0,4 | 97 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,52 | 0 | 0,07 | 648,9 | 97 | 48 | 3,4 | 4,9 | 2,8 | 129,9 | 20 | 50 | 81 | 0,7 | 100 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,65 | 0 | 0,09 | 615,2 | 97 | 47 | 2,3 | 5,3 | 2,0 | 110,0 | 18 | 50 | 85 | 0,4 | 97 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,39 | 0 | 0,00 | 664,2 | 98 | 52 | 1,8 | 5,0 | 2,9 | 122,8 | 18 | 60 | 81 | 0,2 | 94 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,53 | 0 | 0,14 | 610,9 | 98 | 51 | 1,5 | 5,0 | 2,7 | 111,8 | 18 | 58 | 84 | 0,3 | 94 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,40 | 0 | 0,02 | 642,4 | 97 | 51 | 2,9 | 5,0 | 2,2 | 106,9 | 17 | 62 | 81 | 0,3 | 88 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,46 | 0 | 0,08 | 631,8 | 96 | 51 | 3,7 | 5,1 | 2,2 | 114,3 | 18 | 59 | 81 | 0,3 | 89 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,38 | 0 | 0,08 | 639,4 | 97 | 53 | 2,6 | 4,9 | 2,7 | 117,4 | 18 | 64 | 78 | 0,3 | 73 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,67 | 0 | 0,09 | 601,7 | 98 | 52 | 1,9 | 5,0 | 2,8 | 105,5 | 18 | 58 | 79 | 0,2 | 100 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,51 | 0 | 0,04 | 629,6 | 95 | 53 | 5,2 | 5,0 | 2,3 | 113,5 | 18 | 65 | 77 | 0,3 | 79 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,60 | 0 | 0,14 | 614,5 | 98 | 53 | 1,8 | 5,1 | 2,3 | 113,3 | 18 | 61 | 77 | 0,3 | 85 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,52 | 0 | 0,12 | 604,2 | 97 | 53 | 2,9 | 5,1 | 2,4 | 106,7 | 18 | 62 | 75 | 0,2 | 76 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,70 | 0 | 0,10 | 599,6 | 98 | 54 | 1,5 | 5,0 | 2,5 | 106,1 | 18 | 65 | 74 | 0,2 | 92 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 50,4, avg income/day 593,7, runs stuck 0%, progression: income/day in the last cafe 1,25× the first.

Regulars over the run: L1→L2 within a week 93% of level 1 cards, L2→L3 70,6% of level 2 cards, visits served 81%, invitations 1,5/day.
Regulars at the end of the run: avg 4,3 cards, by level L1 0,2 / L2 0,5 / L3 3,7.
Additives: asked with 26% of drinks served, missing (none left) 0,1% of those.
Equipment: 1,1 pieces bought per week, 2,8% of the income, its plus 1,6 per drink served.

Summary of 100 runs: days played 55,5 per run (counted, buyout weeks only: 50,4); runs stopped by the retry limit 0%. Income per played day by run: mean 597,6, median 598,5, p10 547,2, p90 642,8. Served 29035: satisfied 96,9%, defects served (a player would redo them) 0; left 25772 of 54807 guests (47,0%), sent home at closing time 15080. Water 748 (one per guest) — ran out of: кофе 711, молоко 37. Cards: level-ups of week-start cards 755 (L1 observations 386), of cards given that week 74; undone by failed weeks: 49 level-ups, 21 of 451 cards given. Top hype stretches: 1023, ticks median 3, p90 9, max 26.

Ticks per hype band: Норма 180930, Хайп 21367, Ажиотаж 4696, Антихайп 14887

## Bot: Fast

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,52 | 0 | 0,21 | 488,8 | 96 | 25 | 1,9 | 5,3 | 1,7 | 92,5 | 19 | 3 | 94 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,21 | 0 | 0,05 | 585,4 | 96 | 27 | 1,9 | 5,8 | 1,1 | 107,4 | 18 | 15 | 95 | 1,0 | 95 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,74 | 0 | 0,14 | 540,1 | 97 | 37 | 1,6 | 5,0 | 3,1 | 108,0 | 20 | 20 | 95 | 0,7 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,47 | 0 | 0,03 | 605,3 | 98 | 44 | 1,2 | 5,0 | 2,7 | 111,6 | 18 | 38 | 90 | 0,6 | 97 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,87 | 0 | 0,17 | 535,0 | 95 | 40 | 3,6 | 5,0 | 3,1 | 97,1 | 18 | 32 | 93 | 0,3 | 100 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,34 | 0 | 0,05 | 629,5 | 97 | 47 | 3,1 | 4,9 | 2,8 | 120,6 | 19 | 42 | 85 | 0,5 | 95 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,81 | 0 | 0,19 | 555,4 | 95 | 43 | 3,1 | 5,4 | 1,9 | 102,8 | 19 | 40 | 92 | 0,6 | 100 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,67 | 0 | 0,16 | 569,0 | 96 | 46 | 2,8 | 5,1 | 2,5 | 101,7 | 18 | 47 | 86 | 0,3 | 97 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,61 | 0 | 0,07 | 618,3 | 98 | 48 | 1,7 | 4,9 | 2,9 | 112,7 | 18 | 48 | 83 | 0,5 | 91 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,63 | 0 | 0,13 | 598,5 | 94 | 46 | 5,0 | 5,2 | 2,1 | 110,9 | 19 | 49 | 85 | 0,5 | 92 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,68 | 0 | 0,05 | 630,2 | 99 | 50 | 1,3 | 5,0 | 2,9 | 122,6 | 19 | 54 | 80 | 0,3 | 93 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,71 | 0 | 0,08 | 611,5 | 99 | 50 | 0,9 | 5,1 | 2,8 | 111,2 | 18 | 57 | 81 | 0,2 | 92 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,42 | 0 | 0,07 | 653,0 | 96 | 50 | 3,3 | 5,1 | 2,2 | 125,1 | 19 | 58 | 79 | 0,4 | 75 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,46 | 0 | 0,02 | 648,8 | 98 | 52 | 1,7 | 5,2 | 2,2 | 118,0 | 18 | 60 | 82 | 0,4 | 100 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,43 | 0 | 0,20 | 616,8 | 97 | 52 | 2,1 | 4,9 | 2,7 | 109,5 | 18 | 62 | 79 | 0,2 | 89 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,71 | 0 | 0,09 | 603,7 | 98 | 53 | 1,6 | 5,1 | 2,6 | 106,4 | 18 | 61 | 78 | 0,2 | 90 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,54 | 0 | 0,06 | 626,2 | 98 | 53 | 2,1 | 5,1 | 2,0 | 116,1 | 19 | 61 | 75 | 0,3 | 80 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,58 | 0 | 0,16 | 599,5 | 93 | 52 | 6,2 | 5,0 | 2,1 | 105,6 | 18 | 61 | 76 | 0,3 | 92 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,67 | 0 | 0,10 | 607,0 | 98 | 54 | 1,9 | 5,1 | 2,2 | 104,9 | 17 | 65 | 75 | 0,2 | 100 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,66 | 0 | 0,17 | 582,6 | 94 | 54 | 5,5 | 5,0 | 2,2 | 97,4 | 17 | 64 | 75 | 0,1 | 81 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 50,4, avg income/day 587,5, runs stuck 0%, progression: income/day in the last cafe 1,19× the first.

Regulars over the run: L1→L2 within a week 93% of level 1 cards, L2→L3 65,9% of level 2 cards, visits served 80%, invitations 1,5/day.
Regulars at the end of the run: avg 4,3 cards, by level L1 0,1 / L2 0,4 / L3 3,7.
Additives: asked with 26% of drinks served, missing (none left) 0,1% of those.
Equipment: 1,0 pieces bought per week, 2,6% of the income, its plus 1,4 per drink served.

Summary of 100 runs: days played 56,9 per run (counted, buyout weeks only: 50,4); runs stopped by the retry limit 0%. Income per played day by run: mean 592,3, median 588,9, p10 546,2, p90 645,9. Served 30002: satisfied 96,4%, defects served (a player would redo them) 0; left 26448 of 56450 guests (46,9%), sent home at closing time 15802. Water 845 (one per guest) — ran out of: кофе 809, молоко 36. Cards: level-ups of week-start cards 775 (L1 observations 398), of cards given that week 85; undone by failed weeks: 70 level-ups, 29 of 460 cards given. Top hype stretches: 1089, ticks median 4, p90 13, max 31.

Ticks per hype band: Норма 185194, Хайп 21500, Ажиотаж 6062, Антихайп 14804

## Bot: Greedy

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,53 | 0 | 0,18 | 493,0 | 98 | 25 | 2,0 | 5,3 | 1,8 | 93,4 | 19 | 3 | 93 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,28 | 0 | 0,00 | 594,7 | 99 | 29 | 0,8 | 5,8 | 1,1 | 115,2 | 19 | 14 | 92 | 1,1 | 100 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,74 | 0 | 0,14 | 555,6 | 95 | 37 | 4,6 | 5,0 | 3,0 | 114,9 | 21 | 24 | 92 | 0,9 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,45 | 0 | 0,03 | 623,3 | 98 | 44 | 1,9 | 5,0 | 2,7 | 115,9 | 19 | 39 | 86 | 0,8 | 95 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,83 | 0 | 0,13 | 550,3 | 99 | 42 | 1,5 | 5,1 | 3,1 | 100,5 | 18 | 36 | 91 | 0,3 | 100 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,42 | 0 | 0,00 | 647,2 | 99 | 48 | 1,5 | 4,8 | 3,0 | 126,9 | 20 | 47 | 81 | 0,5 | 90 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,74 | 0 | 0,09 | 559,3 | 97 | 42 | 3,3 | 5,3 | 2,0 | 103,7 | 19 | 38 | 89 | 0,5 | 100 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,55 | 0 | 0,17 | 572,8 | 97 | 46 | 3,4 | 5,0 | 2,5 | 103,9 | 18 | 48 | 85 | 0,3 | 97 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,67 | 0 | 0,09 | 619,3 | 96 | 49 | 4,0 | 4,8 | 2,9 | 113,7 | 18 | 48 | 80 | 0,4 | 100 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,57 | 0 | 0,12 | 609,0 | 96 | 46 | 3,6 | 5,2 | 2,1 | 110,8 | 18 | 49 | 83 | 0,4 | 85 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,48 | 0 | 0,07 | 639,2 | 97 | 51 | 3,2 | 4,9 | 3,0 | 122,2 | 19 | 54 | 78 | 0,3 | 75 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,57 | 0 | 0,06 | 610,1 | 98 | 51 | 2,2 | 5,0 | 2,8 | 110,5 | 18 | 55 | 78 | 0,3 | 85 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,36 | 0 | 0,09 | 644,5 | 98 | 51 | 2,0 | 5,1 | 2,3 | 116,0 | 18 | 58 | 78 | 0,4 | 94 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,54 | 0 | 0,06 | 633,1 | 97 | 51 | 3,2 | 5,1 | 2,2 | 118,2 | 19 | 58 | 78 | 0,4 | 70 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,45 | 0 | 0,10 | 629,9 | 96 | 53 | 3,9 | 4,9 | 2,7 | 109,3 | 17 | 62 | 76 | 0,2 | 88 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,71 | 0 | 0,07 | 596,1 | 99 | 53 | 0,6 | 5,0 | 2,8 | 104,9 | 18 | 60 | 75 | 0,2 | 83 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,54 | 0 | 0,06 | 614,1 | 98 | 54 | 2,4 | 5,0 | 2,4 | 108,4 | 18 | 61 | 74 | 0,1 | 67 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,63 | 0 | 0,09 | 614,2 | 96 | 54 | 3,9 | 5,0 | 2,2 | 118,9 | 19 | 61 | 73 | 0,3 | 88 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,67 | 0 | 0,02 | 623,2 | 98 | 55 | 1,8 | 5,1 | 2,4 | 119,8 | 19 | 62 | 70 | 0,3 | 59 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,67 | 0 | 0,08 | 599,5 | 97 | 55 | 3,3 | 5,0 | 2,4 | 103,8 | 17 | 63 | 70 | 0,2 | 83 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 50,2, avg income/day 593,9, runs stuck 0%, progression: income/day in the last cafe 1,22× the first.

Regulars over the run: L1→L2 within a week 88% of level 1 cards, L2→L3 66,3% of level 2 cards, visits served 78%, invitations 1,5/day.
Regulars at the end of the run: avg 4,4 cards, by level L1 0,2 / L2 0,5 / L3 3,7.
Additives: asked with 26% of drinks served, missing (none left) 0,1% of those.
Equipment: 1,0 pieces bought per week, 2,7% of the income, its plus 1,5 per drink served.

Summary of 100 runs: days played 55,2 per run (counted, buyout weeks only: 50,2); runs stopped by the retry limit 0%. Income per played day by run: mean 597,5, median 593,1, p10 545,7, p90 652,7. Served 28761: satisfied 97,3%, defects served (a player would redo them) 0; left 25910 of 54671 guests (47,4%), sent home at closing time 15405. Water 773 (one per guest) — ran out of: кофе 726, молоко 47. Cards: level-ups of week-start cards 773 (L1 observations 428), of cards given that week 78; undone by failed weeks: 59 level-ups, 15 of 460 cards given. Top hype stretches: 1082, ticks median 4, p90 12, max 31.

Ticks per hype band: Норма 178543, Хайп 20755, Ажиотаж 5823, Антихайп 15479

## Bot: GreedyOracle

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,58 | 0 | 0,22 | 488,7 | 97 | 26 | 2,6 | 5,3 | 1,7 | 96,1 | 20 | 3 | 99 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,40 | 0 | 0,05 | 587,6 | 97 | 30 | 3,4 | 5,8 | 0,9 | 121,1 | 21 | 20 | 96 | 1,1 | 100 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,63 | 0 | 0,23 | 562,7 | 97 | 37 | 3,4 | 4,8 | 3,4 | 118,2 | 21 | 19 | 93 | 1,0 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,22 | 0 | 0,03 | 678,5 | 99 | 44 | 1,2 | 4,8 | 2,9 | 134,4 | 20 | 37 | 84 | 0,8 | 94 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,87 | 0 | 0,26 | 537,1 | 98 | 42 | 1,7 | 4,9 | 3,4 | 104,4 | 19 | 33 | 90 | 0,4 | 97 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,32 | 0 | 0,05 | 652,7 | 98 | 46 | 2,0 | 4,8 | 3,1 | 133,4 | 20 | 46 | 82 | 0,5 | 90 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,77 | 0 | 0,23 | 550,4 | 95 | 42 | 5,5 | 5,1 | 2,3 | 100,8 | 18 | 39 | 88 | 0,3 | 97 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,64 | 0 | 0,07 | 599,8 | 96 | 47 | 3,6 | 5,0 | 2,7 | 116,1 | 19 | 47 | 83 | 0,5 | 88 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,43 | 0 | 0,04 | 656,0 | 97 | 49 | 3,3 | 4,8 | 3,1 | 132,4 | 20 | 50 | 81 | 0,7 | 92 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,41 | 0 | 0,11 | 631,5 | 93 | 47 | 6,5 | 5,1 | 2,1 | 113,4 | 18 | 52 | 81 | 0,4 | 90 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,50 | 0 | 0,00 | 652,0 | 97 | 53 | 3,2 | 4,8 | 3,2 | 126,6 | 19 | 58 | 76 | 0,3 | 89 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,55 | 0 | 0,02 | 635,9 | 98 | 52 | 1,7 | 5,0 | 3,0 | 116,5 | 18 | 57 | 77 | 0,2 | 81 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,27 | 0 | 0,02 | 673,1 | 99 | 53 | 1,5 | 5,1 | 2,3 | 125,1 | 19 | 59 | 76 | 0,4 | 92 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,40 | 0 | 0,06 | 651,3 | 98 | 52 | 2,3 | 5,1 | 2,3 | 120,7 | 19 | 60 | 78 | 0,5 | 93 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,55 | 0 | 0,10 | 625,3 | 98 | 55 | 1,8 | 4,8 | 3,0 | 121,9 | 19 | 62 | 71 | 0,4 | 53 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,64 | 0 | 0,09 | 617,4 | 96 | 53 | 3,6 | 4,9 | 2,8 | 116,7 | 19 | 61 | 75 | 0,3 | 87 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,48 | 0 | 0,10 | 630,8 | 98 | 55 | 2,4 | 5,0 | 2,3 | 118,1 | 19 | 62 | 71 | 0,3 | 66 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,60 | 0 | 0,07 | 625,1 | 96 | 54 | 3,6 | 5,0 | 2,3 | 119,1 | 19 | 63 | 73 | 0,3 | 74 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,62 | 0 | 0,10 | 619,6 | 97 | 55 | 3,3 | 4,9 | 2,5 | 119,8 | 19 | 65 | 70 | 0,2 | 67 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,50 | 0 | 0,09 | 621,2 | 97 | 56 | 3,4 | 5,0 | 2,4 | 110,1 | 18 | 66 | 70 | 0,2 | 79 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 49,7, avg income/day 605,2, runs stuck 0%, progression: income/day in the last cafe 1,27× the first.

Regulars over the run: L1→L2 within a week 86% of level 1 cards, L2→L3 62,5% of level 2 cards, visits served 77%, invitations 1,5/day.
Regulars at the end of the run: avg 4,8 cards, by level L1 0,3 / L2 0,7 / L3 3,8.
Additives: asked with 26% of drinks served, missing (none left) 0,3% of those.
Equipment: 1,2 pieces bought per week, 3,1% of the income, its plus 1,8 per drink served.

Summary of 100 runs: days played 55,3 per run (counted, buyout weeks only: 49,7); runs stopped by the retry limit 0%. Income per played day by run: mean 610,0, median 608,5, p10 549,5, p90 660,9. Served 28670: satisfied 96,8%, defects served (a player would redo them) 0; left 26321 of 54991 guests (47,9%), sent home at closing time 13864. Water 906 (one per guest) — ran out of: кофе 860, молоко 46. Cards: level-ups of week-start cards 820 (L1 observations 472), of cards given that week 85; undone by failed weeks: 73 level-ups, 40 of 517 cards given. Top hype stretches: 664, ticks median 3, p90 9, max 20.

Ticks per hype band: Норма 181328, Антихайп 22505, Хайп 14954, Ажиотаж 2493

## Руки бота: контроль и новичок

Fifo, the same 100 seeds. Control: the dial on the target, the cup in the centre. Novice (an assumption, no playtest measurements yet): the dial off by up to 0,12, the cup up to 50 % of the reach.

**Control.** Summary of 100 runs: days played 55,5 per run (counted, buyout weeks only: 50,4); runs stopped by the retry limit 0%. Income per played day by run: mean 597,6, median 598,5, p10 547,2, p90 642,8. Served 29035: satisfied 96,9%, defects served (a player would redo them) 0; left 25772 of 54807 guests (47,0%), sent home at closing time 15080. Water 748 (one per guest) — ran out of: кофе 711, молоко 37. Cards: level-ups of week-start cards 755 (L1 observations 386), of cards given that week 74; undone by failed weeks: 49 level-ups, 21 of 451 cards given. Top hype stretches: 1023, ticks median 3, p90 9, max 26.

**Novice.** Summary of 100 runs: days played 89,5 per run (counted, buyout weeks only: 51,0); runs stopped by the retry limit 8%. Income per played day by run: mean 514,8, median 515,5, p10 469,5, p90 561,8. Served 47053: satisfied 96,0%, defects served (a player would redo them) 0; left 34547 of 81600 guests (42,3%), sent home at closing time 23154. Water 1418 (one per guest) — ran out of: кофе 1342, молоко 71, кофе+молоко 5. Cards: level-ups of week-start cards 795 (L1 observations 356), of cards given that week 80; undone by failed weeks: 335 level-ups, 58 of 355 cards given. Top hype stretches: 1433, ticks median 4, p90 12, max 24.

## Цели баланса

Greedy income/day 593,9 vs Fast 587,5 (neither should dominate).
Equipment pays back: Greedy runs 50,2 days with it, 50,6 without (income/day 597,5 vs 575,5).
L1→L2 within a week: Fifo 93%, Fast 93%, Greedy 88%, GreedyOracle 86% (goal 60–70%, allowed 50–80%).

- Fifo: «За кулисами» runs out of ingredients (5,2% served water)
- Fast: «Аэроклуб» runs out of ingredients (6,2% served water)
- Fast: «Звездочёт» runs out of ingredients (5,5% served water)
- GreedyOracle: «Читальня» runs out of ingredients (5,5% served water)
- GreedyOracle: «Причал» runs out of ingredients (6,5% served water)
- Fifo: level 2 within a week for 93% of level 1 cards (goal 60–70%)
- Fast: level 2 within a week for 93% of level 1 cards (goal 60–70%)
- Greedy: level 2 within a week for 88% of level 1 cards (goal 60–70%)
- GreedyOracle: level 2 within a week for 86% of level 1 cards (goal 60–70%)
