using System.Collections.Generic;

// What a story node can ask for when it is entered, so the controller never has to check node types.
public interface INovelFlow
{
    IReadOnlyGameState State { get; }

    void Apply(IReadOnlyList<Effect> effects);
    void ShowLine(AbstractNovelItemModel line, AbstractNovelGraphNodeModel next);
    void ShowChoices(AbstractNovelItemModel line, IReadOnlyList<NovelChoice> choices);
    void ShowChapter(NovelChapterTransitionModel chapter);

    // Moves on to another node without showing anything.
    void Redirect(AbstractNovelGraphNodeModel next);
}
