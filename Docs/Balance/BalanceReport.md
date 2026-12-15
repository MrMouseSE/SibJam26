# Balance report

Runs per bot: 100, start seed: 1. Stub quality 3, bot spread 0,12, dose spread 2,5 g, tilt spread 0,5, temp spread 5 °C, foam spread 0,12, latte coverage spread 0,3, latte distance spread 0,12, 40 ticks per shift, 5 days per week.
Bots choose by what the player sees in the line (GuestInfo: patience, expectation, a regular's order; a stranger's order is hidden — Fast and Greedy then take the least patient). GreedyOracle sees the hidden orders: the old Greedy, for comparison only.

## Bot: Fifo

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,73 | 0 | 0,33 | 462,1 | 95 | 27 | 3,7 | 5,3 | 1,8 | 89,0 | 19 | 2 | 99 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,42 | 0 | 0,02 | 552,4 | 97 | 31 | 2,1 | 5,7 | 1,1 | 100,9 | 18 | 17 | 94 | 0,8 | 100 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,86 | 0 | 0,14 | 533,9 | 94 | 38 | 5,4 | 4,9 | 3,0 | 108,8 | 20 | 16 | 96 | 0,8 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,55 | 0 | 0,12 | 593,8 | 98 | 42 | 2,2 | 4,9 | 2,6 | 116,1 | 20 | 29 | 90 | 1,0 | 100 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,85 | 0 | 0,28 | 522,4 | 98 | 44 | 1,6 | 5,0 | 3,0 | 91,5 | 18 | 34 | 89 | 0,1 | 100 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,53 | 0 | 0,05 | 603,5 | 98 | 50 | 1,9 | 4,9 | 2,8 | 121,9 | 20 | 42 | 83 | 0,7 | 96 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,79 | 0 | 0,42 | 520,7 | 95 | 40 | 4,4 | 5,3 | 1,9 | 93,1 | 18 | 32 | 91 | 0,5 | 96 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,71 | 0 | 0,26 | 560,0 | 95 | 48 | 4,8 | 5,0 | 2,5 | 101,6 | 18 | 46 | 86 | 0,3 | 95 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,61 | 0 | 0,04 | 625,8 | 99 | 51 | 1,2 | 4,9 | 2,9 | 117,3 | 19 | 47 | 81 | 0,4 | 100 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,68 | 0 | 0,08 | 614,9 | 96 | 48 | 4,0 | 5,2 | 2,0 | 116,6 | 19 | 48 | 86 | 0,6 | 100 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,66 | 0 | 0,23 | 595,7 | 97 | 51 | 2,7 | 4,9 | 2,9 | 107,8 | 18 | 54 | 80 | 0,3 | 100 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,59 | 0 | 0,08 | 611,3 | 99 | 53 | 0,6 | 5,1 | 2,8 | 108,7 | 18 | 54 | 78 | 0,2 | 89 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,51 | 0 | 0,00 | 650,8 | 98 | 53 | 1,7 | 5,1 | 2,2 | 122,8 | 19 | 58 | 79 | 0,4 | 90 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,54 | 0 | 0,02 | 635,6 | 96 | 53 | 3,2 | 5,1 | 2,2 | 108,4 | 17 | 57 | 80 | 0,2 | 100 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,60 | 0 | 0,03 | 631,7 | 96 | 56 | 4,1 | 4,9 | 2,7 | 118,9 | 19 | 61 | 76 | 0,4 | 93 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,69 | 0 | 0,25 | 580,0 | 99 | 53 | 0,5 | 5,1 | 2,7 | 102,4 | 18 | 58 | 80 | 0,2 | 92 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,69 | 0 | 0,07 | 603,3 | 99 | 55 | 1,1 | 5,1 | 2,3 | 108,9 | 18 | 63 | 74 | 0,3 | 95 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,56 | 0 | 0,26 | 603,3 | 96 | 53 | 4,1 | 5,1 | 2,1 | 109,8 | 18 | 58 | 80 | 0,4 | 78 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,74 | 0 | 0,14 | 588,7 | 99 | 56 | 1,4 | 5,1 | 2,4 | 100,4 | 17 | 64 | 75 | 0,1 | 94 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,66 | 0 | 0,26 | 572,7 | 96 | 55 | 3,4 | 5,0 | 2,4 | 103,3 | 18 | 63 | 76 | 0,3 | 82 | 1 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 51,1, avg income/day 573,1, runs stuck 1%, progression: income/day in the last cafe 1,24× the first.

