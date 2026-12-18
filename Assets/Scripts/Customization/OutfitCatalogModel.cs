using System;
using System.Collections.Generic;
using UnityEngine;

// The ready-made looks offered at the start. The saved outfit_id is an index into this list,
// so add new looks at the end.
[CreateAssetMenu(fileName = nameof(OutfitCatalogModel), menuName = "SOs/Customization/" + nameof(OutfitCatalogModel))]
public class OutfitCatalogModel : ScriptableObject
{
    public IReadOnlyList<Outfit> Outfits => outfits;

    [SerializeField] protected List<Outfit> outfits = new List<Outfit>();

    [Serializable]
    public class Outfit
    {
        public string Title => title;
        public string BodyAttachment => bodyAttachment;

        [SerializeField] private string title = default;
        [SerializeField] private string bodyAttachment = default;
    }
}
