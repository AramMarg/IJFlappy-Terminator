using UnityEngine;

public class BirdShooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _bulletSpawner;  
    [SerializeField] private Transform _shootPoint;

    public void Shoot()
    {
        _bulletSpawner.Spawn(_shootPoint, _shootPoint.right);
    }
}