Regulars over the run: L1→L2 within a week 95% of level 1 cards, L2→L3 71,3% of level 2 cards, visits served 80%, invitations 1,5/day.
Regulars at the end of the run: avg 4,2 cards, by level L1 0,2 / L2 0,4 / L3 3,7.
Additives: asked with 27% of drinks served, missing (none left) 0,2% of those.
Equipment: 1,0 pieces bought per week, 2,4% of the income, its plus 1,4 per drink served.

Summary of 100 runs: days played 60,8 per run (counted, buyout weeks only: 51,1); runs stopped by the retry limit 1%. Income per played day by run: mean 579,6, median 585,3, p10 527,9, p90 628,5. Served 31818: satisfied 96,7%, defects served (a player would redo them) 0; left 29775 of 61593 guests (48,3%). Water 916 (one per guest) — ran out of: кофе 898, молоко 18. Cards: level-ups of week-start cards 803 (L1 observations 406), of cards given that week 89; undone by failed weeks: 121 level-ups, 53 of 476 cards given. Top hype stretches: 785, ticks median 4, p90 10, max 28.

Ticks per hype band: Норма 213478, Хайп 18198, Ажиотаж 3707, Антихайп 29352

## Bot: Fast

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,72 | 0 | 0,20 | 477,3 | 94 | 28 | 4,3 | 5,3 | 1,8 | 93,6 | 20 | 3 | 99 | 0,9 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,28 | 0 | 0,12 | 555,6 | 95 | 30 | 3,8 | 5,6 | 1,1 | 107,6 | 19 | 18 | 97 | 0,9 | 96 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,79 | 0 | 0,09 | 541,1 | 98 | 39 | 1,7 | 5,0 | 3,2 | 103,8 | 19 | 19 | 94 | 0,4 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,50 | 0 | 0,00 | 625,0 | 99 | 43 | 0,9 | 5,0 | 2,6 | 117,2 | 19 | 31 | 92 | 0,6 | 96 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,85 | 0 | 0,39 | 515,0 | 97 | 45 | 3,0 | 5,0 | 3,1 | 91,6 | 18 | 33 | 91 | 0,2 | 97 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,53 | 0 | 0,00 | 616,0 | 97 | 49 | 2,3 | 4,9 | 2,8 | 120,4 | 20 | 43 | 87 | 0,7 | 100 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,74 | 0 | 0,21 | 534,3 | 97 | 40 | 1,8 | 5,4 | 1,9 | 93,0 | 17 | 28 | 94 | 0,5 | 100 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,72 | 0 | 0,16 | 571,0 | 97 | 48 | 2,3 | 5,1 | 2,5 | 106,0 | 19 | 43 | 88 | 0,3 | 100 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,83 | 0 | 0,15 | 597,1 | 98 | 51 | 1,4 | 4,9 | 2,8 | 114,5 | 19 | 48 | 82 | 0,5 | 100 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,68 | 0 | 0,09 | 602,3 | 96 | 49 | 2,8 | 5,3 | 2,1 | 109,4 | 18 | 47 | 84 | 0,5 | 92 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,75 | 0 | 0,07 | 613,2 | 97 | 52 | 2,8 | 5,0 | 2,9 | 119,8 | 20 | 54 | 81 | 0,4 | 90 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,80 | 0 | 0,29 | 575,3 | 97 | 51 | 2,8 | 5,1 | 2,7 | 106,8 | 19 | 52 | 82 | 0,3 | 91 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,49 | 0 | 0,11 | 623,4 | 95 | 52 | 5,0 | 5,0 | 2,1 | 113,8 | 18 | 57 | 82 | 0,4 | 67 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,54 | 0 | 0,04 | 628,7 | 98 | 53 | 1,7 | 5,2 | 2,2 | 115,3 | 18 | 58 | 81 | 0,3 | 91 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,57 | 0 | 0,17 | 587,1 | 94 | 55 | 5,0 | 4,9 | 2,6 | 99,0 | 17 | 59 | 79 | 0,2 | 83 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,87 | 0 | 0,25 | 562,1 | 96 | 54 | 4,2 | 5,0 | 2,7 | 103,4 | 18 | 59 | 77 | 0,2 | 88 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,66 | 0 | 0,16 | 600,0 | 96 | 54 | 4,1 | 5,0 | 2,2 | 105,4 | 18 | 61 | 79 | 0,3 | 79 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,72 | 0 | 0,26 | 578,6 | 96 | 54 | 4,2 | 5,0 | 2,1 | 103,1 | 18 | 61 | 78 | 0,3 | 91 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,79 | 0 | 0,33 | 563,7 | 97 | 55 | 3,0 | 5,1 | 2,2 | 101,8 | 18 | 64 | 77 | 0,2 | 85 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,78 | 0 | 0,26 | 567,2 | 96 | 55 | 3,4 | 5,1 | 2,2 | 101,0 | 18 | 62 | 75 | 0,2 | 83 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 51,5, avg income/day 569,5, runs stuck 0%, progression: income/day in the last cafe 1,19× the first.

