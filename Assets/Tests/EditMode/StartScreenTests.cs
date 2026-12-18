using NUnit.Framework;
using Spine.Unity;
using UnityEditor;

public class StartScreenTests
{
    [Test]
    public void NewGameRequest_IsReadOnce_AndReplacesContinue()
    {
        LaunchRequest.RequestContinue();
        LaunchRequest.RequestNewGame(new NewGameSettings("Алия", 1, 2));

        Assert.IsFalse(LaunchRequest.ConsumeContinue());
        Assert.AreEqual("Алия", LaunchRequest.ConsumeNewGame().PlayerName);
        Assert.IsNull(LaunchRequest.ConsumeNewGame());
    }

    [Test]
    public void EveryOutfit_ExistsInTheCharacterArt()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<OutfitCatalogModel>("Assets/Resources/SOs/Customization/OutfitCatalog.asset");
        var skeleton = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/Sprites/Aika/res-04/skeleton_SkeletonData.asset").GetSkeletonData(false);
        int slot = skeleton.FindSlot("Dress").Index;

        Assert.IsNotEmpty(catalog.Outfits);

        foreach (OutfitCatalogModel.Outfit outfit in catalog.Outfits)
            Assert.IsNotNull(skeleton.DefaultSkin.GetAttachment(slot, outfit.BodyAttachment), outfit.BodyAttachment);
    }
}
