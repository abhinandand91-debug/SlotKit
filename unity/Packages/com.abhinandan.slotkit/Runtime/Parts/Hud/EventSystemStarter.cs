using UnityEngine;
using UnityEngine.EventSystems;

namespace SlotKit
{
    /// <summary>Unity's buttons only work when the scene has an Event System. This adds one if it is missing.</summary>
    [AddComponentMenu("SlotKit/Event System Starter")]
    public sealed class EventSystemStarter : MonoBehaviour
    {
        //--------- Unity Methods ------
        private void Start()
        {
            AddEventSystemIfMissing();
        }
        //--------- Unity Methods ------

        private static void AddEventSystemIfMissing()
        {
            if (EventSystem.current != null)
            {
                return;
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
#else
            Debug.LogWarning("SlotKit: this scene needs an Event System. Add one with GameObject > UI > Event System.");
#endif
        }
    }
}
