const VALUES_IN_UINT = 4294967296;

/** Where every random decision comes from. Tests can replace it to get the spins they want. */
export interface IRandom
{
    /** A whole number from 0 up to, but not including, maxExclusive. */
    next(maxExclusive: number): number;
}

/**
 * A small random generator (mulberry32). The same seed gives the same spins in Unity and in Cocos.
 * It is meant for play-money games only: it is not safe for games with real money.
 */
export class SeededRandom implements IRandom
{
    private state: number;

    /** Without a seed the spins are different every time. Give a seed in tests. */
    public constructor(seed: number = Math.floor(Math.random() * VALUES_IN_UINT))
    {
        this.state = seed >>> 0;
    }

    public next(maxExclusive: number): number
    {
        return Math.floor(this.nextFraction() * maxExclusive);
    }

    // The steps of the mulberry32 algorithm. `>>> 0` keeps the numbers whole and positive, like C#'s uint.
    private nextFraction(): number
    {
        this.state = (this.state + 0x6d2b79f5) >>> 0;
        let mixed = this.state;
        mixed = Math.imul(mixed ^ (mixed >>> 15), mixed | 1);
        mixed ^= mixed + Math.imul(mixed ^ (mixed >>> 7), mixed | 61);
        return ((mixed ^ (mixed >>> 14)) >>> 0) / VALUES_IN_UINT;
    }
}
