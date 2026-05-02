using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float MaxHP = 10f;
    public float Speed = 2f;
    public int Reward = 10;

    public EnemyPath Path;

    float hp;
    int waypointIndex;

    public event Action<Enemy> OnDespawn;

    public void Init(EnemyPath path, float maxHp, float speed)
    {
        Path = path;
        MaxHP = maxHp;
        Speed = speed;
        hp = maxHp;
        waypointIndex = 0;
        if (path != null && path.Count > 0)
            transform.position = path.GetWaypoint(0);
    }

    void Update()
    {
        if (Path == null || waypointIndex >= Path.Count) return;
        var target = Path.GetWaypoint(waypointIndex);
        var pos = transform.position;
        var dir = target - pos;
        var step = Speed * Time.deltaTime;
        if (dir.sqrMagnitude <= step * step)
        {
            transform.position = target;
            waypointIndex++;
            if (waypointIndex >= Path.Count) ReachEnd();
        }
        else
        {
            transform.position = pos + dir.normalized * step;
        }
    }

    void ReachEnd()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoseLife();
        Despawn();
    }

    public void TakeDamage(float amount)
    {
        if (hp <= 0) return;
        hp -= amount;
        if (hp <= 0) Die();
    }

    void Die()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddMoney(Reward);
        Despawn();
    }

    void Despawn()
    {
        OnDespawn?.Invoke(this);
        Destroy(gameObject);
    }
}
