using UnityEngine;
using UnityEngine.UI;

namespace SlotKit
{
    /// <summary>Asks the machine to spin. The button is off while the machine is busy.</summary>
    [AddComponentMenu("SlotKit/Spin Button")]
    public sealed class SpinButton : SlotPart
    {
        [SerializeField]
        private Button button;

        public void Setup(Button spinButton)
        {
            button = spinButton;
        }

        protected override void Connect()
        {
            button.onClick.AddListener(Machine.RequestSpin);
            Machine.BusyChanged += Refresh;
            Refresh();
        }

        protected override void Disconnect()
        {
            button.onClick.RemoveListener(Machine.RequestSpin);
            Machine.BusyChanged -= Refresh;
        }

        private void Refresh()
        {
            button.interactable = !Machine.IsBusy;
        }
    }
}
