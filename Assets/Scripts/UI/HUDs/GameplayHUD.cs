using UnityEngine;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    const bool USE_UNSCALED_TIME = false;

    [Tooltip("Used for the animator, if there's one found on the Lap Text.")]
    [SerializeField] string lapPopTriggerName = "Pop";
    [SerializeField] TMP_Text lapText;
    Animator lapAnim;
    string lapPrefix;
    [SerializeField] TMP_Text timeText;
    float localStartTime = 0f; // To avoid dependency on GameManager for time tracking if it's null

    void Awake() => localStartTime = USE_UNSCALED_TIME ? Time.unscaledTime : Time.time;

    void OnEnable()
    {
        if (lapText != null)
        {
            lapPrefix = lapText.text;
            lapText.text = $"{lapPrefix}1";
            lapAnim = lapText.GetComponent<Animator>();
        }

        if (GameManager.Instance != null) GameManager.Instance.OnGameStart += OnGameStart;
    }
    void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart -= OnGameStart;

        if (PlayerManager.Players.Count > 0 && PlayerManager.Players[0] != null && PlayerManager.Players[0].TryGetComponent(out PlayerProgress progress))
            progress.OnLapCompleted -= OnLapCompleted;
    }

    void Update() => UpdateTimeText();

    void UpdateTimeText()
    {
        int minutes;
        int seconds;
        int milliseconds;

        if (GameManager.Instance != null)
        {
            var gameTime = GameManager.Instance.GameTime;
            minutes = (int)(gameTime / 60);
            seconds = (int)(gameTime % 60);
            milliseconds = (int)((gameTime * 100) % 100); // Displaying hundredths of a second instead of milliseconds for better readability
        }
        else
        {
            var localTime = USE_UNSCALED_TIME ? Time.unscaledTime : Time.time;
            var elapsedTime = localTime - localStartTime;
            minutes = (int)(elapsedTime / 60);
            seconds = (int)(elapsedTime % 60);
            milliseconds = (int)((elapsedTime * 100) % 100);
        }

        timeText.text = $"{minutes:00}:{seconds:00}.{milliseconds:00}";

    }

    void OnGameStart()
    {
        if (PlayerManager.Players.Count > 0 && PlayerManager.Players[0] != null && PlayerManager.Players[0].TryGetComponent(out PlayerProgress progress))
            progress.OnLapCompleted += OnLapCompleted;
    }

    void OnLapCompleted(PlayerProgress progress)
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.GetLeadingPlayer() != progress) return;

        if (lapText != null) lapText.text = $"{lapPrefix}{progress.LapsCompleted+1}";
        if (lapAnim != null) lapAnim.SetTrigger(lapPopTriggerName);
    }
}
