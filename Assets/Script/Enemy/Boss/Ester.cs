using UnityEngine;

public class Ester : Boss
{
    [Header("Phase Dialogue")]
    [SerializeField] private VisualNovelDialogue phaseDialogue;
    [SerializeField] private bool playPhaseOneOnStart;

    private Player player;
    private bool phaseOneHandled;
    private bool phaseTwoHandled;

    protected override void Awake()
    {
        base.Awake();

        player = FindFirstObjectByType<Player>();
    }

    protected override void Update()
    {
        if (isDead)
            return;

        if (Time.timeScale > 0f && (phaseDialogue == null || !phaseDialogue.IsPlaying))
        {
            if (!phaseOneHandled)
            {
                phaseOneHandled = true;
                if (playPhaseOneOnStart && TryFindPhaseDialogue())
                    phaseDialogue.PlayStory(this);
            }
            else if (!phaseTwoHandled && IsPhaseTwo)
            {
                phaseTwoHandled = true;
                if (TryFindPhaseDialogue())
                    phaseDialogue.PlayPhaseTwoStory(this);
            }
        }

        if (Time.timeScale > 0f && (phaseDialogue == null || !phaseDialogue.IsPlaying))
            base.Update();
    }

    private bool TryFindPhaseDialogue()
    {
        if (phaseDialogue != null)
            return true;

        VisualNovelDialogue candidate = null;
        foreach (var dialogue in FindObjectsByType<VisualNovelDialogue>(FindObjectsSortMode.None))
        {
            if (dialogue.GetType() != typeof(VisualNovelDialogue))
                continue;
            if (candidate != null)
            {
                Debug.LogWarning("More than one VisualNovelDialogue was found. Assign Ester's Phase Dialogue in the Inspector.", this);
                return false;
            }
            candidate = dialogue;
        }

        phaseDialogue = candidate;
        if (phaseDialogue == null)
            Debug.LogWarning("Ester could not find an active VisualNovelDialogue. Assign Phase Dialogue in the Inspector.", this);

        return phaseDialogue != null;
    }

    protected override Vector2 GetShootDirection()
    {
        if (player == null)
            return Vector2.down;

        return (
            player.transform.position -
            transform.position
        ).normalized;
    }
}