Regulars over the run: L1→L2 within a week 92% of level 1 cards, L2→L3 73,5% of level 2 cards, visits served 81%, invitations 1,5/day.
Regulars at the end of the run: avg 4,2 cards, by level L1 0,2 / L2 0,4 / L3 3,6.
Additives: asked with 27% of drinks served, missing (none left) 0,2% of those.
Equipment: 1,0 pieces bought per week, 2,5% of the income, its plus 1,4 per drink served.

Summary of 100 runs: days played 61,2 per run (counted, buyout weeks only: 51,5); runs stopped by the retry limit 0%. Income per played day by run: mean 575,5, median 571,1, p10 527,8, p90 626,4. Served 32299: satisfied 96,3%, defects served (a player would redo them) 0; left 30716 of 63015 guests (48,7%). Water 1019 (one per guest) — ran out of: кофе 1000, молоко 19. Cards: level-ups of week-start cards 776 (L1 observations 400), of cards given that week 87; undone by failed weeks: 96 level-ups, 36 of 459 cards given. Top hype stretches: 1016, ticks median 4, p90 11, max 28.

Ticks per hype band: Норма 212313, Хайп 21290, Ажиотаж 5023, Антихайп 28341

## Bot: Greedy

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,70 | 0 | 0,18 | 481,2 | 96 | 28 | 3,5 | 5,3 | 1,8 | 92,8 | 19 | 3 | 99 | 0,8 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,21 | 0 | 0,05 | 578,2 | 98 | 32 | 2,1 | 5,7 | 1,2 | 112,3 | 19 | 18 | 95 | 0,8 | 92 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,67 | 0 | 0,07 | 552,2 | 98 | 39 | 2,1 | 5,0 | 3,1 | 109,4 | 20 | 20 | 95 | 0,7 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,50 | 0 | 0,05 | 628,1 | 98 | 43 | 2,5 | 5,0 | 2,6 | 116,6 | 19 | 31 | 93 | 0,7 | 96 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,91 | 0 | 0,17 | 532,4 | 98 | 45 | 2,4 | 5,0 | 3,1 | 97,6 | 18 | 36 | 89 | 0,2 | 100 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,61 | 0 | 0,03 | 616,0 | 97 | 49 | 3,1 | 4,8 | 2,9 | 124,2 | 20 | 44 | 84 | 0,6 | 100 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,77 | 0 | 0,40 | 531,2 | 95 | 41 | 4,5 | 5,2 | 2,0 | 94,5 | 18 | 33 | 91 | 0,5 | 100 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,78 | 0 | 0,12 | 561,2 | 98 | 48 | 2,0 | 5,1 | 2,5 | 101,2 | 18 | 43 | 84 | 0,3 | 97 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,63 | 0 | 0,04 | 635,2 | 99 | 53 | 1,3 | 4,9 | 3,0 | 124,4 | 20 | 47 | 80 | 0,6 | 100 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,64 | 0 | 0,13 | 599,5 | 97 | 49 | 2,8 | 5,2 | 2,0 | 102,4 | 17 | 50 | 84 | 0,2 | 90 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,61 | 0 | 0,07 | 632,7 | 98 | 53 | 2,0 | 4,9 | 3,0 | 126,2 | 20 | 54 | 78 | 0,4 | 78 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,76 | 0 | 0,04 | 610,2 | 97 | 52 | 3,1 | 5,0 | 2,8 | 116,8 | 19 | 54 | 80 | 0,3 | 86 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,49 | 0 | 0,09 | 632,0 | 95 | 52 | 4,7 | 5,0 | 2,3 | 114,0 | 18 | 57 | 77 | 0,4 | 82 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,52 | 0 | 0,13 | 631,5 | 97 | 53 | 2,7 | 5,1 | 2,3 | 120,3 | 19 | 56 | 81 | 0,4 | 62 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,68 | 0 | 0,05 | 613,0 | 98 | 57 | 2,3 | 4,8 | 2,8 | 113,4 | 18 | 59 | 74 | 0,3 | 71 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,75 | 0 | 0,35 | 566,5 | 97 | 55 | 3,0 | 4,9 | 2,8 | 104,8 | 18 | 60 | 74 | 0,2 | 81 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,60 | 0 | 0,13 | 602,8 | 98 | 55 | 1,5 | 5,0 | 2,3 | 110,1 | 18 | 61 | 74 | 0,3 | 87 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,67 | 0 | 0,07 | 592,7 | 95 | 55 | 4,7 | 5,0 | 2,3 | 107,0 | 18 | 63 | 74 | 0,3 | 60 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,71 | 0 | 0,28 | 570,1 | 96 | 54 | 3,5 | 4,9 | 2,4 | 104,5 | 18 | 61 | 75 | 0,2 | 75 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,70 | 0 | 0,15 | 582,1 | 97 | 56 | 3,4 | 5,0 | 2,5 | 104,6 | 18 | 63 | 72 | 0,2 | 71 | 1 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 51,1, avg income/day 579,1, runs stuck 1%, progression: income/day in the last cafe 1,21× the first.

