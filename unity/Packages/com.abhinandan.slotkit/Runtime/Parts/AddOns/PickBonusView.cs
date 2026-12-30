using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows the bonus game and lets the player open the boxes.</summary>
    [AddComponentMenu("SlotKit/Add-ons/Pick Bonus View")]
    public sealed class PickBonusView : SlotPart, IWinStep
    {
        [SerializeField]
        private PickBonusAddOn pickBonus;

        [SerializeField, Tooltip("The panel with the boxes. It is hidden until the bonus game starts")]
        private GameObject panel;

        [SerializeField]
        private TMP_Text titleText;

        [SerializeField, Tooltip("At least as many as pickBonus.boxes in the machine file")]
        private PickBox[] boxes = new PickBox[0];

        [SerializeField, Min(0f), Tooltip("How long the result stays on the screen")]
        private float secondsForResult = 2f;

        private PickBonusRound round;
        private int picksUsed;
        private long prizeSoFar;

        public int Order
        {
            get
            {
                return 10;
            }
        }

        public void Setup(PickBonusAddOn addOn, GameObject boxPanel, TMP_Text title, PickBox[] pickBoxes)
        {
            pickBonus = addOn;
            panel = boxPanel;
            titleText = title;
            boxes = pickBoxes;
        }

        public IEnumerator Show(SpinContext context)
        {
            round = pickBonus.Feature != null ? pickBonus.Feature.Round : null;
            if (round == null)
            {
                yield break;
            }

            OpenPanel();
            while (this != null && picksUsed < round.Picks)
            {
                yield return null;
            }

            // The view may have been removed while the player was picking
            if (this == null)
            {
                yield break;
            }

            ShowMissedPrizes();
            titleText.text = $"YOU WON {CreditText.Format(prizeSoFar)}!";
            yield return new WaitForSeconds(secondsForResult);
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        protected override void Connect()
        {
            panel.SetActive(false);
            PickBonusSettings settings = Machine.Definition.PickBonus;
            if (settings != null && boxes.Length < settings.Boxes)
            {
                Debug.LogError($"SlotKit: \"{name}\" has {boxes.Length} boxes, but the machine file asks for {settings.Boxes}. The bonus game is not shown.", this);
                return;
            }

            foreach (PickBox box in boxes)
            {
                box.Pressed += OnBoxPressed;
            }

            Machine.AddWinStep(this);
        }

        protected override void Disconnect()
        {
            Machine.RemoveWinStep(this);
            foreach (PickBox box in boxes)
            {
                box.Pressed -= OnBoxPressed;
            }
        }

        private void OpenPanel()
        {
            picksUsed = 0;
            prizeSoFar = 0;
            for (int boxIndex = 0; boxIndex < boxes.Length; boxIndex++)
            {
                boxes[boxIndex].Close();
                boxes[boxIndex].gameObject.SetActive(boxIndex < round.Boxes);
            }

            panel.SetActive(true);
            ShowPicksLeft();
        }

        private void OnBoxPressed(PickBox box)
        {
            if (picksUsed >= round.Picks || box.IsOpen)
            {
                return;
            }

            long prize = round.PrizeOfPick(picksUsed);
            box.Open(prize, true);
            prizeSoFar += prize;
            picksUsed++;
            ShowPicksLeft();
        }

        private void ShowPicksLeft()
        {
            int picksLeft = round.Picks - picksUsed;
            titleText.text = picksLeft == 1 ? "PICK 1 MORE BOX" : $"PICK {picksLeft} BOXES";
        }

        private void ShowMissedPrizes()
        {
            int nextPrize = round.Picks;
            foreach (PickBox box in boxes)
            {
                if (box.IsOpen || nextPrize >= round.Boxes)
                {
                    continue;
                }

                box.Open(round.PrizeOfPick(nextPrize), false);
                nextPrize++;
            }
        }
    }
}
