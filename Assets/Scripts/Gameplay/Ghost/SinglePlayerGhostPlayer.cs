using UnityEngine;
using static GhostTypes;

public class SinglePlayerGhostPlayer : GhostPlayer
{
    [SerializeField] bool autoPlayOnGameStart = true;
    [Tooltip("Note that this ONLY WORKS if Loop is ENABLED on awake.")]
    [SerializeField] bool loopOnPlayerLap = true;
    PlayerProgress player;

    void Awake()
    {
        if (loopOnPlayerLap && loop) loop = false;
    }

    void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart += OnGameStart;
        if (player != null) player.OnLapCompleted += OnPlayerLapCompleted;
    }
    void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart -= OnGameStart;
        if (player != null) player.OnLapCompleted -= OnPlayerLapCompleted;
    }

    void OnGameStart()
    {
        if (autoPlayOnGameStart && PlayerManager.IsSinglePlayer)
        {
            if (PlayerManager.Players.Count > 0 && PlayerManager.Players[0] != null && PlayerManager.Players[0].TryGetComponent(out player)) player.OnLapCompleted += OnPlayerLapCompleted;

            // temporary measure for the second level
            var levelName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            var json = SaveSystem.GetValue($"{levelName}_{GhostRecorder.BEST_GHOST_DATA}", string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                InitTarget();

                var ghostData = JsonUtility.FromJson<GhostData>(json);
                PlayGhost(ghostData);
            }
        }
    }

    void OnPlayerLapCompleted(PlayerProgress _)
    {
        if (player.LapsCompleted <= 0) return;

        // Temporary measure for prototype
        if (TryGetComponent(out GhostRecorder recorder) && recorder.TryGetBestGhost(out var bestGhost))
        {
            SetGhost(bestGhost);
            InitTarget();
        }

        if (loopOnPlayerLap && !loop) PlayGhost();
    }
}
