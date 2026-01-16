using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    [Header("Stamina Main Parameters")]
    public float playerStamina = 100f;
    [SerializeField] private int maxStamina = 100;
    [SerializeField] public float jumpCost = 20f;
    [HideInInspector] public bool hasRegenerated = true; // 스테미나 전부 회복된 상태
    [HideInInspector] public bool weAreSprinting = false; // 하늘 나는지 확인하기

    [Header("Stamina Regen Parameters")]
    [Range(0, 50)][SerializeField] private float staminaDrain = 0.5f; // 스테미나 줄어드는 값
    [Range(0, 50)][SerializeField] private float staminaRegen = 0.5f; // 스테미나 리젠

    [Header("Stamina UI Elements")]
    [SerializeField] private Image staminaProgressUI;  //스태미나 진행률
    [SerializeField] private CanvasGroup sliderCanvasGroup;

    private void Start()
    {
        staminaProgressUI = GameObject.Find("StaminaSliderBar").GetComponent<Image>();
        sliderCanvasGroup = GameObject.Find("Staminabar_CanvasGroup").GetComponent<CanvasGroup>();
    }

    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { Start(); }

    // 스테미나 전부 소진
    public void DrainAll() { if (playerStamina <= 0f) { playerStamina = 0f; } }

    public void Regenerate() // 스테미나 회복
    {
        // hasRegenerated = false;
        playerStamina += staminaRegen * Time.deltaTime;
        UpdateStamina(1);

        if (playerStamina >= maxStamina)
        {   
            // hasRegenerated = true; // 회복 완료
            playerStamina = maxStamina;
            UpdateStamina(0);
        }
    }

    public void StaminaGlid() // 활강할 때 줄어드는 게이지
    {
        // weAreSprinting = true;
        playerStamina -= staminaDrain * Time.deltaTime;
        UpdateStamina(1);
        DrainAll();
    }

    public void StaminaFly() // 하늘 날때 줄어드는 게이지
    {
        if (playerStamina >= jumpCost)
        {
            playerStamina -= jumpCost; // 날때 드는 스테미나
            UpdateStamina(1);
            DrainAll();
        }
    }

    void UpdateStamina(int value) // 스테미나바 0.1초 남았을때 발생되는 이벤트
    {
        staminaProgressUI.fillAmount = playerStamina / maxStamina;
        sliderCanvasGroup.alpha = value.Equals(0) ? 0 : 1;
    }
}