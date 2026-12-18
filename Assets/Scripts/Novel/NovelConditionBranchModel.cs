using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(NovelConditionBranchModel), menuName = "SOs/Novel/" + nameof(NovelConditionBranchModel))]
public class NovelConditionBranchModel : AbstractNovelGraphNodeModel
{
    public IReadOnlyList<BranchCase> Cases => cases;

    [Header("Cases, checked in order:")]
    [SerializeField] protected List<BranchCase> cases = new List<BranchCase>();
    [SerializeField] protected AbstractNovelGraphNodeModel fallbackModel = default;

    public AbstractNovelGraphNodeModel Resolve(IReadOnlyGameState state)
    {
        foreach (BranchCase branchCase in cases)
            if (Condition.AreAllMet(branchCase.Conditions, state))
                return branchCase.Target;

        return fallbackModel;
    }

    public override void Enter(INovelFlow flow)
        => flow.Redirect(Resolve(flow.State));

    [Serializable]
    public class BranchCase
    {
        public IReadOnlyList<Condition> Conditions => conditions;
        public AbstractNovelGraphNodeModel Target => target;

        [SerializeField] private List<Condition> conditions = new List<Condition>();
        [SerializeField] private AbstractNovelGraphNodeModel target = default;
    }
}
