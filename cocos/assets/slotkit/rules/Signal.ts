/** An event that other code can listen to. C# has events built in; TypeScript needs this small class. */
export class Signal<Values extends unknown[] = []>
{
    private listeners: { callback: (...values: Values) => void; owner: unknown }[] = [];

    /** Calls the callback on every emit. The owner is used as `this` and to remove the callback later. */
    public on(callback: (...values: Values) => void, owner: unknown): void
    {
        this.listeners.push({ callback, owner });
    }

    /** Removes every callback of this owner. */
    public off(owner: unknown): void
    {
        this.listeners = this.listeners.filter(listener => listener.owner !== owner);
    }

    public emit(...values: Values): void
    {
        for (const listener of this.listeners.slice())
        {
            listener.callback.apply(listener.owner, values);
        }
    }
}
