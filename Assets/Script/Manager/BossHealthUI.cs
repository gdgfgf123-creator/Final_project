using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    [Header("Boss Health UI")]
    [SerializeField] private GameObject bossHealthPanel;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private Boss sceneBoss;

    [Header("UI Images")]
    [SerializeField] private Image frameImage;
    [SerializeField] private Image fillImage;

    [Header("Phase 1 - Blue")]
    [SerializeField] private Sprite phaseOneFrame;
    [SerializeField] private Sprite phaseOneFill;

    [Header("Phase 2 - Red")]
    [SerializeField] private Sprite phaseTwoFrame;
    [SerializeField] private Sprite phaseTwoFill;

    private Boss targetBoss;

    private void Awake()
    {
        if (bossHealthPanel == null ||
            hpSlider == null ||
            frameImage == null ||
            fillImage == null)
        {
            Debug.LogError(
                "BossHealthUI: ใส่ Inspector ให้ครบ",
                this
            );

            enabled = false;
            return;
        }

        if (transform.IsChildOf(bossHealthPanel.transform))
        {
            Debug.LogError(
                "ย้าย BossHealthUI ออกมานอก Panel",
                this
            );

            enabled = false;
            return;
        }

        Hide();
    }

    private void Start()
    {
        if (targetBoss == null && sceneBoss != null)
            Show(sceneBoss);
    }

    public void Show(Boss boss)
    {
        if (!enabled || boss == null)
            return;

        targetBoss = boss;

        hpSlider.minValue = 0;
        hpSlider.maxValue = Mathf.Max(1, boss.MaxHP);
        hpSlider.wholeNumbers = true;
        hpSlider.interactable = false;

        bossHealthPanel.SetActive(true);

        UpdateHealth();

        Debug.Log("เปิดแถบ HP ของ " + boss.name);
    }

    private void Update()
    {
        if (targetBoss == null)
        {
            Hide();
            return;
        }

        if (targetBoss.CurrentHP <= 0)
        {
            Hide();
            return;
        }

        UpdateHealth();
    }

    private void UpdateHealth()
    {
        hpSlider.SetValueWithoutNotify(
            targetBoss.CurrentHP
        );

        UpdatePhase();

        fillImage.fillAmount =
            Mathf.Clamp01(
                (float)targetBoss.CurrentHP /
                Mathf.Max(1, targetBoss.MaxHP)
            );
    }

    private void UpdatePhase()
    {
        bool isPhaseTwo = targetBoss.IsPhaseTwo;

        frameImage.sprite = isPhaseTwo
            ? phaseTwoFrame
            : phaseOneFrame;

        fillImage.sprite = isPhaseTwo
            ? phaseTwoFill
            : phaseOneFill;
    }

    public void Hide()
    {
        targetBoss = null;

        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(false);
    }
}