Regulars over the run: L1→L2 within a week 87% of level 1 cards, L2→L3 67,7% of level 2 cards, visits served 79%, invitations 1,5/day.
Regulars at the end of the run: avg 4,3 cards, by level L1 0,3 / L2 0,5 / L3 3,6.
Additives: asked with 27% of drinks served, missing (none left) 0,3% of those.
Equipment: 1,0 pieces bought per week, 2,6% of the income, its plus 1,5 per drink served.

Summary of 100 runs: days played 59,1 per run (counted, buyout weeks only: 51,1); runs stopped by the retry limit 1%. Income per played day by run: mean 585,6, median 582,4, p10 532,5, p90 645,4. Served 30791: satisfied 97,0%, defects served (a player would redo them) 0; left 29867 of 60658 guests (49,2%). Water 898 (one per guest) — ran out of: кофе 880, молоко 18. Cards: level-ups of week-start cards 786 (L1 observations 423), of cards given that week 73; undone by failed weeks: 93 level-ups, 28 of 461 cards given. Top hype stretches: 946, ticks median 4, p90 11, max 28.

Ticks per hype band: Норма 201218, Хайп 19551, Ажиотаж 4723, Антихайп 32471

## Bot: GreedyOracle

| # | Place | visits % | step | D | buyout | menu | avg days | % day-1 buyout | avg retries | income/day | satisfied % | left % | water % | coffee/day | milk/day | shop/day | shop % | regulars % | regular served % | cards given | L1→L2 week % | stuck % |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | Первая чашка | 100 | 1,0 | 0,00 | 1709 | 3,0 | 4,62 | 0 | 0,26 | 475,0 | 98 | 27 | 2,5 | 5,3 | 1,8 | 93,8 | 20 | 2 | 99 | 0,9 | 0 | 0 |
| 1 | Бирюзовая аптека | 43 | 2,0 | 0,05 | 1792 | 4,0 | 4,26 | 0 | 0,12 | 572,8 | 95 | 32 | 5,1 | 5,7 | 0,8 | 113,5 | 20 | 20 | 96 | 1,1 | 94 | 0 |
| 2 | Синяя пластинка | 43 | 2,0 | 0,11 | 1915 | 4,0 | 4,79 | 0 | 0,09 | 548,9 | 97 | 39 | 3,5 | 4,9 | 3,4 | 114,3 | 21 | 21 | 92 | 0,7 | 100 | 0 |
| 3 | Оранжерея | 40 | 2,7 | 0,16 | 2001 | 4,7 | 4,60 | 0 | 0,05 | 620,8 | 99 | 48 | 0,7 | 4,8 | 2,8 | 124,7 | 20 | 39 | 84 | 0,8 | 97 | 0 |
| 4 | Перрон | 46 | 3,0 | 0,21 | 2002 | 5,0 | 4,91 | 0 | 0,41 | 517,8 | 96 | 45 | 3,5 | 4,9 | 3,3 | 99,8 | 19 | 36 | 91 | 0,4 | 97 | 0 |
| 5 | Сдоба | 38 | 3,7 | 0,26 | 2002 | 5,7 | 4,29 | 0 | 0,03 | 648,6 | 99 | 52 | 0,6 | 4,8 | 3,1 | 122,9 | 19 | 46 | 84 | 0,4 | 95 | 0 |
| 6 | Читальня | 43 | 3,6 | 0,32 | 2002 | 5,6 | 4,77 | 0 | 0,09 | 569,5 | 98 | 47 | 1,7 | 5,3 | 2,4 | 108,8 | 19 | 42 | 88 | 0,5 | 94 | 0 |
| 7 | Старая мельница | 69 | 4,4 | 0,37 | 2028 | 5,4 | 4,75 | 0 | 0,22 | 574,3 | 97 | 49 | 3,2 | 5,0 | 2,8 | 109,6 | 19 | 46 | 84 | 0,4 | 96 | 0 |
| 8 | Урожайный амбар | 46 | 5,0 | 0,42 | 2102 | 6,6 | 4,39 | 0 | 0,04 | 656,4 | 97 | 54 | 3,0 | 4,8 | 3,1 | 124,6 | 19 | 52 | 78 | 0,5 | 82 | 0 |
| 9 | Причал | 75 | 5,5 | 0,47 | 2102 | 6,9 | 4,52 | 0 | 0,09 | 620,5 | 97 | 51 | 2,5 | 5,2 | 2,1 | 116,4 | 19 | 53 | 82 | 0,4 | 84 | 0 |
| 10 | Шестерёнка | 44 | 6,4 | 0,53 | 2102 | 7,7 | 4,52 | 0 | 0,27 | 605,3 | 93 | 52 | 6,4 | 4,7 | 3,0 | 116,5 | 19 | 57 | 78 | 0,3 | 89 | 0 |
| 11 | Ратуша | 51 | 6,5 | 0,58 | 2102 | 7,8 | 4,75 | 0 | 0,10 | 601,1 | 99 | 53 | 0,5 | 5,0 | 3,0 | 114,6 | 19 | 55 | 79 | 0,2 | 94 | 0 |
| 12 | Кампус | 45 | 7,4 | 0,63 | 2102 | 8,7 | 4,44 | 0 | 0,02 | 651,5 | 95 | 53 | 4,8 | 4,9 | 2,3 | 125,0 | 19 | 58 | 76 | 0,4 | 60 | 0 |
| 13 | Пляж | 52 | 7,4 | 0,68 | 2102 | 8,7 | 4,44 | 0 | 0,10 | 643,7 | 98 | 54 | 2,3 | 5,1 | 2,4 | 129,5 | 20 | 55 | 77 | 0,5 | 89 | 0 |
| 14 | Каток | 40 | 8,4 | 0,74 | 2102 | 9,7 | 4,47 | 0 | 0,10 | 640,4 | 97 | 56 | 3,4 | 4,8 | 3,0 | 119,7 | 19 | 63 | 73 | 0,3 | 75 | 0 |
| 15 | Стадион | 55 | 8,3 | 0,79 | 2102 | 9,6 | 4,80 | 0 | 0,29 | 569,1 | 98 | 53 | 2,1 | 5,0 | 2,8 | 103,2 | 18 | 61 | 76 | 0,2 | 97 | 0 |
| 16 | За кулисами | 67 | 9,3 | 0,84 | 2102 | 10,6 | 4,69 | 0 | 0,16 | 597,2 | 96 | 55 | 3,9 | 4,9 | 2,4 | 111,6 | 19 | 62 | 72 | 0,3 | 80 | 0 |
| 17 | Аэроклуб | 43 | 9,8 | 0,89 | 2102 | 11,1 | 4,42 | 0 | 0,07 | 635,5 | 98 | 56 | 2,4 | 5,0 | 2,3 | 116,7 | 18 | 62 | 70 | 0,4 | 81 | 0 |
| 18 | Облако | 58 | 10,1 | 0,95 | 2102 | 10,5 | 4,79 | 0 | 0,14 | 590,5 | 97 | 55 | 3,2 | 5,0 | 2,5 | 115,9 | 20 | 62 | 71 | 0,3 | 77 | 0 |
| 19 | Звездочёт | 100 | 11,0 | 1,00 | 2102 | 10,7 | 4,68 | 0 | 0,12 | 589,5 | 97 | 56 | 2,5 | 4,9 | 2,5 | 103,2 | 18 | 64 | 70 | 0,1 | 79 | 0 |

