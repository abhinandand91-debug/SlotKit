using System;

namespace SlotKit
{
    public enum SpinState
    {
        /// <summary>Waiting for the player.</summary>
        Idle,
        /// <summary>The result is decided and the reels are turning.</summary>
        Spinning,
        /// <summary>The win is paid and is being shown.</summary>
        ShowingWin,
    }

    /// <summary>
    /// Takes one spin from the bet to the payout: Idle, Spinning, ShowingWin and back to Idle.
    /// The screen calls the three methods; this class makes sure they only work in the right order.
    /// </summary>
    public sealed class SpinFlow
    {
        private const string NotEnoughCredits = "Not enough credits";

        private readonly GameSession session;
        private readonly SpinEngine engine;

        public SpinFlow(GameSession session, SpinEngine engine)
        {
            this.session = session;
            this.engine = engine;
        }

        public FeatureList Features { get; } = new FeatureList();
        public SpinState State { get; private set; } = SpinState.Idle;

        /// <summary>The spin that is running, or null.</summary>
        public SpinContext Current { get; private set; }

        /// <summary>
        /// Step 1: takes the bet and decides the result. Returns null when the flow is busy.
        /// When the spin is refused, the returned context has a RejectionReason and nothing has changed.
        /// </summary>
        public SpinContext RequestSpin()
        {
            if (State != SpinState.Idle)
            {
                return null;
            }

            var context = new SpinContext(session.Machine, session.Bet.LineBet);
            Features.SpinRequested(context);
            if (context.RejectionReason == null && !context.IsFreeSpin && !session.Wallet.TryTake(context.TotalBet))
            {
                context.RejectionReason = NotEnoughCredits;
            }

            if (context.RejectionReason != null)
            {
                return context;
            }

            Features.SpinAccepted(context);
            context.Outcome = engine.Spin(context.LineBet);
            Features.OutcomeDecided(context);

            Current = context;
            State = SpinState.Spinning;
            return context;
        }

        /// <summary>Step 2: call this when all reels have stopped. It pays the win.</summary>
        public void PayWin()
        {
            CheckState(SpinState.Spinning);
            session.Wallet.Add(Current.Outcome.TotalWin);
            Features.WinPaid(Current);
            State = SpinState.ShowingWin;
        }

        /// <summary>Step 3: call this when the win has been shown. The next spin may start.</summary>
        public void Finish()
        {
            CheckState(SpinState.ShowingWin);
            Current = null;
            State = SpinState.Idle;
        }

        private void CheckState(SpinState expected)
        {
            if (State != expected)
            {
                throw new InvalidOperationException($"The spin is {State}, but this step needs it to be {expected}.");
            }
        }
    }
}
