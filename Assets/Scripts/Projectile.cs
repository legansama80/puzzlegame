using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float Speed = 10f;
    public float Damage = 5f;
    Enemy target;

    public void Launch(Enemy enemy, float damage, float speed)
    {
        target = enemy;
        Damage = damage;
        Speed = speed;
    }

    void Update()
    {
        if (target == null) { Destroy(gameObject); return; }
        var pos = transform.position;
        var dir = target.transform.position - pos;
        var step = Speed * Time.deltaTime;
        if (dir.sqrMagnitude <= step * step)
        {
            target.TakeDamage(Damage);
            Destroy(gameObject);
        }
        else
        {
            transform.position = pos + dir.normalized * step;
        }
    }
}