Totals: avg cafes on the path 11,0, avg days for the run (bought-out weeks) 50,6, avg income/day 585,6, runs stuck 0%, progression: income/day in the last cafe 1,24× the first.

Regulars over the run: L1→L2 within a week 89% of level 1 cards, L2→L3 61,7% of level 2 cards, visits served 77%, invitations 1,5/day.
Regulars at the end of the run: avg 4,5 cards, by level L1 0,2 / L2 0,6 / L3 3,7.
Additives: asked with 26% of drinks served, missing (none left) 0,2% of those.
Equipment: 1,1 pieces bought per week, 2,8% of the income, its plus 1,6 per drink served.

Summary of 100 runs: days played 58,7 per run (counted, buyout weeks only: 50,6); runs stopped by the retry limit 0%. Income per played day by run: mean 591,2, median 593,7, p10 536,4, p90 640,2. Served 30269: satisfied 97,1%, defects served (a player would redo them) 0; left 29952 of 60221 guests (49,7%). Water 880 (one per guest) — ran out of: кофе 827, молоко 53. Cards: level-ups of week-start cards 810 (L1 observations 455), of cards given that week 85; undone by failed weeks: 99 level-ups, 44 of 490 cards given. Top hype stretches: 460, ticks median 3, p90 8, max 25.

