# The parts

The names are the same in Unity and Cocos.

## How it works

`SlotMachine` is the heart. It decides the result and tells everyone what happens. The other parts only listen, so you can delete any of them.

A part finds the machine by itself when it is somewhere **under** the machine in the Hierarchy. If it is somewhere else, drag the machine into its *Machine* field.

One spin goes like this:

1. The player presses the button. The bet is taken and the result is decided. → **SpinStarted**
2. The reels stop from left to right. → **ReelStopped**, once for each reel
3. The win goes to the wallet. → **WinPaid**
4. The win is shown, and a bonus game is played. → **WinShown**

## The machine

| Part | Its one job |
| --- | --- |
| `SlotMachine` | Runs the game and tells the other parts what happens |
| `SymbolArt` | Knows the picture of each symbol |
| `SlotEvents` | Lets you react to the machine in the Inspector, without code |

## Reels

| Part | Its one job |
| --- | --- |
| `FlatReelView` | Moves the symbols of a flat reel |
| `DrumReelView` | Turns the symbols of a 3D reel around a drum |
| `SymbolView` | Shows one symbol. In Unity: `ImageSymbolView` for flat reels, `WorldSymbolView` for 3D reels |

A reel needs one symbol view for each row, and 2 spare ones.

## Buttons and texts

| Part | Its one job |
| --- | --- |
| `SpinButton` | Starts a spin |
| `BetSelector` | Raises and lowers the bet |
| `BalanceLabel` | Shows the credits |
| `WinLabel` | Shows what the last spin won |
| `MessageLabel` | Shows a short text, such as GOOD LUCK! |

## Wins

| Part | Its one job |
| --- | --- |
| `WinPresenter` | Shows the wins one after another |
| `PaylineView` | Draws a line through the winning symbols |
| `SlotSounds` | Plays the sounds |

## Add-ons

Each add-on needs its settings in the [machine file](machine-file.md).

| Part | Its one job |
| --- | --- |
| `FreeSpinsAddOn` | Switches on free spins |
| `FreeSpinsLabel` | Shows how many are left |
| `JackpotAddOn` | Switches on jackpots |
| `JackpotLabel` | Shows one jackpot |
| `PickBonusAddOn` | Switches on the bonus game |
| `PickBonusView` | Shows the bonus game |
| `PickBox` | Is one box of the bonus game |

To remove an add-on, delete its parts **and** its settings in the machine file.
