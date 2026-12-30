using System.Collections;

namespace SlotKit
{
    /// <summary>
    /// Something the player watches or plays after the reels stop, such as winning lines or a bonus game.
    /// Add it with SlotMachine.AddWinStep. The machine waits until each step has finished.
    /// </summary>
    public interface IWinStep
    {
        /// <summary>Steps with a lower number go first.</summary>
        int Order { get; }

        /// <summary>Runs as a coroutine. End it straight away when there is nothing to show.</summary>
        IEnumerator Show(SpinContext context);
    }
}
