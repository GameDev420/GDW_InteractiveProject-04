using UnityEngine;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    const bool USE_UNSCALED_TIME = false;

    [SerializeField] TMP_Text timeText;
    float localStartTime = 0f; // To avoid dependency on GameManager for time tracking if it's null

    void Awake() => localStartTime = USE_UNSCALED_TIME ? Time.unscaledTime : Time.time;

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
}
