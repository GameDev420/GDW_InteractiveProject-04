using UnityEngine;
using System.Collections;
using static GhostTypes;

public class GhostPlayer : MonoBehaviour
{
    [SerializeField] protected bool loop = true;
    [SerializeField] protected Transform target;
    [SerializeField] protected GameObject ghostPrefab;
    
    /// <summary>
    /// The ghost data to play. Typically used for replaying recorded ghost data in singleplayer.
    /// </summary>
    protected GhostData ghost;

    public void SetGhost(GhostData ghostData) => ghost = ghostData;
    public void PlayGhost(GhostData ghostData)
    {
        SetGhost(ghostData);
        PlayGhost();
    }
    public void PlayGhost()
    {
        if (ghost.frames == null || ghost.frames.Count == 0)
        {
            Debug.LogWarning("No ghost frames to play.", this);
            return;
        }
        if (ghost.Duration <= 0.0f)
        {
            Debug.LogWarning("Ghost duration is invalid.", this);
            return;
        }

        if (target != null && !target.gameObject.activeSelf) target.gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(PlayGhostCoroutine());
    }

    protected IEnumerator PlayGhostCoroutine()
    {
        var firstLoop = true;

        while (loop || firstLoop)
        {
            // Interpolate from the last frame to the first frame
            // Could probably work this into the main loop, but I'm lazy
            if (!firstLoop)
            {
                var interpStartTime = Time.time;
                var lastFrame = ghost.frames[^1];
                var interpDuration = 1.0f / ghost.tickRate;
                while (Time.time - interpStartTime < interpDuration)
                {
                    var interpolatedFrame = GetInterpolatedFrame(Time.time - interpStartTime, ghost, lastFrame); // using the last frame of ghost path as the start frame to interpolate from
                    if (target != null) target.SetPositionAndRotation(interpolatedFrame.position, interpolatedFrame.rotation);
                    
                    yield return null;
                }

            }

            var startTime = Time.time;
            while (Time.time - startTime < ghost.Duration)
            {
                var interpolatedFrame = GetInterpolatedFrame(Time.time - startTime, ghost);
                if (target != null) target.SetPositionAndRotation(interpolatedFrame.position, interpolatedFrame.rotation);
                
                yield return null;
            }

            firstLoop = false;
        }

        // Disable target when finished playing
        if (target != null) target.gameObject.SetActive(false);
    }

    protected virtual void InitTarget()
    {
        if (target == null && ghostPrefab != null) target = Instantiate(ghostPrefab).transform;
    }

    static protected GhostFrame GetInterpolatedFrame(float timeElapsed, GhostData ghost)
    {
        if (ghost.frames == null || ghost.frames.Count == 0)
            return new GhostFrame(Vector3.zero, Quaternion.identity);

        var frameFloat = Mathf.Max(0, timeElapsed) * ghost.tickRate;
        var frameIndex = Mathf.FloorToInt(frameFloat) % ghost.frames.Count;
        
        return GetInterpolatedFrame(ghost.frames[frameIndex], ghost.frames[(frameIndex + 1) % ghost.frames.Count], frameFloat - frameIndex);
    }

    static protected GhostFrame GetInterpolatedFrame(float timeElapsed, GhostData ghost, GhostFrame startFrame, int frameOffset = 0)
    {
        if (ghost.frames == null || ghost.frames.Count == 0)
            return new GhostFrame(Vector3.zero, Quaternion.identity);

        var frameFloat = Mathf.Max(0, timeElapsed) * ghost.tickRate;
        var frameIndex = Mathf.FloorToInt(frameFloat) % ghost.frames.Count + frameOffset;

        print("interpolating between index: " + ghost.frames.IndexOf(startFrame) + " and " + frameIndex + " from time: " + timeElapsed + " with position: " + GetInterpolatedFrame(startFrame, ghost.frames[frameIndex], frameFloat - frameIndex).position);

        var frame = ghost.frames[frameIndex];

        return GetInterpolatedFrame(startFrame, frame, frameFloat - frameIndex);
    }

    static protected GhostFrame GetInterpolatedFrame(GhostFrame a, GhostFrame b, float t)
    {
        return new GhostFrame(
            Vector3.Lerp(a.position, b.position, t),
            Quaternion.Slerp(a.rotation, b.rotation, t)
        );
    }
}
