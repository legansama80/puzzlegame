using UnityEngine;

public class Tower : MonoBehaviour
{
    public float Range = 2.5f;
    public float FireRate = 1f;
    public float Damage = 5f;
    public float ProjectileSpeed = 10f;
    public Color ProjectileColor = Color.yellow;

    public Transform Barrel;

    float cooldown;
    static Sprite projectileSprite;

    void Start()
    {
        if (projectileSprite == null)
            projectileSprite = SpriteFactory.Circle(Color.white, 12);
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        var target = FindTarget();
        if (target != null)
        {
            AimAt(target.transform.position);
            if (cooldown <= 0f)
            {
                Fire(target);
                cooldown = 1f / Mathf.Max(FireRate, 0.01f);
            }
        }
    }

    Enemy FindTarget()
    {
        var all = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        Enemy best = null;
        float bestDist = Range * Range;
        var p = transform.position;
        foreach (var e in all)
        {
            if (e == null) continue;
            float d = (e.transform.position - p).sqrMagnitude;
            if (d <= bestDist) { bestDist = d; best = e; }
        }
        return best;
    }

    void AimAt(Vector3 worldPos)
    {
        if (Barrel == null) return;
        var dir = worldPos - Barrel.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Barrel.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Fire(Enemy target)
    {
        var origin = Barrel != null ? Barrel.position : transform.position;
        var go = new GameObject("Projectile");
        go.transform.position = origin;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = projectileSprite;
        sr.color = ProjectileColor;
        sr.sortingOrder = 5;
        go.transform.localScale = Vector3.one * 0.4f;
        var p = go.AddComponent<Projectile>();
        p.Launch(target, Damage, ProjectileSpeed);
    }
}
