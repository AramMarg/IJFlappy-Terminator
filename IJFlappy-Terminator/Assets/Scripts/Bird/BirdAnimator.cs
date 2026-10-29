using UnityEngine;

public class BirdAnimator : MonoBehaviour
{
    [SerializeField] private Animator _spriteAnimator;
    [SerializeField] private Animator _shootPointAnimator;

    public void Shoot()
    {
        _spriteAnimator.SetTrigger(AnimatorData.Bird.Shoot);
        _shootPointAnimator.SetTrigger(AnimatorData.Bird.ShootFire);
    }

    public void Die()
    {
        _spriteAnimator.SetTrigger(AnimatorData.Bird.Die);
    }
}