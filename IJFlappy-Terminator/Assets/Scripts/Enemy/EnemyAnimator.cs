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

    public void ResetState()
    {
        _shootPointAnimator.ResetTrigger(AnimatorData.ShootPoint.ShootFire);
        _spriteAnimator.ResetTrigger(AnimatorData.Enemy.Die);

        _shootPointAnimator.Rebind();
        _spriteAnimator.Rebind();
    }
}