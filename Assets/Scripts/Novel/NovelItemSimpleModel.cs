using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(NovelItemSimpleModel), menuName = "SOs/Novel/" + nameof(NovelItemSimpleModel))]
public class NovelItemSimpleModel : AbstractNovelItemModel
{
    [Space, Header("Next Speach Model:")]
    [SerializeField] protected AbstractNovelGraphNodeModel nextModel = default;

    [Tooltip("When set, the chapter transition is shown instead of the next model.")]
    [SerializeField] protected NovelChapterTransitionModel chapterTransitionModel = default;

    [Space, Header("Applied when this line is shown:")]
    [SerializeField] protected List<Effect> effects = new List<Effect>();

    public override void Enter(INovelFlow flow)
    {
        flow.Apply(effects);
        flow.ShowLine(this, chapterTransitionModel != null ? chapterTransitionModel : nextModel);
    }
}
