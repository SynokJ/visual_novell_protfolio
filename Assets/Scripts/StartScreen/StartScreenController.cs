using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreenController : MonoBehaviour
{
    [SerializeField] protected StartScreenView view = default;
    [SerializeField] protected CustomizationManager preview = default;

    [Space, Header("Models:")]
    [SerializeField] protected VariableModel facultyVariable = default;
    [SerializeField] protected OutfitCatalogModel outfitCatalog = default;

    [Space, Header("Inputs:")]
    [SerializeField] protected InputField nameInput = default;
    [SerializeField] protected Button openButton = default;
    [SerializeField] protected Button backButton = default;
    [SerializeField] protected Button startButton = default;
    [SerializeField] protected Button[] facultyButtons = default;
    [SerializeField] protected Button[] outfitButtons = default;

    [SerializeField] protected string gameSceneName = "Game";

    private int faculty;
    private int outfit;

    protected virtual void Start()
    {
        view.SetFacultyNames(facultyVariable.OptionNames);
        view.SetOutfitNames(outfitCatalog.Outfits.Select(item => item.Title).ToArray());
        view.HighlightFaculty(faculty);
        view.HighlightOutfit(outfit);
        view.SetVisible(false);

        openButton.onClick.AddListener(Open);
        backButton.onClick.AddListener(Close);
        startButton.onClick.AddListener(StartGame);

        for (int i = 0; i < facultyButtons.Length; i++)
        {
            int index = i;
            facultyButtons[i].onClick.AddListener(() => SelectFaculty(index));
        }

        for (int i = 0; i < outfitButtons.Length; i++)
        {
            int index = i;
            outfitButtons[i].onClick.AddListener(() => SelectOutfit(index));
        }
    }

    private void Open()
    {
        view.SetVisible(true);
        SelectOutfit(outfit);
    }

    private void Close()
        => view.SetVisible(false);

    private void SelectFaculty(int index)
    {
        faculty = index;
        view.HighlightFaculty(index);
    }

    private void SelectOutfit(int index)
    {
        if (index >= outfitCatalog.Outfits.Count) return;

        outfit = index;
        view.HighlightOutfit(index);
        preview.PreviewBody(outfitCatalog.Outfits[index].BodyAttachment);
    }

    private void StartGame()
    {
        LaunchRequest.RequestNewGame(new NewGameSettings(nameInput.text, faculty, outfit));
        SceneManager.LoadSceneAsync(gameSceneName);
    }
}
