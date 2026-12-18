using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(NovelItemChoiceableModel), menuName = "SOs/Novel/" + nameof(NovelItemChoiceableModel))]
public class NovelItemChoiceableModel : AbstractNovelItemModel
{
    public IReadOnlyList<NovelChoice> Choices => choices;

    [Header("Choices:")]
    [SerializeField] protected List<NovelChoice> choices = new List<NovelChoice>();

    public List<NovelChoice> GetAvailableChoices(IReadOnlyGameState state)
        => choices.FindAll(choice => choice.IsAvailable(state));

    public override void Enter(INovelFlow flow)
        => flow.ShowChoices(this, GetAvailableChoices(flow.State));
}
