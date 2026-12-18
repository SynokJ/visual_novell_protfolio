using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonContinueGame : AbstractActionButton
{
    [SerializeField] protected string scenename = default;

    private readonly IGameSaveStorage storage = new PlayerPrefsGameSaveStorage();

    protected override void OnEnable()
    {
        base.OnEnable();
        button.interactable = storage.HasSave;
    }

    protected override void OnClicked()
    {
        LaunchRequest.RequestContinue();
        SceneManager.LoadSceneAsync(scenename);
    }
}
