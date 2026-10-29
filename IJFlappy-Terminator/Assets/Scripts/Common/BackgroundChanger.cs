using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(SpriteRenderer))]

public class BackgroundChanger : MonoBehaviour
{
    [SerializeField] private List<Sprite> _backgrounds;

    private SpriteRenderer _spriteRenderer;

    private WaitForSeconds _wait;

    private void Awake()
    {
        float delay = 10f;

        _wait = new(delay);

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(ChangeBackground());
    }

    private IEnumerator ChangeBackground()
    {
        int minRandom = 0;
        int maxRandom = _backgrounds.Count;

        while (enabled)
        {
            yield return _wait;

            _spriteRenderer.sprite = _backgrounds[Random.Range(minRandom, maxRandom)];
        }
    }
}