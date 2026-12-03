using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LevelSelect : MonoBehaviour
{
    #region settings
    [SerializeField] string[] levelnames = { "Level 1", "Level 2" };
    [SerializeField] int[] levelscenes = { 1, 2 }; 
    [SerializeField] TMP_Text leveltext;
    #endregion

    int chosen;

    void OnEnable()
    {
        PlayerManager.PlayerJoined += HookUpPlayer;
        PlayerManager.PlayerLeft += UnhookPlayer;
        ShowLevel();
    }

    void OnDisable()
    {
        PlayerManager.PlayerJoined -= HookUpPlayer;
        PlayerManager.PlayerLeft -= UnhookPlayer;
    }

    public int ChosenScene()
    {
        return levelscenes[chosen];
    }

    void HookUpPlayer(PlayerController player)
    {
        player.Input.actions.FindAction("Previous").performed += PreviousLevel;
        player.Input.actions.FindAction("Next").performed += NextLevel;
    }

    void UnhookPlayer(PlayerController player)
    {
        player.Input.actions.FindAction("Previous").performed -= PreviousLevel;
        player.Input.actions.FindAction("Next").performed -= NextLevel;
    }

    void PreviousLevel(InputAction.CallbackContext context)
    {
        ChangeLevel(-1);
    }

    void NextLevel(InputAction.CallbackContext context)
    {
        ChangeLevel(1);
    }

    void ChangeLevel(int step)
    {
        chosen = (chosen + step + levelnames.Length) % levelnames.Length;
        ShowLevel();
    }

    void ShowLevel()
    {
        if (leveltext != null) leveltext.text = "<  " + levelnames[chosen] + "  >";
    }
}