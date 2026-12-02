using UnityEngine;

public class BulletSpawner : AbstractSpawner<Bullet>
{
    protected override bool ShouldPrewarm() => true;

    public Bullet Spawn(Transform shootPoint)
    {
        Bullet bullet = Pool.Get();

        bullet.transform.position = shootPoint.position;

        return bullet;
    } 

    protected override void OnGet(Bullet bullet)
    {
        bullet.Collided += OnCollided;

        bullet.gameObject.SetActive(true);
    }

    protected override void OnRelease(Bullet bullet)
    {
        bullet.Collided -= OnCollided;

        bullet.ResetState();

        bullet.gameObject.SetActive(false);
    }

    private void OnCollided(Bullet bullet)
    {
        Pool.Release(bullet);
    }
}