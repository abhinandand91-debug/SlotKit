import { type MachineDefinition } from '../machine/MachineDefinition';
import { Bet } from './Bet';
import { Wallet } from './Wallet';

/** One player at one machine: the credits and the chosen bet. */
export class GameSession
{
    public readonly wallet: Wallet;
    public readonly bet: Bet;

    public constructor(public readonly machine: MachineDefinition)
    {
        this.wallet = new Wallet(machine.startBalance);
        this.bet = new Bet(machine);
    }
}
