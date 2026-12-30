/** What a symbol does when it lands. */
export enum SymbolKind
{
    /** Pays on a payline, from the left reel to the right. */
    Regular,
    /** Replaces any regular symbol on a payline. */
    Wild,
    /** Pays wherever it lands; it does not need a payline. */
    Scatter,
    /** Pays nothing by itself. Add-ons look for it, for example a jackpot symbol. */
    Special,
}

/** One symbol of a machine and what it pays. */
export class SymbolDefinition
{
    public constructor(
        /** The symbol's name in the machine file. The picture is found by the same name. */
        public readonly id: string,
        public readonly kind: SymbolKind,
        private readonly multiplierByMatches: Map<number, number>,
    ) {}

    /**
     * How many times the bet this many matching symbols pay, or 0.
     * Scatters multiply the total bet; all other symbols multiply the line bet.
     */
    public multiplierFor(matches: number): number
    {
        return this.multiplierByMatches.get(matches) ?? 0;
    }
}
