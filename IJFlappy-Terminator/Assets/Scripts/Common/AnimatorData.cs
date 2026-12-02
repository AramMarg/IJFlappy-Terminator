using UnityEngine;

public static class AnimatorData 
{
    public static class Bird
    {
        public static readonly int Die = Animator.StringToHash(nameof(Die));
        public static readonly int Shoot = Animator.StringToHash(nameof(Shoot));
    }

    public static class Enemy
    {
        public static readonly int Die = Animator.StringToHash(nameof(Die));
    }

    public static class ShootPoint
    {
        public static readonly int ShootFire = Animator.StringToHash(nameof(ShootFire));
    }
}