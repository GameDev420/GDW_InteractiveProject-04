using UnityEngine;
using System.Collections;
using static GhostTypes;

public class GhostRecorder : MonoBehaviour
{
    public const string BEST_GHOST_DATA = "BEST_GHOST_DATA";

    [SerializeField] [Min(0.0f)] float tickRate = 20.0f;
    [SerializeField] bool unscaledTime = false;
    GhostData ghostData;
    GhostData? bestGhost = null;
    float BestTime => bestGhost?.Duration ?? float.MaxValue;
    bool recording = false;
    Coroutine recordingCoroutine;
    PlayerProgress target;

    void Awake()
    {
        var levelName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; // Temporary for multiple levels in prototype
        var json = SaveSystem.GetValue($"{levelName}_{BEST_GHOST_DATA}", string.Empty);
        if (!string.IsNullOrEmpty(json))
        {
            bestGhost = JsonUtility.FromJson<GhostData>(json);
        }
    }

    void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart += OnGameStart;
    }
    void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart -= OnGameStart;
        if (target != null) target.OnLapCompleted -= OnLapCompleted;
    }

    // Only record ghosts in single player mode
    void OnGameStart()
    {
        if (!PlayerManager.IsSinglePlayer || PlayerManager.Players.Count == 0 || PlayerManager.Players[0] == null) return;
        target = PlayerManager.Players[0].GetComponent<PlayerProgress>();

        if (target != null) target.OnLapCompleted += OnLapCompleted;

        StartRecording();
    }
    
    void OnLapCompleted(PlayerProgress player)
    {
        if (player.LapsCompleted < 1) return;

        StopRecording();
        StartRecording();
    }

    public bool IsRecording() => recording;

    public void StartRecording()
    {
        if (recordingCoroutine != null) StopCoroutine(recordingCoroutine);

        if (unscaledTime) recordingCoroutine = StartCoroutine(RecordGhostUnscaled());
        else recordingCoroutine = StartCoroutine(RecordGhost());
    }

    public void StopRecording()
    {
        if (!recording) return;
        
        recording = false;

        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
            recordingCoroutine = null;
        }

        ghostData.CalculateDuration();

        if (ghostData.Duration < BestTime && ghostData.Duration > 0)
        {
            string json = ghostData.ToJSON();
            var levelName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; // Temporary for multiple levels in prototype
            SaveSystem.SetValue($"{levelName}_{BEST_GHOST_DATA}", json);
            SaveSystem.Save();

            bestGhost = ghostData;
        }
    }

    IEnumerator RecordGhost()
    {
        recording = true;
        ghostData = new GhostData(tickRate, new());

        var wait = new WaitForSeconds(1.0f / tickRate);

        while (recording)
        {
            ghostData.AddFrame(new(target.transform.position, target.transform.rotation));
            yield return wait;
        }
        recording = false;

        recordingCoroutine = null;
    }

    IEnumerator RecordGhostUnscaled()
    {
        recording = true;
        ghostData = new GhostData(tickRate, new());

        var wait = new WaitForSecondsRealtime(1.0f / tickRate);

        recording = true;
        while (recording)
        {
            ghostData.AddFrame(new(target.transform.position, target.transform.rotation));
            yield return wait;
        }
        recording = false;

        recordingCoroutine = null;
    }

    public bool TryGetBestGhost(out GhostData ghost)
    {
        if (bestGhost.HasValue)
        {
            ghost = bestGhost.Value;
            return true;
        }
        
        ghost = default;
        return false;
    }
}
