using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows one symbol. The reel reuses a few of these for its whole strip.</summary>
    public abstract class SymbolView : MonoBehaviour
    {
        private const float PulsesPerSecond = 1.6f;
        private const float PulseSize = 0.12f;

        private bool isHighlighted;
        private float highlightTime;

        //--------- Unity Methods ------
        private void Update()
        {
            if (isHighlighted)
            {
                Pulse(Time.deltaTime);
            }
        }
        //--------- Unity Methods ------

        /// <summary>Changes the picture.</summary>
        public abstract void Show(SymbolPicture picture);

        /// <summary>A highlighted symbol grows and shrinks to show that it won.</summary>
        public void SetHighlighted(bool highlighted)
        {
            isHighlighted = highlighted;
            highlightTime = 0f;
            transform.localScale = Vector3.one;
        }

        private void Pulse(float seconds)
        {
            highlightTime += seconds;
            float growth = 0.5f - 0.5f * Mathf.Cos(highlightTime * PulsesPerSecond * 2f * Mathf.PI);
            transform.localScale = Vector3.one * (1f + PulseSize * growth);
        }
    }
}