Ticks per hype band: Норма 197163, Хайп 11987, Антихайп 45524, Ажиотаж 1717

## Руки бота: контроль и новичок

Fifo, the same 100 seeds. Control: the dial on the target, the cup in the centre. Novice (an assumption, no playtest measurements yet): the dial off by up to 0,12, the cup up to 50 % of the reach.

**Control.** Summary of 100 runs: days played 60,8 per run (counted, buyout weeks only: 51,1); runs stopped by the retry limit 1%. Income per played day by run: mean 579,6, median 585,3, p10 527,9, p90 628,5. Served 31818: satisfied 96,7%, defects served (a player would redo them) 0; left 29775 of 61593 guests (48,3%). Water 916 (one per guest) — ran out of: кофе 898, молоко 18. Cards: level-ups of week-start cards 803 (L1 observations 406), of cards given that week 89; undone by failed weeks: 121 level-ups, 53 of 476 cards given. Top hype stretches: 785, ticks median 4, p90 10, max 28.

**Novice.** Summary of 100 runs: days played 102,2 per run (counted, buyout weeks only: 47,6); runs stopped by the retry limit 24%. Income per played day by run: mean 496,1, median 494,0, p10 450,5, p90 545,3. Served 53384: satisfied 96,2%, defects served (a player would redo them) 0; left 41902 of 95286 guests (44,0%). Water 1646 (one per guest) — ran out of: кофе 1557, молоко 89. Cards: level-ups of week-start cards 962 (L1 observations 471), of cards given that week 80; undone by failed weeks: 543 level-ups, 68 of 347 cards given. Top hype stretches: 1139, ticks median 4, p90 11, max 28.

## Цели баланса

Greedy income/day 579,1 vs Fast 569,5 (neither should dominate).
Equipment pays back: Greedy runs 51,1 days with it, 51,3 without (income/day 585,6 vs 565,1).
L1→L2 within a week: Fifo 95%, Fast 92%, Greedy 87%, GreedyOracle 89% (goal 60–70%, allowed 50–80%).

- Fifo: «Синяя пластинка» runs out of ingredients (5,4% served water)
- Fifo: «Звездочёт» impossible within the retry limit (1% of runs stuck)
- Fast: «Каток» runs out of ingredients (5,0% served water)
- Greedy: «Звездочёт» impossible within the retry limit (1% of runs stuck)
- GreedyOracle: «Бирюзовая аптека» runs out of ingredients (5,1% served water)
- GreedyOracle: «Шестерёнка» runs out of ingredients (6,4% served water)
- Fifo: level 2 within a week for 95% of level 1 cards (goal 60–70%)
- Fast: level 2 within a week for 92% of level 1 cards (goal 60–70%)
- Greedy: level 2 within a week for 87% of level 1 cards (goal 60–70%)
- GreedyOracle: level 2 within a week for 89% of level 1 cards (goal 60–70%)
