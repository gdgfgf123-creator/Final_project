using UnityEngine;

[DisallowMultipleComponent]
public sealed class EsterPhaseDialogue : MonoBehaviour
{
    [SerializeField] private VisualNovelDialogue visualNovelDialogue;
    [SerializeField, Range(0.01f, 0.99f)] private float phaseTwoHealthRatio = 0.5f;
    [SerializeField] private bool playPhaseOneOnStart;

    private Boss boss;
    private int startingHP;
    private bool phaseOneHandled;
    private bool phaseTwoHandled;

    private void Start()
    {
        boss = GetComponent<Boss>();
        if (boss == null || boss.GetType().Name != "Ester")
        {
            Debug.LogError("Add EsterPhaseDialogue to the GameObject with the Ester boss script.", this);
            enabled = false;
            return;
        }

        if (visualNovelDialogue == null)
        {
            Debug.LogError("Assign Ester's VisualNovelDialogue.", this);
            enabled = false;
            return;
        }

        startingHP = Mathf.Max(1, boss.CurrentHP);
        phaseOneHandled = !playPhaseOneOnStart || visualNovelDialogue.IsPlaying;
    }

    private void Update()
    {
        if (boss == null || boss.CurrentHP <= 0 || visualNovelDialogue == null)
            return;
        if (visualNovelDialogue.IsPlaying || Time.timeScale <= 0f)
            return;

        if (!phaseOneHandled)
        {
            phaseOneHandled = true;
            visualNovelDialogue.PlayStory(boss);
            return;
        }

        if (phaseTwoHandled || boss.CurrentHP > startingHP * phaseTwoHealthRatio)
            return;

        phaseTwoHandled = true;
        visualNovelDialogue.PlayPhaseTwoStory(boss);
    }
}
