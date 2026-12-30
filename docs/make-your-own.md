# Make your own part or add-on

First choose what you need:

| I want to... | Make a |
| --- | --- |
| show or play something when the machine does something | **part** |
| change the rules: wins, bets or extra spins | **feature**, and an **add-on** that switches it on |
| let the player watch or play something before the next spin | **win step** |

## A part

Extend `SlotPart`. Start listening in `Connect` and stop in `Disconnect`. `BalanceLabel` is a good short example to copy.

## A feature and its add-on

This example pays double on every tenth spin. The files are in both demo projects, in the folder `Examples` or `examples`.

The **feature** has the rules. It does not know anything about the screen, so it is easy to test.

Unity:

```csharp
namespace SlotKit.Demo
{
    /// <summary>The rules of an example add-on: every tenth paid spin pays double.</summary>
    public sealed class LuckySpinFeature : SlotFeature
    {
        private const int SpinsBetweenLuckySpins = 10;

        private int paidSpins;

        public override void OnSpinAccepted(SpinContext context)
        {
            if (!context.IsFreeSpin)
            {
                paidSpins++;
            }
        }

        public override void OnOutcomeDecided(SpinContext context)
        {
            if (!context.IsFreeSpin && paidSpins % SpinsBetweenLuckySpins == 0)
            {
                context.Outcome.Multiplier *= 2;
            }
        }
    }
}
```

Cocos:

```ts
import { SlotFeature } from '../../slotkit/rules/flow/SlotFeature';
import { type SpinContext } from '../../slotkit/rules/flow/SpinContext';

const SPINS_BETWEEN_LUCKY_SPINS = 10;

/** The rules of an example add-on: every tenth paid spin pays double. */
export class LuckySpinFeature extends SlotFeature
{
    private paidSpins = 0;

    public override onSpinAccepted(context: SpinContext): void
    {
        if (!context.isFreeSpin)
        {
            this.paidSpins++;
        }
    }

    public override onOutcomeDecided(context: SpinContext): void
    {
        if (!context.isFreeSpin && this.paidSpins % SPINS_BETWEEN_LUCKY_SPINS === 0)
        {
            context.outcome.multiplier *= 2;
        }
    }
}
```

The **add-on** switches it on. Put it on an object under the machine.

Unity:

```csharp
using UnityEngine;

namespace SlotKit.Demo
{
    /// <summary>Put this on an object under a Slot Machine to switch the lucky spins on.</summary>
    [AddComponentMenu("SlotKit/Examples/Lucky Spin Add-on")]
    public sealed class LuckySpinAddOn : SlotPart
    {
        protected override void Connect()
        {
            Machine.AddFeature(new LuckySpinFeature());
        }

        protected override void Disconnect()
        {
        }
    }
}
```

Cocos:

```ts
import { _decorator } from 'cc';
import { SlotPart } from '../../slotkit/parts/machine/SlotPart';
import { LuckySpinFeature } from './LuckySpinFeature';

const { ccclass } = _decorator;

/** Put this on a node under a Slot Machine to switch the lucky spins on. */
@ccclass('LuckySpinAddOn')
export class LuckySpinAddOn extends SlotPart
{
    protected override connect(): void
    {
        this.machine.addFeature(new LuckySpinFeature());
    }

    protected override disconnect(): void {}
}
```

## The moments of a spin

A feature can use these moments. They come in this order:

| Moment | Use it to |
| --- | --- |
| `OnSpinRequested` | make the spin free, or change the bet. The spin can still be refused |
| `OnSpinAccepted` | count a spin that really happens |
| `OnOutcomeDecided` | add wins or multiply them. The player has not seen the result yet |
| `OnWinPaid` | ask for another spin |

## A win step

Use `IWinStep` when the machine must wait for you, for example during an animation. Add it in `Connect` with `AddWinStep` and remove it in `Disconnect` with `RemoveWinStep`. Steps with a lower `Order` go first: `WinPresenter` has 0 and the bonus game has 10. `WinPresenter` is a good example to copy.

Your step must always end. The machine waits for it.

## Three rules that keep the code clean

1. One class, one job.
2. Rules never use the screen, and the screen never decides a win.
3. A new rule changes the payout. Measure it again.

**Measure Payout** only knows the add-ons that come with SlotKit. For your own feature, add it to `StandardFeatures` while you measure.
