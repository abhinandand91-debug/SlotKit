using System;

namespace SlotKit
{
    /// <summary>Where every random decision comes from. Tests can replace it to get the spins they want.</summary>
    public interface IRandom
    {
        /// <summary>A whole number from 0 up to, but not including, maxExclusive.</summary>
        int Next(int maxExclusive);
    }

    /// <summary>
    /// A small random generator (mulberry32). The same seed gives the same spins in Unity and in Cocos.
    /// It is meant for play-money games only: it is not safe for games with real money.
    /// </summary>
    public sealed class SeededRandom : IRandom
    {
        private const double ValuesInUint = 4294967296.0;

        private uint state;

        /// <summary>Different spins every time.</summary>
        public SeededRandom() : this((uint)Guid.NewGuid().GetHashCode())
        {
        }

        /// <summary>The same spins every time, for tests.</summary>
        public SeededRandom(uint seed)
        {
            state = seed;
        }

        public int Next(int maxExclusive)
        {
            return (int)(NextFraction() * maxExclusive);
        }

        // The steps of the mulberry32 algorithm. Overflow is part of it, so the numbers are allowed to wrap.
        private double NextFraction()
        {
            unchecked
            {
                state += 0x6D2B79F5u;
                uint mixed = state;
                mixed = (mixed ^ (mixed >> 15)) * (mixed | 1u);
                mixed ^= mixed + (mixed ^ (mixed >> 7)) * (mixed | 61u);
                return (mixed ^ (mixed >> 14)) / ValuesInUint;
            }
        }
    }
}
