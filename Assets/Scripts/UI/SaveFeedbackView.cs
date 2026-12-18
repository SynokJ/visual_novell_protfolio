using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SaveFeedbackView : MonoBehaviour
{
    [SerializeField] protected Text label = default;
    [SerializeField] protected string idleText = "SAVE";
    [SerializeField] protected string savedText = "SAVED";
    [SerializeField] protected float duration = 1.5f;

    public void ShowSaved()
    {
        StopAllCoroutines();
        StartCoroutine(ShowSavedForAWhile());
    }

    private IEnumerator ShowSavedForAWhile()
    {
        label.text = savedText;
        yield return new WaitForSecondsRealtime(duration);
        label.text = idleText;
    }
}
