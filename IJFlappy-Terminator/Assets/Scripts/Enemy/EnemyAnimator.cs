using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Animator _shootPointAnimator;
    [SerializeField] private Animator _spriteAnimator;

    public void Shoot()
    {
        _shootPointAnimator.SetTrigger(AnimatorData.ShootPoint.ShootFire);
    }

    public void Die()
    {
        _spriteAnimator.SetTrigger(AnimatorData.Enemy.Die);
    }

    public void Reset()
    {
        _shootPointAnimator.Rebind();
        _spriteAnimator.Rebind();
    }
}