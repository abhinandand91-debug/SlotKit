using System;

namespace SlotKit
{
    /// <summary>The bet the player chose. The line bet is played on every payline.</summary>
    public sealed class Bet
    {
        private readonly MachineDefinition machine;
        private int lineBetIndex;

        public Bet(MachineDefinition machine)
        {
            this.machine = machine;
            lineBetIndex = machine.DefaultLineBetIndex;
        }

        public event Action Changed;

        public long LineBet
        {
            get
            {
                return machine.LineBets[lineBetIndex];
            }
        }

        public long TotalBet
        {
            get
            {
                return LineBet * machine.Paylines.Length;
            }
        }

        public bool CanIncrease
        {
            get
            {
                return lineBetIndex < machine.LineBets.Length - 1;
            }
        }

        public bool CanDecrease
        {
            get
            {
                return lineBetIndex > 0;
            }
        }

        public void Increase()
        {
            if (CanIncrease)
            {
                Select(lineBetIndex + 1);
            }
        }

        public void Decrease()
        {
            if (CanDecrease)
            {
                Select(lineBetIndex - 1);
            }
        }

        /// <summary>Chooses a bet by its place in the machine's LineBets.</summary>
        public void Select(int newIndex)
        {
            lineBetIndex = Math.Max(0, Math.Min(newIndex, machine.LineBets.Length - 1));
            Changed?.Invoke();
        }
    }
}
