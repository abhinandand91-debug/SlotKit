import { Signal } from '../Signal';

/** The player's credits. */
export class Wallet
{
    public readonly changed = new Signal<[balance: number]>();
    private credits: number;

    public constructor(balance: number)
    {
        this.credits = Math.max(0, balance);
    }

    public get balance(): number
    {
        return this.credits;
    }

    /** Takes the credits and returns true, or changes nothing and returns false when there are too few. */
    public tryTake(amount: number): boolean
    {
        if (amount < 0 || amount > this.credits)
        {
            return false;
        }
        this.credits -= amount;
        this.changed.emit(this.credits);
        return true;
    }

    public add(amount: number): void
    {
        if (amount <= 0)
        {
            return;
        }
        this.credits += amount;
        this.changed.emit(this.credits);
    }
}
