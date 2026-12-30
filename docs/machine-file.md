# The machine file

One file describes a machine. Unity and Cocos read the same one. The easiest way to start is to copy a file from `shared/machines` and change it.

A small example, with 3 reels, 3 rows and 1 line:

```json
{
  "formatVersion": 1,
  "name": "My First Slot",
  "reels": 3,
  "rows": 3,
  "symbols": [
    {"id": "seven", "kind": "regular", "pays": [{"matches": 3, "multiplier": 50}]},
    {"id": "cherry", "kind": "regular", "pays": [{"matches": 3, "multiplier": 5}]},
    {"id": "wild", "kind": "wild", "pays": []}
  ],
  "reelStrips": [
    {"symbols": ["cherry", "seven", "cherry", "cherry", "wild"]},
    {"symbols": ["seven", "cherry", "cherry", "wild", "cherry"]},
    {"symbols": ["cherry", "cherry", "wild", "seven", "cherry"]}
  ],
  "paylines": [{"rows": [1, 1, 1]}],
  "lineBets": [1, 5, 10],
  "defaultLineBet": 5,
  "startBalance": 1000,
  "winLevels": {"big": 10, "mega": 25, "epic": 50}
}
```

## What everything means

| Name | Meaning |
| --- | --- |
| `formatVersion` | Always `1` |
| `reels`, `rows` | The size of the window |
| `symbols` | All symbols. `id` is also the name of the picture |
| `pays` | `matches`: how many in a row, from the left. `multiplier`: times the line bet |
| `reelStrips` | One list for each reel, from top to bottom. After the last symbol it starts again. A symbol that is in the list more often comes more often |
| `paylines` | For each reel, the row that the line goes through. Row `0` is the top |
| `lineBets` | The bets the player can choose. The total bet is the line bet times the number of lines |
| `defaultLineBet` | The bet at the start. It must be one of the `lineBets` |
| `winLevels` | From how many total bets a win is called big, mega or epic |

The four kinds of symbols:

| `kind` | What it does |
| --- | --- |
| `regular` | Pays on a line |
| `wild` | Replaces every regular symbol |
| `scatter` | Pays anywhere in the window, times the **total** bet. It starts free spins |
| `special` | Does not pay by itself. Used by the jackpot and the bonus game |

## Free spins

```json
"freeSpins": {"winMultiplier": 2, "awards": [{"scatters": 3, "spins": 8}]}
```

3 scatters give 8 free spins, and all wins in them are doubled.

## Jackpots

```json
"jackpot": {
  "symbol": "diamond",
  "tiers": [{"name": "MINI", "symbolCount": 3, "startValue": 50, "contributionPercent": 0.5}]
}
```

3 diamonds anywhere win the MINI jackpot. It starts at 50 credits and grows by 0.5% of every bet.
`startValue` is a fixed number of credits, so it is worth more to a player with a small bet. Keep it low.

## Bonus game

```json
"pickBonus": {
  "triggerSymbol": "chest", "triggerReels": [0, 2, 4],
  "boxes": 9, "picks": 3,
  "prizes": [{"totalBets": 1, "weight": 40}, {"totalBets": 5, "weight": 10}]
}
```

A chest on reels 0, 2 and 4 (0 is the left one) opens the game. The player opens 3 of 9 boxes. `weight` says how often a prize comes: here, 1 total bet comes 4 times as often as 5 total bets.

## Is my machine fair?

After every change, measure how much the machine pays back. Many slot games aim for 90% to 97%. Above 100%, the player always wins in the end.

- Unity: select the machine and press **Measure Payout**.
- Without an engine (needs the .NET 10 SDK):

```bash
dotnet run -c Release --project tools/MachineTool -- payout shared/machines/fruit-5x3.json
```

The small example above is only for learning. It has too few symbols to be a fair game.
