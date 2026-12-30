# SlotKit

**Build a slot game in Unity or Cocos Creator from ready-made parts, without writing the reels, wins and payouts yourself.**

![3D reels with a winning line](docs/images/fruit-5x3-3d.png)

## What it does

SlotKit gives you a complete, working slot machine made of small parts: reels, spin button, bet, balance, win lines, sounds, free spins, jackpots and a bonus game.

You describe your machine in one text file: its symbols, reels, pays and bets. Unity and Cocos Creator read the same file and give the same game, with the same reels, the same wins and the same payout.

## How it helps you

| Without SlotKit | With SlotKit |
| --- | --- |
| You write reel movement, win lines and bets first | Choose **New Slot Machine**, type a name and press Play |
| You search for the reason when nothing works | It tells you what to fix: *Reel 3 has 2 symbols, but needs at least 3, one for each row.* |
| You guess how much your game pays back | You measure it with one button in Unity, or one command |
| You write the rules again for the other engine | You use the same machine file in both |
| Changing one thing breaks another | Each part does one job. Delete the ones you do not need |

The code is written to be read. Classes are small, names say what they mean, and comments explain why. If you are new to game development, you can follow it and learn from it.

## What you get

- **Four demo games:** 3x3, 5x3, 5x3 with free spins, jackpots and a bonus game, and the same in 3D
- **Flat and 3D reels**
- **Editor menus** that create machines and check them for mistakes
- **Your own look:** swap in your pictures and sounds
- **Your own rules:** a guide with a complete example add-on
- **Automatic tests:** both engines must reproduce the same 4,500 recorded spins
- **No paid assets or extra plugins needed**

| Classic 3x3 | Bonus game |
| --- | --- |
| ![A 3x3 machine with a win](docs/images/classic-3x3.png) | ![The bonus game with nine boxes](docs/images/bonus-game.png) |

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

## Good to know

- This is version 0.1.0. It is tested in the Unity editor and with a Cocos web build, but not yet on phones.
- The layout is made for landscape screens. Saving the balance and autoplay are not included yet.
- SlotKit is for play-money games. It is not certified for gambling with real money.

## Licence

SlotKit has the [MIT licence](LICENSE). You may use it in your own games, also in paid ones. Keep the licence file with the SlotKit code.

The folder `unity/Assets/ThirdParty/TextMesh Pro` comes from Unity and has its own licences. It is only there for the demo project.
