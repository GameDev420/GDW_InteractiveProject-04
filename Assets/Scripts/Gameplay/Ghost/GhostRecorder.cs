using UnityEngine;
using System.Collections;
using static GhostTypes;

public class GhostRecorder : MonoBehaviour
{
    const string RECORD_GHOST_PREFS_KEY = "RECORD_GHOST";

    [SerializeField] float tickRate = 20.0f;
    [SerializeField] bool unscaledTime = false;
    GhostData ghostData;
    bool recording = false;
    Coroutine recordingCoroutine;

    float bestTime;

    void Awake()
    {
        bestTime = SaveSystem.GetValue(RECORD_GHOST_PREFS_KEY, float.MaxValue);
    }

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart += StartRecording;
            GameManager.Instance.OnGameOver += StopRecording;
        }
    }
    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStart -= StartRecording;
            GameManager.Instance.OnGameOver -= StopRecording;
        }
    }
    
    void StartRecording()
    {
        if (recordingCoroutine != null) StopCoroutine(recordingCoroutine);

        if (unscaledTime) recordingCoroutine = StartCoroutine(RecordGhostUnscaled());
        else recordingCoroutine = StartCoroutine(RecordGhost());
    }

    void StopRecording(PlayerController winner)
    {
        if (!recording) return;
        recording = false;

        if (recordingCoroutine != null)
        {
            StopCoroutine(recordingCoroutine);
            recordingCoroutine = null;
        }
    }

    IEnumerator RecordGhost()
    {
        recording = true;
        ghostData = new GhostData(tickRate, new());
        
        var wait = new WaitForSeconds(tickRate);

        while (recording)
        {
            ghostData.AddFrame(new(transform.position, transform.rotation));
            yield return wait;
        }
        recording = false;

        recordingCoroutine = null;
    }

    IEnumerator RecordGhostUnscaled()
    {
        recording = true;
        ghostData = new GhostData(tickRate, new());

        var wait = new WaitForSecondsRealtime(tickRate);

        recording = true;
        while (recording)
        {
            yield return wait;
        }
        recording = false;

        recordingCoroutine = null;
    }
}
