using UnityEngine;

public class BulletSpawner : SpawnerGeneric<Bullet>
{
    public void Spawn(Transform shootPoint, Vector2 direction)
    { 
        Pool.Get().Initialize(shootPoint, direction);
    }

    protected override void OnGet(Bullet bullet)
    {
        bullet.Collided += OnCollided;

        bullet.gameObject.SetActive(true);
    }

    protected override void OnRelease(Bullet bullet)
    {
        bullet.Collided -= OnCollided;

        bullet.gameObject.SetActive(false);
    }

    private void OnCollided(Bullet bullet)
    {
        Pool.Release(bullet);
    }
}
