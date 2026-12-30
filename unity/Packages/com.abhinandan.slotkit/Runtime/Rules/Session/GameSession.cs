namespace SlotKit
{
    /// <summary>One player at one machine: the credits and the chosen bet.</summary>
    public sealed class GameSession
    {
        public GameSession(MachineDefinition machine)
        {
            Machine = machine;
            Wallet = new Wallet(machine.StartBalance);
            Bet = new Bet(machine);
        }

        public MachineDefinition Machine { get; }
        public Wallet Wallet { get; }
        public Bet Bet { get; }
    }
}
