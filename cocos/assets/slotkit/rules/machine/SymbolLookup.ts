/** Finds the number of a symbol by its id while a machine file is read, and reports unknown ids. */
export class SymbolLookup
{
    private readonly indexById = new Map<string, number>();

    public constructor(private readonly problems: string[]) {}

    public add(id: string, symbolIndex: number): void
    {
        if (!id)
        {
            this.problems.push(`Symbol ${symbolIndex + 1} has no id.`);
        }
        else if (this.indexById.has(id))
        {
            this.problems.push(`Two symbols have the id "${id}".`);
        }
        else
        {
            this.indexById.set(id, symbolIndex);
        }
    }

    /** Returns the symbol's index. An unknown id is reported together with the place that uses it. */
    public find(id: string, usedBy: string): number
    {
        const symbolIndex = this.indexById.get(id);
        if (symbolIndex === undefined)
        {
            this.problems.push(`${usedBy} uses the symbol "${id}", which is not in the symbols list.`);
            return 0;
        }
        return symbolIndex;
    }
}
