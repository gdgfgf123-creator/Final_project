using UnityEngine;

public class DeathMarkStatus : MonoBehaviour
{
    [Header("Death Mark")]
    [SerializeField] private GameObject markVisual;
    [SerializeField] private float markDuration = 8f;

    private float endTime;

    public bool IsMarked { get; private set; }

    public float RemainingTime =>
        Mathf.Max(0f, endTime - Time.time);

    private void Awake()
    {
        RemoveMark();
    }

    private void Update()
    {
        if (IsMarked && Time.time >= endTime)
            RemoveMark();
    }

    public void ApplyMark()
    {
        IsMarked = true;

        endTime = Time.time + markDuration;

        if (markVisual != null)
            markVisual.SetActive(true);

        Debug.Log("Death Mark Applied!");
    }

    public void RemoveMark()
    {
        IsMarked = false;
        endTime = 0f;

        if (markVisual != null)
            markVisual.SetActive(false);
    }

    private void OnDisable()
    {
        RemoveMark();
    }
}