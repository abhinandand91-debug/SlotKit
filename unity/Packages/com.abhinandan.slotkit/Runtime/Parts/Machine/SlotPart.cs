using UnityEngine;

namespace SlotKit
{
    /// <summary>
    /// The base class of every part. It finds the machine and connects to it when the game starts.
    /// To make your own part: write a class that extends SlotPart, listen to the machine's events in Connect,
    /// and stop listening in Disconnect.
    /// </summary>
    public abstract class SlotPart : MonoBehaviour
    {
        [SerializeField, Tooltip("Leave this empty to use the Slot Machine above this object in the Hierarchy")]
        private SlotMachine machine;

        private bool isConnected;

        protected SlotMachine Machine
        {
            get
            {
                return machine;
            }
        }

        //--------- Unity Methods ------
        private void Start()
        {
            ConnectToMachine();
        }

        private void OnDestroy()
        {
            if (isConnected)
            {
                Disconnect();
            }
        }
        //--------- Unity Methods ------

        /// <summary>Called once, when the machine is ready. Listen to its events and show the first values here.</summary>
        protected abstract void Connect();

        /// <summary>Called when this part is destroyed. Stop listening to everything from Connect.</summary>
        protected abstract void Disconnect();

        private void ConnectToMachine()
        {
            if (machine == null)
            {
                machine = GetComponentInParent<SlotMachine>();
            }

            if (machine == null)
            {
                Debug.LogError($"SlotKit: \"{name}\" has no Slot Machine. Put it under one, or fill in its Machine field.", this);
                return;
            }

            // The machine has already explained in the Console what is wrong
            if (!machine.IsReady)
            {
                return;
            }

            isConnected = true;
            Connect();
        }
    }
}
