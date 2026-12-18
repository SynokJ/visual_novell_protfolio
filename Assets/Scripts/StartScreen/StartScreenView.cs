using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartScreenView : MonoBehaviour
{
    [SerializeField] protected GameObject panel = default;
    [SerializeField] protected Text[] facultyLabels = default;
    [SerializeField] protected Text[] outfitLabels = default;

    [Space, Header("Selection Colors:")]
    [SerializeField] protected Color selectedColor = Color.white;
    [SerializeField] protected Color idleColor = new Color(0.55f, 0.5f, 0.4f);

    public void SetVisible(bool visible)
        => panel.SetActive(visible);

    public void SetFacultyNames(IReadOnlyList<string> names)
        => SetTexts(facultyLabels, names);

    public void SetOutfitNames(IReadOnlyList<string> names)
        => SetTexts(outfitLabels, names);

    public void HighlightFaculty(int index)
        => Highlight(facultyLabels, index);

    public void HighlightOutfit(int index)
        => Highlight(outfitLabels, index);

    private void SetTexts(Text[] labels, IReadOnlyList<string> names)
    {
        if (labels.Length != names.Count)
            Debug.LogError($"Start screen has {labels.Length} buttons for {names.Count} options.", this);

        for (int i = 0; i < labels.Length && i < names.Count; i++)
            labels[i].text = names[i];
    }

    private void Highlight(Text[] labels, int index)
    {
        for (int i = 0; i < labels.Length; i++)
            labels[i].color = i == index ? selectedColor : idleColor;
    }
}
