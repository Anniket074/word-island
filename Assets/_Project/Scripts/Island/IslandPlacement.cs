using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Keeps track of the ground already covered on one island so a new reward piece never
    /// spawns inside the scenery or another reward. Candidates are sampled on rings across the
    /// island top and scored by free space plus closeness to the preferred radius.
    /// </summary>
    public class IslandPlacement
    {
        struct Occupied
        {
            public Vector3 Position;
            public float Radius;
        }

        const float GroundY = 0.16f;
        const float InnerRadius = 1.15f;
        const float UsableRadius = 4.15f;

        readonly List<Occupied> _occupied = new List<Occupied>();

        /// <summary>Adds an authored spot to the occupancy map so nothing else can sit on it.</summary>
        public void ReserveAt(Vector3 position, float radius)
        {
            _occupied.Add(new Occupied { Position = position, Radius = radius });
        }

        /// <param name="footprint">Radius the piece occupies at its final scale.</param>
        /// <param name="preferredRadius">Ring the piece would ideally sit on.</param>
        public Vector3 Reserve(float footprint, float preferredRadius)
        {
            float maxRing = Mathf.Max(InnerRadius, UsableRadius - footprint);
            Vector3 best = new Vector3(0f, GroundY, 0f);
            float bestScore = float.NegativeInfinity;

            for (int ring = 0; ring < 4; ring++)
            {
                float t = ring / 3f;
                float radius = Mathf.Lerp(InnerRadius, maxRing, t);
                int steps = 10 + ring * 4;

                for (int i = 0; i < steps; i++)
                {
                    float angle = i / (float)steps * Mathf.PI * 2f + ring * 0.37f;
                    var point = new Vector3(Mathf.Cos(angle) * radius, GroundY, Mathf.Sin(angle) * radius);

                    float clearance = _occupied.Count == 0 ? 10f : float.MaxValue;
                    for (int j = 0; j < _occupied.Count; j++)
                    {
                        var used = _occupied[j];
                        float needed = used.Radius + footprint;
                        float distance = Vector2.Distance(
                            new Vector2(used.Position.x, used.Position.z),
                            new Vector2(point.x, point.z));
                        clearance = Mathf.Min(clearance, distance - needed);
                    }

                    // Free space dominates; the ring preference only breaks ties.
                    float score = clearance * 10f - Mathf.Abs(radius - preferredRadius);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = point;
                    }
                }
            }

            _occupied.Add(new Occupied { Position = best, Radius = footprint });
            return best;
        }
    }
}
