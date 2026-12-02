using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverWindow : AbstractWindow
{
    [SerializeField] private Button _restartButton;
    [SerializeField] private TextMeshProUGUI _newRecordText;
    [SerializeField] private GameManager _gameManager;

    private void Awake()
    {
        _restartButton.onClick.AddListener(_gameManager.RestartGame);
    }

    public void ShowWithRecord(bool isNewRecord)
    {
        _newRecordText.enabled =  isNewRecord;

        Show();
    }
}