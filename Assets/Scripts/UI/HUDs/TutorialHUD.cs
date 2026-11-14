using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialHUD : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float maxDisplayTime = 15.0f;
    [SerializeField] float disappearTime = 5.0f;

    [Header("References")]
    [SerializeField] Image[] disappearElements = new Image[0];
    [SerializeField] TextMeshProUGUI[] disappearTexts = new TextMeshProUGUI[0];
    float[] disappearElementAlphas; // more specifically, their inital alpha values
    float[] disappearTextAlphas; // inital alpha values

    float timer;

    float disappearTimer; // should probably rename this


    bool IsDisappearing => disappearTimer > 0.0f;

    private void Awake()
    {
        timer = disappearTimer = 0.0f;
    }
    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.GameStarted) return;

        // Check if disappearing
        if (IsDisappearing)
        {
            disappearTimer -= Time.deltaTime;

            if (disappearTimer <= 0.0f)
            {
                Destroy(gameObject);
                return;
            }

            var alpha = Mathf.InverseLerp(0.0f, disappearTime, disappearTimer);
            // Update UI elements
            for (int i = 0; i < disappearElements.Length; i++)
            {
                if (disappearElements[i] == null) continue;

                var c = disappearElements[i].color;
                disappearElements[i].color = new Color(c.r, c.g, c.b, disappearElementAlphas[i] * alpha);
            }
            
            // Update text elements
            for (int i = 0; i < disappearTexts.Length; i++)
            {
                if (disappearTexts[i] == null) continue;
                var c = disappearTexts[i].color;
                disappearTexts[i].color = new Color(c.r, c.g, c.b, disappearTextAlphas[i] * alpha);
            }
        }
        else
        {
            timer += Time.deltaTime;
            if (timer >= maxDisplayTime && !IsDisappearing) StartDisappear();
        }
    }

    void StartDisappear()
    {
        disappearTimer = disappearTime;

        // UI
        disappearElementAlphas = new float[disappearElements.Length];
        for (int i = 0; i < disappearElements.Length; i++)
            if (disappearElements[i] != null)
                disappearElementAlphas[i] = disappearElements[i].color.a;

        // Text
        disappearTextAlphas = new float[disappearTexts.Length];
        for (int i = 0; i < disappearTexts.Length; i++)
            if (disappearTexts[i] != null)
                disappearTextAlphas[i] = disappearTexts[i].color.a;
    }
}
