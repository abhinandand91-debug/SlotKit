using System;

namespace SlotKit
{
    /// <summary>The player's credits.</summary>
    public sealed class Wallet
    {
        public Wallet(long balance)
        {
            Balance = Math.Max(0, balance);
        }

        public event Action<long> Changed;

        public long Balance { get; private set; }

        /// <summary>Takes the credits and returns true, or changes nothing and returns false when there are too few.</summary>
        public bool TryTake(long amount)
        {
            if (amount < 0 || amount > Balance)
            {
                return false;
            }

            Balance -= amount;
            Changed?.Invoke(Balance);
            return true;
        }

        public void Add(long amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Balance += amount;
            Changed?.Invoke(Balance);
        }
    }
}
