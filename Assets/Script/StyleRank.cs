using System;
using UnityEngine;

public class StyleRank : MonoBehaviour
{
    // One entry per rank. Shows up as an editable list in the Inspector.
    [Serializable]
    public class Rank
    {
        public string name;       // Text shown on screen, e.g. "S"
        public float threshold;   // Score needed to reach this rank
    }

    // Ranks MUST be ordered lowest to highest.
    [SerializeField]
    private Rank[] ranks =
    {
        new Rank { name = "D", threshold = 10f },
        new Rank { name = "C", threshold = 30f },
        new Rank { name = "B", threshold = 55f },
        new Rank { name = "A", threshold = 80f },
        new Rank { name = "S", threshold = 100f },
    };

    [SerializeField] private float maxScore = 120f;       // Score can't go above this (gives a buffer past S)
    [SerializeField] private float decayDelay = 2f;       // Seconds after the last hit before the score starts draining
    [SerializeField] private float decayPerSecond = 5f;   // How fast the score drains once decay starts

    public float Score { get; private set; }              // Current style score
    public int RankIndex { get; private set; } = -1;      // Index into ranks, or -1 if below the first rank

    // Name of the current rank, or empty if the player has no rank yet
    public string RankName => RankIndex >= 0 ? ranks[RankIndex].name : "";

    // Fired whenever the rank goes up or down. Passes the new rank index (-1 = no rank).
    public event Action<int> OnRankChanged;

    private float lastHitTime;

    public float RankProgress
    {
        get
        {
            // No rank yet: show progress toward the first rank
            if (RankIndex < 0) return Mathf.InverseLerp(0f, ranks[0].threshold, Score);

            float current = ranks[RankIndex].threshold;

            // For the top rank, the "next" threshold is the max score
            float next = RankIndex == ranks.Length - 1 ? maxScore : ranks[RankIndex + 1].threshold;

            return Mathf.InverseLerp(current, next, Score);
        }
    }

    public void AddDamage(int amount) //gets called when dealing damage
    {
        Score = Mathf.Min(Score + amount, maxScore);
        lastHitTime = Time.time;   // Restarts the decay delay
        UpdateRank();
    }

    private void Update()
    {
        if (Score <= 0f) return;

        // Only drain once the player has gone a while without hitting anything
        if (Time.time - lastHitTime > decayDelay)
        {
            Score = Mathf.Max(0f, Score - decayPerSecond * Time.deltaTime);
            UpdateRank();
        }
    }

    // Finds the highest rank whose threshold the score has reached
    private void UpdateRank()
    {
        int newIndex = -1;

        for (int i = ranks.Length - 1; i >= 0; i--)
        {
            if (Score >= ranks[i].threshold)
            {
                newIndex = i;
                break;
            }
        }

        // Only notify listeners when the rank actually changes
        if (newIndex != RankIndex)
        {
            RankIndex = newIndex;
            OnRankChanged?.Invoke(RankIndex);
        }
    }
}