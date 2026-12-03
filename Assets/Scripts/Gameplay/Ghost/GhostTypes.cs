using UnityEngine;
using System.Collections.Generic;

public static class GhostTypes
{
    [System.Serializable]
    public struct GhostData
    {
        /// <summary>
        /// In seconds.
        /// </summary>
        public float tickRate;
        public List<GhostFrame> frames;
        float duration;
        public float Duration
        {
            get
            {
                if (duration == 0.0f) CalculateDuration();
                return duration;
            }
        }

        public GhostData(float TickRate, List<GhostFrame> Frames)
        {
            tickRate = TickRate;
            frames = Frames;
            duration = 0.0f;
            CalculateDuration();
        }

        public void AddFrame(GhostFrame frame)
        {
            if (frames == null) frames = new List<GhostFrame>();
            frames.Add(frame);
        }

        public void SetDuration(float Duration) => duration = Duration;
        // Calculate duration automatically if frames are provided, otherwise set to 0.0f.
        public void CalculateDuration() => SetDuration(frames != null && frames.Count > 0 ? frames.Count / tickRate : 0.0f);

        public readonly string ToJSON() => JsonUtility.ToJson(this, false);
    }
    
    [System.Serializable]
    public struct GhostFrame
    {
        public Vector3 position;
        public Quaternion rotation;
        public GhostFrame(Vector3 Position, Quaternion Rotation)
        {
            position = Position;
            rotation = Rotation;
        }
    }
}
