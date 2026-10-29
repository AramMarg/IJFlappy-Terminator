using UnityEngine;

public class BirdTracker : MonoBehaviour
{
    [SerializeField] private Transform _bird;

    private float _xOffset = 10f;

    private void Update()
    {
        Vector3 position = transform.position;

        position.x = _bird.position.x + _xOffset;
        transform.position = position;

        //можно так и в чем разница будет??
        //transform.position = new(_bird.position.x + _xOffset,
        //position.y, position.z);
    }
}