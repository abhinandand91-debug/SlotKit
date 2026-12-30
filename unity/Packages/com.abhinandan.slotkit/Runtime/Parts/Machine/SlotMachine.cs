using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SlotKit
{
    /// <summary>
    /// The heart of the game. It reads the machine file, starts the reels and tells the other parts what happens.
    /// It does not draw anything and does not know which parts exist, so parts can be added or removed freely.
    ///
    /// The order of events in one spin:
    /// SpinStarted, ReelStopped (once for each reel), WinPaid, the win steps, WinShown.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [AddComponentMenu("SlotKit/Slot Machine")]
    public sealed class SlotMachine : MonoBehaviour
    {
        [SerializeField, Tooltip("The JSON file with the reels, symbols, pays and bets")]
        private TextAsset machineFile;

        [SerializeField, Tooltip("The pictures of the symbols")]
        private SymbolArt symbolArt;

        [SerializeField, Tooltip("The reels from left to right")]
        private ReelView[] reels = new ReelView[0];

        [Header("Timing in seconds")]
        [SerializeField, Min(0f), Tooltip("How long the first reel turns at full speed")]
        private float firstReelTime = 0.6f;

        [SerializeField, Min(0f), Tooltip("How much longer each next reel turns")]
        private float extraTimePerReel = 0.25f;

        [SerializeField, Min(0f), Tooltip("The pause before a spin that starts by itself, such as a free spin")]
        private float pauseBeforeNextSpin = 0.6f;

        private readonly List<IWinStep> winSteps = new List<IWinStep>();
        private SpinEngine engine;
        private SpinFlow flow;
        private int movingReels;
        private bool startsNextSpinItself;

        /// <summary>The bet is taken, the result is decided and the reels start.</summary>
        public event Action<SpinContext> SpinStarted;

        /// <summary>The spin could not start. The text says why, for example "Not enough credits".</summary>
        public event Action<string> SpinRefused;

        /// <summary>One reel has stopped. The number is the reel; 0 is the left one.</summary>
        public event Action<int> ReelStopped;

        /// <summary>All reels have stopped and the win is in the wallet.</summary>
        public event Action<SpinContext> WinPaid;

        /// <summary>The player has seen everything this spin won.</summary>
        public event Action<SpinContext> WinShown;

        /// <summary>IsBusy has changed.</summary>
        public event Action BusyChanged;

        /// <summary>False when the setup has a mistake. The Console then says what to fix.</summary>
        public bool IsReady { get; private set; }

        public MachineDefinition Definition { get; private set; }
        public GameSession Session { get; private set; }

        /// <summary>The random numbers of this machine. Add-ons use it too, so tests can repeat a whole game.</summary>
        public IRandom Random { get; private set; }

        public TextAsset MachineFileAsset
        {
            get
            {
                return machineFile;
            }
        }

        /// <summary>True from the start of a spin until the player may press the button again.</summary>
        public bool IsBusy
        {
            get
            {
                return !IsReady || flow.State != SpinState.Idle || startsNextSpinItself;
            }
        }

        //--------- Unity Methods ------
        private void Awake()
        {
            List<string> problems = FindProblems();
            if (problems.Count > 0)
            {
                Debug.LogError($"SlotKit: \"{name}\" cannot start.\n- " + string.Join("\n- ", problems), this);
                return;
            }

            StartNewGame(new SeededRandom());
        }

        private void OnEnable()
        {
            ContinueAfterPause();
        }

        private void OnDestroy()
        {
            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                if (reels[reelIndex] != null)
                {
                    reels[reelIndex].Stopped -= OnReelStopped;
                }
            }
        }
        //--------- Unity Methods ------

        /// <summary>Sets the references from code. In the editor you can simply drag them in.</summary>
        public void Setup(TextAsset file, SymbolArt art, ReelView[] reelViews)
        {
            machineFile = file;
            symbolArt = art;
            reels = reelViews;
        }

        /// <summary>Starts a spin. Nothing happens while another spin is running.</summary>
        public void RequestSpin()
        {
            if (!IsBusy)
            {
                StartSpin();
            }
        }

        /// <summary>Adds rules, for example free spins. Add-ons call this when the game starts.</summary>
        public void AddFeature(SlotFeature feature)
        {
            flow.Features.Add(feature);
        }

        public void AddWinStep(IWinStep step)
        {
            winSteps.Add(step);
            winSteps.Sort((left, right) => left.Order.CompareTo(right.Order));
        }

        public void RemoveWinStep(IWinStep step)
        {
            winSteps.Remove(step);
        }

        /// <summary>The object that shows the symbol at this place in the window.</summary>
        public SymbolView SymbolAt(GridPosition position)
        {
            return reels[position.Reel].SymbolAtRow(position.Row);
        }

        /// <summary>For testing: the next spin stops here instead of at random.</summary>
        public void ForceNextStops(params int[] stops)
        {
            engine.ForceNextStops(stops);
        }

        /// <summary>Everything that stops this machine from working. An empty list means it is fine.</summary>
        public List<string> FindProblems()
        {
            if (!MachineFile.TryRead(machineFile, out MachineDefinition machine, out List<string> problems))
            {
                return problems;
            }

            FindReelProblems(machine, problems);
            FindArtProblems(machine, problems);
            return problems;
        }

        private void FindReelProblems(MachineDefinition machine, List<string> problems)
        {
            if (reels.Length != machine.Reels)
            {
                problems.Add($"The machine file has {machine.Reels} reels, but the Reels list has {reels.Length}.");
            }

            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                if (reels[reelIndex] == null)
                {
                    problems.Add($"Place {reelIndex + 1} in the Reels list is empty.");
                }
                else if (reels[reelIndex].SymbolViewCount < machine.Rows + ReelView.SpareSymbols)
                {
                    problems.Add($"Reel {reelIndex + 1} needs {machine.Rows + ReelView.SpareSymbols} symbol views: one for each row and {ReelView.SpareSymbols} spare ones.");
                }
            }
        }

        private void FindArtProblems(MachineDefinition machine, List<string> problems)
        {
            if (symbolArt == null)
            {
                problems.Add("No Symbol Art is chosen.");
                return;
            }

            foreach (SymbolDefinition symbol in machine.Symbols)
            {
                SymbolPicture picture = symbolArt.Find(symbol.Id);
                if (picture == null || (picture.sprite == null && picture.model == null))
                {
                    problems.Add($"{symbolArt.name} has no picture for the symbol \"{symbol.Id}\".");
                }
            }
        }

        private void StartNewGame(IRandom random)
        {
            MachineFile.TryRead(machineFile, out MachineDefinition machine, out _);
            Definition = machine;
            Random = random;
            Session = new GameSession(machine);
            engine = new SpinEngine(machine, random);
            flow = new SpinFlow(Session, engine);
            LoadReels();
            IsReady = true;
        }

        private void LoadReels()
        {
            var pictures = new SymbolPicture[Definition.Symbols.Length];
            for (int symbolIndex = 0; symbolIndex < pictures.Length; symbolIndex++)
            {
                pictures[symbolIndex] = symbolArt.Find(Definition.Symbols[symbolIndex].Id);
            }

            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                int[] strip = Definition.ReelStrips[reelIndex];
                reels[reelIndex].Load(reelIndex, strip, pictures, Random.Next(strip.Length));
                reels[reelIndex].Stopped += OnReelStopped;
            }
        }

        private void StartSpin()
        {
            startsNextSpinItself = false;
            SpinContext context = flow.RequestSpin();
            if (context.RejectionReason != null)
            {
                BusyChanged?.Invoke();
                SpinRefused?.Invoke(context.RejectionReason);
                return;
            }

            movingReels = reels.Length;
            for (int reelIndex = 0; reelIndex < reels.Length; reelIndex++)
            {
                reels[reelIndex].Spin(context.Outcome.Stops[reelIndex], firstReelTime + extraTimePerReel * reelIndex);
            }

            BusyChanged?.Invoke();
            SpinStarted?.Invoke(context);
        }

        private void OnReelStopped(int reelIndex)
        {
            ReelStopped?.Invoke(reelIndex);
            movingReels--;
            if (movingReels > 0)
            {
                return;
            }

            flow.PayWin();
            WinPaid?.Invoke(flow.Current);
            StartCoroutine(ShowWin());
        }

        private IEnumerator ShowWin()
        {
            SpinContext context = flow.Current;
            // A copy, because a part may be removed while its win is showing
            foreach (IWinStep step in winSteps.ToArray())
            {
                yield return step.Show(context);
            }

            flow.Finish();
            startsNextSpinItself = context.SpinAgain;
            WinShown?.Invoke(context);
            BusyChanged?.Invoke();
            if (startsNextSpinItself)
            {
                yield return SpinAfterPause();
            }
        }

        private IEnumerator SpinAfterPause()
        {
            yield return new WaitForSeconds(pauseBeforeNextSpin);
            StartSpin();
        }

        // Unity stops coroutines when an object is switched off. This continues the game when it is switched on again.
        private void ContinueAfterPause()
        {
            if (!IsReady)
            {
                return;
            }

            if (flow.State == SpinState.ShowingWin)
            {
                StartCoroutine(ShowWin());
            }
            else if (startsNextSpinItself)
            {
                StartCoroutine(SpinAfterPause());
            }
        }
    }
}
