using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit
{
    /// <summary>One box of the bonus game. PickBonusView decides what is inside.</summary>
    [AddComponentMenu("SlotKit/Add-ons/Pick Box")]
    public sealed class PickBox : MonoBehaviour
    {
        private static readonly Color ClosedColor = Color.white;
        private static readonly Color OpenedColor = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color PrizeColor = Color.white;
        private static readonly Color MissedPrizeColor = new Color(1f, 1f, 1f, 0.45f);

        [SerializeField]
        private Button button;

        [SerializeField]
        private Image picture;

        [SerializeField]
        private TMP_Text prizeText;

        /// <summary>The player pressed this box.</summary>
        public event Action<PickBox> Pressed;

        public bool IsOpen { get; private set; }

        //--------- Unity Methods ------
        private void OnEnable()
        {
            button.onClick.AddListener(OnPressed);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(OnPressed);
        }
        //--------- Unity Methods ------

        public void Setup(Button boxButton, Image boxPicture, TMP_Text text)
        {
            button = boxButton;
            picture = boxPicture;
            prizeText = text;
        }

        public void Close()
        {
            IsOpen = false;
            button.interactable = true;
            picture.color = ClosedColor;
            prizeText.text = "";
        }

        /// <summary>Shows the prize. A prize the player did not pick is shown faintly.</summary>
        public void Open(long prize, bool isPicked)
        {
            IsOpen = true;
            button.interactable = false;
            picture.color = OpenedColor;
            prizeText.color = isPicked ? PrizeColor : MissedPrizeColor;
            prizeText.text = CreditText.Format(prize);
        }

        private void OnPressed()
        {
            Pressed?.Invoke(this);
        }
    }
}
