using UnityEngine;

public class ButtonSaveGame : AbstractActionButton
{
    [SerializeField] protected NovelController controller = default;
    [SerializeField] protected SaveFeedbackView feedback = default;

    protected override void OnClicked()
    {
        if (controller == null || feedback == null)
        {
            Debug.LogError("ButtonSaveGame is missing its controller or feedback view.", this);
            return;
        }

        if (controller.SaveGame())
            feedback.ShowSaved();
    }
}
