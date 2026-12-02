using UnityEngine;

public class BirdShooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private float _shootSpeed = 15f;

    public void Shoot()
    {
        Bullet bullet = _bulletSpawner.Spawn(transform);

        bullet.gameObject.layer = LayersData.BirdLayer;

        bullet.SetDirection(transform.right);

        bullet.SetSpeed(_shootSpeed);
    }
}