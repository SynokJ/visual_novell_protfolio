using UnityEngine;

// Runs early so the manager is registered before any button looks it up in Awake.
[DefaultExecutionOrder(-100)]
public class AudioManagerController : AbstractDataComponentUploader<AudioManagerController>
{
    [SerializeField] protected AudioSource audioSource = default;
    [SerializeField] protected AudioManagerModel audioModel = default;

    protected override void Awake()
    {
        // A manager from an earlier scene load is still alive, so this one is a duplicate.
        if (model != null && model.DataComponent != null && model.DataComponent != this)
        {
            Destroy(gameObject);
            return;
        }

        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public virtual void PlayAudioById(Identifier id)
    {
        foreach (AudioParameter tempParameter in audioModel.Parameters)
            if (tempParameter.Identifier == id)
            {
                audioSource.PlayOneShot(tempParameter.Clip);
                break;
            }
    }
}
