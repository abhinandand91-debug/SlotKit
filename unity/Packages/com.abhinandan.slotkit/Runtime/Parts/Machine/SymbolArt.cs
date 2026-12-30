using System;
using UnityEngine;

namespace SlotKit
{
    /// <summary>How one symbol looks.</summary>
    [Serializable]
    public sealed class SymbolPicture
    {
        [Tooltip("The same id as in the machine file")]
        public string symbolId;

        public Sprite sprite;

        [Tooltip("Optional: a 3D model for 3D reels. It is used instead of the sprite")]
        public GameObject model;
    }

    /// <summary>
    /// The pictures of all symbols. Make a second one to give the same machine a new look.
    /// Create it with Assets > Create > SlotKit > Symbol Art.
    /// </summary>
    [CreateAssetMenu(menuName = "SlotKit/Symbol Art", fileName = "SymbolArt")]
    public sealed class SymbolArt : ScriptableObject
    {
        [SerializeField]
        private SymbolPicture[] pictures = new SymbolPicture[0];

        public void SetPictures(SymbolPicture[] newPictures)
        {
            pictures = newPictures;
        }

        /// <summary>The picture of this symbol, or null.</summary>
        public SymbolPicture Find(string symbolId)
        {
            foreach (SymbolPicture picture in pictures)
            {
                if (picture.symbolId == symbolId)
                {
                    return picture;
                }
            }

            return null;
        }
    }
}
