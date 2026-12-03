using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] int gameSceneIndex = 1;
    [SerializeField] PreGameDataWriter preGameWriter;

    public void CloseGame() => Application.Quit();

    public void StartGame()
    {
        if (preGameWriter != null) preGameWriter.WritePreGameData();

        int scene = gameSceneIndex;
        LevelSelect levelselect = FindAnyObjectByType<LevelSelect>();
        if (levelselect != null) scene = levelselect.ChosenScene();


        if (SceneLoader.Instance != null) SceneLoader.Instance.LoadScene(scene);
        else UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
    }

    public void ResetGameData()
    {
        SaveSystem.DeleteAll();
        SaveSystem.Save();
    }
}
