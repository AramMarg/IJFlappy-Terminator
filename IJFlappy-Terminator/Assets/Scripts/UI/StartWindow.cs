using UnityEngine;
using UnityEngine.UI;

public class StartWindow : AbstractWindow
{
    [SerializeField] private Button _startButton;
    [SerializeField] private GameManager _gameManager;

    private void Awake()
    {
        _startButton.onClick.AddListener(_gameManager.StartGame);
    }
}