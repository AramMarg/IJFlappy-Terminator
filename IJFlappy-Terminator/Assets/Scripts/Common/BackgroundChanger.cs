using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundChanger : MonoBehaviour
{
    [SerializeField] private List<Sprite> _backgrounds;
    [SerializeField] private float _changeInterval = 10f;

    private SpriteRenderer _spriteRenderer;

    private WaitForSeconds _wait;

    private Coroutine _changeCoroutine;

    private void Awake()
    {
        _wait = new(_changeInterval);

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        _wait ??= new(_changeInterval);

        int minForChange = 2;

        if (_backgrounds.Count >= minForChange)
        {
            _changeCoroutine = StartCoroutine(ChangeBackground());
        }
    }

    private void OnDisable()
    {
        if (_changeCoroutine != null)
        {
            StopCoroutine(_changeCoroutine);
            _changeCoroutine = null;
        }
    }

    private IEnumerator ChangeBackground()
    {
        int minRandom = 0;
        int maxRandom = _backgrounds.Count;

        while (true)
        {
            yield return _wait;

            _spriteRenderer.sprite = _backgrounds[Random.Range(minRandom, maxRandom)];
        }
    }
}