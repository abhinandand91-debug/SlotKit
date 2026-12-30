using System;
using UnityEngine;

namespace SlotKit
{
    /// <summary>
    /// One reel. This base class turns the strip and stops it at the right symbol.
    /// FlatReelView and DrumReelView only decide where each symbol is placed.
    /// </summary>
    public abstract class ReelView : MonoBehaviour
    {
        /// <summary>A reel needs one hidden symbol above the window and one below it.</summary>
        public const int SpareSymbols = 2;

        [SerializeField, Tooltip("One for each row, and 2 spare ones")]
        private SymbolView[] symbolViews = new SymbolView[0];

        [SerializeField, Min(1f)]
        private float rowsPerSecond = 22f;

        private int reelIndex;
        private int[] strip;
        private SymbolPicture[] pictures;
        private ReelMotion motion;
        private int previousStop;
        private int stop;

        // The strip position that each view shows now, so a picture only changes when it has to
        private int[] shownPositions;

        /// <summary>The reel has stopped. Gives the number of the reel.</summary>
        public event Action<int> Stopped;

        public int SymbolViewCount
        {
            get
            {
                return symbolViews.Length;
            }
        }

        protected int RowCount
        {
            get
            {
                return symbolViews.Length - SpareSymbols;
            }
        }

        //--------- Unity Methods ------
        private void Update()
        {
            if (motion != null && motion.IsMoving)
            {
                Turn(Time.deltaTime);
            }
        }
        //--------- Unity Methods ------

        public void Setup(SymbolView[] views)
        {
            symbolViews = views;
        }

        /// <summary>Gives the reel its strip and shows it at this stop. Pictures are in the order of the symbols.</summary>
        public void Load(int index, int[] symbolStrip, SymbolPicture[] symbolPictures, int startStop)
        {
            reelIndex = index;
            strip = symbolStrip;
            pictures = symbolPictures;
            stop = startStop;
            motion = new ReelMotion(rowsPerSecond);
            shownPositions = new int[symbolViews.Length];
            Array.Fill(shownPositions, -1);
            PlaceSymbols();
        }

        public void Spin(int newStop, float secondsAtFullSpeed)
        {
            previousStop = stop;
            stop = newStop;
            motion.Start(secondsAtFullSpeed);
        }

        /// <summary>The view that shows this row; 0 is the top row. Only use it while the reel stands still.</summary>
        public SymbolView SymbolAtRow(int row)
        {
            return symbolViews[Wrap(row, symbolViews.Length)];
        }

        /// <summary>Puts a symbol at its place. Row 0 is the top row; the row can be a fraction or outside the window.</summary>
        protected abstract void Place(Transform symbol, float row);

        private void Turn(float seconds)
        {
            motion.Advance(seconds);
            PlaceSymbols();
            if (!motion.IsMoving)
            {
                Stopped?.Invoke(reelIndex);
            }
        }

        // The whole spin is one long column of symbols. It ends at line 0, which is the top row of the result.
        // RowsLeft says which line of the column is at the top of the window now.
        private void PlaceSymbols()
        {
            int lineAboveWindow = Mathf.FloorToInt(motion.RowsLeft) - 1;
            for (int offset = 0; offset < symbolViews.Length; offset++)
            {
                int line = lineAboveWindow + offset;
                int viewIndex = Wrap(line, symbolViews.Length);
                Place(symbolViews[viewIndex].transform, line - motion.RowsLeft);
                ShowPicture(viewIndex, StripPositionOf(line));
            }
        }

        // The column starts with the symbols of the previous stop, so nothing jumps when the reel starts.
        // All lines before that already belong to the new stop.
        private int StripPositionOf(int line)
        {
            int previousTopLine = motion.RowsInSpin;
            if (motion.IsMoving && line >= previousTopLine)
            {
                return Wrap(previousStop + line - previousTopLine, strip.Length);
            }

            return Wrap(stop + line, strip.Length);
        }

        private void ShowPicture(int viewIndex, int stripPosition)
        {
            if (shownPositions[viewIndex] == stripPosition)
            {
                return;
            }

            shownPositions[viewIndex] = stripPosition;
            symbolViews[viewIndex].Show(pictures[strip[stripPosition]]);
        }

        // Like %, but the result is never negative: Wrap(-1, 5) is 4
        private static int Wrap(int value, int length)
        {
            return (value % length + length) % length;
        }
    }
}
