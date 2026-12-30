import { type Component } from 'cc';
import { type SpinContext } from '../../rules/flow/SpinContext';

/**
 * Something the player watches or plays after the reels stop, such as winning lines or a bonus game.
 * Add it with SlotMachine.addWinStep. The machine waits until each step has finished.
 */
export interface IWinStep
{
    /** Steps with a lower number go first. */
    readonly order: number;

    /** Finish straight away when there is nothing to show. */
    show(context: SpinContext): Promise<void>;
}

/**
 * Waits in game time: `await wait(this.machine, 0.5)`. It pauses together with the component.
 * Use the machine and not `this`: when a component is removed, its waiting never ends.
 */
export function wait(component: Component, seconds: number): Promise<void>
{
    return new Promise(resolve => component.scheduleOnce(() => resolve(), seconds));
}
