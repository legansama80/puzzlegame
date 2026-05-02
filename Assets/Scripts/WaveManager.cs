using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public EnemyPath Path;
    public Transform EnemyParent;

    public int EnemiesInWave = 4;
    public float EnemyHP = 10f;
    public float EnemySpeed = 2f;
    public float SpawnInterval = 1.5f;
    public float WaveStartDelay = 5f;

    public int CurrentWave { get; private set; } = 0;
    public int TotalWaves = 1;
    public float CountdownRemaining { get; private set; }

    readonly HashSet<Enemy> alive = new HashSet<Enemy>();
    bool waveActive;
    bool finished;
    Coroutine countdownRoutine;

    static Sprite enemySprite;

    void Start()
    {
        if (enemySprite == null) enemySprite = SpriteFactory.Circle(Color.white, 32);
        countdownRoutine = StartCoroutine(CountdownThenStart());
    }

    IEnumerator CountdownThenStart()
    {
        CountdownRemaining = WaveStartDelay;
        while (CountdownRemaining > 0f && !waveActive)
        {
            CountdownRemaining -= Time.deltaTime;
            yield return null;
        }
        if (!waveActive) StartCoroutine(SpawnWave());
    }

    public void StartWaveNow()
    {
        if (waveActive || finished) return;
        if (countdownRoutine != null) { StopCoroutine(countdownRoutine); countdownRoutine = null; }
        CountdownRemaining = 0f;
        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        waveActive = true;
        CurrentWave = 1;
        for (int i = 0; i < EnemiesInWave; i++)
        {
            SpawnOne();
            yield return new WaitForSeconds(SpawnInterval);
        }
        while (alive.Count > 0) yield return null;
        if (!finished)
        {
            finished = true;
            if (GameManager.Instance != null && !GameManager.Instance.GameOver)
                GameManager.Instance.TriggerWin();
        }
    }

    void SpawnOne()
    {
        var go = new GameObject("Enemy");
        if (EnemyParent != null) go.transform.SetParent(EnemyParent);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = enemySprite;
        sr.color = new Color(0.85f, 0.2f, 0.2f);
        sr.sortingOrder = 3;
        go.transform.localScale = Vector3.one * 0.7f;

        var enemy = go.AddComponent<Enemy>();
        enemy.Init(Path, EnemyHP, EnemySpeed);
        enemy.OnDespawn += OnEnemyGone;
        alive.Add(enemy);
    }

    void OnEnemyGone(Enemy e)
    {
        alive.Remove(e);
    }
}
