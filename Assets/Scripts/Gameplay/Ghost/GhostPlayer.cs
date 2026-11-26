using UnityEngine;
using System.Collections;
using static GhostTypes;

public class GhostPlayer : MonoBehaviour
{
    [SerializeField] Transform target;
    GhostData ghost;

    public void SetGhost(GhostData ghostData)
    {
        ghost = ghostData;
    }
    public void PlayGhost(GhostData ghostData)
    {
        SetGhost(ghostData);
        PlayGhost();
    }
    public void PlayGhost()
    {
        if (ghost.frames == null || ghost.frames.Count == 0)
        {
            Debug.LogWarning("No ghost frames to play.");
            return;
        }
        StartCoroutine(PlayGhostCoroutine(ghost, target));
    }

    static IEnumerator PlayGhostCoroutine(GhostData ghost, Transform target)
    {
        var startTime = Time.time;

        while (Time.time - startTime < ghost.Duration)
        {
            var frameFloat = Mathf.Max(0, Time.time - startTime) * ghost.tickRate;
            var frameIndex = Mathf.FloorToInt(frameFloat);

            if (frameIndex < ghost.frames.Count)
            {
                var frame = ghost.frames[frameIndex];

                Vector3 pos;
                var rot = frame.rotation;

                if (frameIndex > 0)
                {
                    var prevFrame = ghost.frames[frameIndex - 1];
                    pos = Vector3.Lerp(prevFrame.position, frame.position, frameFloat - frameIndex);
                }
                else
                {
                    pos = frame.position;
                }

                target.SetPositionAndRotation(pos, rot);
            }
            yield return null;
        }
    }
}
