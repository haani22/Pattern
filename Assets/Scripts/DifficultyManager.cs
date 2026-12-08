using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get ; private set; }

    [Header("Progression")]
    [Tooltip("Score at which difficulty reaches 100% (caps here so the game stays playable)")]
    public int scoreForMaxDifficulty = 40;

    [Header("Speed Scaling")]
    public float startSpeedMultiplier = 1f;
    public float maxSpeedMultiplier = 1.65f;

    [Header("Spawn Rate Scaling")]
    [Tooltip("1.0 = normal spawn delay, 0.65 = pipes spawn 35% faster")]
    public float startSpawnDelayMultiplier = 1f;
    public float minSpawnDelayMultiplier = 0.65f;

    [Header("Hazard Scaling")]
    [Range(0f, 1f)] public float startPipeMoveChance = 0.15f;
    [Range(0f, 1f)] public float maxPipeMoveChance = 0.75f;

    [Range(0f, 1f)] public float startBombChance = 0.15f;
    [Range(0f, 1f)] public float maxBombChance = 0.50f;

    [Header("Live Status (read Only)")]
    [SerializeField, Range(0f, 1f)] private float difficultyT = 0f;

    public float DifficultyT => difficultyT;
    public float SpeedMultiplier => Mathf.Lerp(startSpeedMultiplier, maxSpeedMultiplier, difficultyT);
    public float SpawnDelayMultiplier => Mathf.Lerp(startSpawnDelayMultiplier, minSpawnDelayMultiplier, difficultyT);
    public float PipeMoveChance => Mathf.Lerp(startPipeMoveChance, maxPipeMoveChance, difficultyT);
    public float BombChance => Mathf.Lerp(startBombChance, maxBombChance, difficultyT);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void UpdateDifficulty(int currentScore)
    {
        float maxScore = Mathf.Max(1, scoreForMaxDifficulty);
        difficultyT = Mathf.Clamp01(currentScore/ maxScore);
    }

    public void ResetDifficulty()
    {
        difficultyT = 0f;
    }
}