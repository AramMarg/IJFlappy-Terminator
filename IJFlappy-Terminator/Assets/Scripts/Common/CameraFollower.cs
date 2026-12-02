using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private Transform _bird;
    [SerializeField] private float _xOffset = 10f;

    private void LateUpdate()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Max(position.x, _bird.position.x + _xOffset);
        transform.position = position;
    }

    public void ResetToBird()
    {
        Vector3 tempPosition = transform.position;

        tempPosition.x = _bird.position.x + _xOffset;

        transform.position = tempPosition;
    }
}