using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenu : Menu
{
    const float PausedTimeScale = 0.0f;

    static PauseMenu instance;
    public static bool IsPaused => (instance != null && instance.IsOpen) || Time.timeScale == PausedTimeScale;

    [SerializeField] GameObject firstButtonToSelect;
    [SerializeField] int mainMenuSceneIndex = 0;
    float previousTimeScale = 1.0f;
    bool IsOpen => Time.timeScale == PausedTimeScale;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            if (firstButtonToSelect != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(firstButtonToSelect);
        }
        else Destroy(gameObject);
    }

    public override void Close()
    {
        base.Close();
        ResumeTime();
    }

    public override void Open()
    {
        base.Open();
        PauseTime();
    }

    void PauseTime()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = PausedTimeScale;
    }
    void ResumeTime()
    {
        if (Time.timeScale == PausedTimeScale) Time.timeScale = previousTimeScale;
    }

    public static void TogglePause()
    {
        if (instance == null) return;
        if (instance.IsOpen) instance.Close();
        else instance.Open();
    }
	
	public void ResumeGame()
	{
		Close();
	}
	
	public void MainMenu()
	{
		if (SceneLoader.Instance != null) SceneLoader.Instance.LoadScene(mainMenuSceneIndex);
		else UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneIndex);
	}
}
