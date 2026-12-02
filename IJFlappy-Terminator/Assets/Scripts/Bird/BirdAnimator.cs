using UnityEngine;

public class BirdAnimator : MonoBehaviour
{
    [SerializeField] private Animator _spriteAnimator;
    [SerializeField] private Animator _shootPointAnimator;
    [SerializeField] private Bird _bird;

    public void Shoot()
    {
        _spriteAnimator.SetTrigger(AnimatorData.Bird.Shoot);
        _shootPointAnimator.SetTrigger(AnimatorData.ShootPoint.ShootFire);
    }

    public void Die()
    {
        _spriteAnimator.SetTrigger(AnimatorData.Bird.Die);
    }

    public void OnDeathAnimationFinished()
    {
        _bird.OnDeathAnimationFinished();
    }
}