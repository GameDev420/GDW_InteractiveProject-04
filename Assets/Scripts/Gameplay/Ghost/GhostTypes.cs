using UnityEngine;
using System.Collections.Generic;

public static class GhostTypes
{
    public struct GhostData
    {
        /// <summary>
        /// In seconds.
        /// </summary>
        public float tickRate;
        public List<GhostFrame> frames;
        float duration;
        public readonly float Duration => duration;

        public GhostData(float TickRate, List<GhostFrame> Frames)
        {
            tickRate = TickRate;
            frames = Frames;
            // Calculate duration automatically if frames are provided, otherwise set to 0.0f
            duration = Frames != null && Frames.Count > 0 ? Frames.Count / tickRate : 0.0f;
        }

        public void AddFrame(GhostFrame frame)
        {
            if (frames == null) frames = new List<GhostFrame>();
            frames.Add(frame);
        }

        public void SetDuration(float Duration) => duration = Duration;

        public readonly string ToJSON() => JsonUtility.ToJson(this);
    }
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
