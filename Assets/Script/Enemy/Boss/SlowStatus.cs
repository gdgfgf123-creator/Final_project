using UnityEngine;

public class SlowStatus : MonoBehaviour
{
    [SerializeField] private GameObject iceVisual;

    private float endTime;
    private float multiplier = 1f;

    public bool IsSlowed =>
        Time.time < endTime;

    public float SpeedMultiplier =>
        IsSlowed ? multiplier : 1f;

    private void Awake()
    {
        ClearSlow();
    }

    public void ApplySlow(float duration, float amount)
    {
        endTime = Time.time + duration;

        multiplier = Mathf.Clamp(
            amount, 0.1f, 1f
        );

        if (iceVisual != null)
            iceVisual.SetActive(true);
    }

    private void Update()
    {
        if (!IsSlowed && multiplier != 1f)
            ClearSlow();
    }

    private void ClearSlow()
    {
        endTime = 0f;
        multiplier = 1f;

        if (iceVisual != null)
            iceVisual.SetActive(false);
    }

    private void OnDisable()
    {
        ClearSlow();
    }
}