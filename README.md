# SlotKit

Drag-and-drop parts for slot games, for **Unity** and **Cocos Creator**.

You describe a machine in one small text file. The same file gives the same game in both engines: same reels, same wins, same payout.

- **Ready to play.** Four demo games: 3x3, 5x3, 5x3 with free spins, jackpots and a bonus game, and the same in 3D.
- **Small parts.** Each part does one job. Delete the ones you do not need; the rest keeps working.
- **Clear mistakes.** A wrong machine file tells you what to fix, for example: *Reel 3 has 2 symbols, but needs at least 3, one for each row.*
- **No other plugins needed.**

SlotKit is for play-money games. It is not certified for gambling with real money.

![3D reels with a winning line](docs/images/fruit-5x3-3d.png)

## Start here

| I use | Read |
| --- | --- |
| Unity 6000.3 or newer | [Start in Unity](docs/start-unity.md) |
| Cocos Creator 3.8 | [Start in Cocos Creator](docs/start-cocos.md) |

Then:

- [The parts](docs/parts.md): what each one does
- [The machine file](docs/machine-file.md): symbols, reels, pays and bets
- [Make your own part or add-on](docs/make-your-own.md)
- [For makers of SlotKit](docs/maintain.md): tests and tools

## What is in this folder

| Folder | What it is |
| --- | --- |
| `unity/` | A Unity project with the demos. The library is `unity/Packages/com.abhinandan.slotkit` |
| `cocos/` | A Cocos Creator project with the demos. The library is `cocos/assets/slotkit` |
| `shared/` | Machine files, art and sounds that both engines use |
| `tools/` | Checks machine files and measures payouts without opening an engine |
| `docs/` | The guides |
