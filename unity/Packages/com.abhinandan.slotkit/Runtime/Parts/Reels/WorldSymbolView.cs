using System.Collections.Generic;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Shows a symbol in the 3D world: its model when it has one, otherwise its sprite.</summary>
    [AddComponentMenu("SlotKit/World Symbol View")]
    public sealed class WorldSymbolView : SymbolView
    {
        [SerializeField]
        private SpriteRenderer spriteRenderer;

        // Each model is created once and then switched on and off
        private readonly Dictionary<string, GameObject> modelBySymbolId = new Dictionary<string, GameObject>();
        private GameObject shownModel;

        public void Setup(SpriteRenderer symbolRenderer)
        {
            spriteRenderer = symbolRenderer;
        }

        public override void Show(SymbolPicture picture)
        {
            if (shownModel != null)
            {
                shownModel.SetActive(false);
                shownModel = null;
            }

            spriteRenderer.enabled = picture.model == null;
            if (picture.model == null)
            {
                spriteRenderer.sprite = picture.sprite;
                return;
            }

            shownModel = FindOrCreateModel(picture);
            shownModel.SetActive(true);
        }

        private GameObject FindOrCreateModel(SymbolPicture picture)
        {
            if (!modelBySymbolId.TryGetValue(picture.symbolId, out GameObject model))
            {
                model = Instantiate(picture.model, transform);
                modelBySymbolId.Add(picture.symbolId, model);
            }

            return model;
        }
    }
}
