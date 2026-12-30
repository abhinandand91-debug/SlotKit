using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows the wins one after another: the winning symbols pulse and a line connects them.</summary>
    [AddComponentMenu("SlotKit/Win Presenter")]
    public sealed class WinPresenter : SlotPart, IWinStep
    {
        [SerializeField, Tooltip("Optional: draws a line through the winning symbols")]
        private PaylineView paylineView;

        [SerializeField, Min(0f)]
        private float secondsPerWin = 0.8f;

        [SerializeField, Min(1), Tooltip("With many wins, only the best ones are shown. All of them are paid")]
        private int maximumLines = 4;

        private readonly List<LineWin> bestLines = new List<LineWin>();

        public int Order
        {
            get
            {
                return 0;
            }
        }

        public void Setup(PaylineView view)
        {
            paylineView = view;
        }

        public IEnumerator Show(SpinContext context)
        {
            SpinOutcome outcome = context.Outcome;
            foreach (ExtraWin extraWin in outcome.ExtraWins)
            {
                yield return ShowSymbols(extraWin.Positions, false);
            }

            if (outcome.ScatterWin != null)
            {
                yield return ShowSymbols(outcome.ScatterWin.Positions, false);
            }

            ChooseBestLines(outcome.LineWins);
            foreach (LineWin lineWin in bestLines)
            {
                yield return ShowSymbols(lineWin.Positions, true);
            }
        }

        protected override void Connect()
        {
            Machine.AddWinStep(this);
        }

        protected override void Disconnect()
        {
            Machine.RemoveWinStep(this);
        }

        private void ChooseBestLines(List<LineWin> lineWins)
        {
            bestLines.Clear();
            bestLines.AddRange(lineWins);
            bestLines.Sort((left, right) => right.Amount.CompareTo(left.Amount));
            if (bestLines.Count > maximumLines)
            {
                bestLines.RemoveRange(maximumLines, bestLines.Count - maximumLines);
            }
        }

        private IEnumerator ShowSymbols(List<GridPosition> positions, bool withLine)
        {
            SetHighlighted(positions, true);
            if (withLine && paylineView != null)
            {
                paylineView.ShowLine(positions);
            }

            yield return new WaitForSeconds(secondsPerWin);

            SetHighlighted(positions, false);
            if (paylineView != null)
            {
                paylineView.Hide();
            }
        }

        private void SetHighlighted(List<GridPosition> positions, bool highlighted)
        {
            foreach (GridPosition position in positions)
            {
                Machine.SymbolAt(position).SetHighlighted(highlighted);
            }
        }
    }
}
