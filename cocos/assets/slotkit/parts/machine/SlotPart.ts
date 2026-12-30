import { _decorator, Component, error, isValid, type Node } from 'cc';
import { SlotMachine } from './SlotMachine';

const { ccclass, property } = _decorator;

/**
 * The base class of every part. It finds the machine and connects to it when the game starts.
 * To make your own part: write a class that extends SlotPart, listen to the machine's events in connect,
 * and stop listening in disconnect.
 */
@ccclass('SlotPart')
export abstract class SlotPart extends Component
{
    @property({ type: SlotMachine, tooltip: 'Leave this empty to use the Slot Machine above this node in the Hierarchy' })
    public machine: SlotMachine = null!;

    private isConnected = false;

    protected override start(): void
    {
        this.connectToMachine();
    }

    protected override onDestroy(): void
    {
        if (this.isConnected && isValid(this.machine))
        {
            this.disconnect();
        }
    }

    /** Called once, when the machine is ready. Listen to its events and show the first values here. */
    protected abstract connect(): void;

    /** Called when this part is destroyed. Stop listening to everything from connect. */
    protected abstract disconnect(): void;

    private connectToMachine(): void
    {
        this.machine = this.machine ?? this.findMachineAbove();
        if (!this.machine)
        {
            error(`SlotKit: "${this.node.name}" has no Slot Machine. Put it under one, or fill in its Machine field.`);
            return;
        }

        // The machine has already explained in the Console what is wrong
        if (!this.machine.isReady)
        {
            return;
        }
        this.isConnected = true;
        this.connect();
    }

    private findMachineAbove(): SlotMachine
    {
        let node: Node | null = this.node;
        while (node && !node.getComponent(SlotMachine))
        {
            node = node.parent;
        }
        return node?.getComponent(SlotMachine) as SlotMachine;
    }
}
