namespace SlotKit
{
    /// <summary>One spin on its way through the game. Features read it and may change it.</summary>
    public sealed class SpinContext
    {
        public SpinContext(MachineDefinition machine, long lineBet)
        {
            Machine = machine;
            LineBet = lineBet;
        }

        public MachineDefinition Machine { get; }
        public long LineBet { get; set; }

        public long TotalBet
        {
            get
            {
                return LineBet * Machine.Paylines.Length;
            }
        }

        /// <summary>A free spin takes no credits.</summary>
        public bool IsFreeSpin { get; set; }

        /// <summary>Why the spin may not start, in words for the player. Null when it may.</summary>
        public string RejectionReason { get; set; }

        /// <summary>The result. It is null until the spin has been accepted.</summary>
        public SpinOutcome Outcome { get; set; }

        /// <summary>Set to true to start the next spin without the player pressing the button.</summary>
        public bool SpinAgain { get; set; }
    }
}
