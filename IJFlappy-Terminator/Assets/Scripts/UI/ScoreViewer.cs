using TMPro;
using UnityEngine;

public class ScoreViewer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _currentScore;
    [SerializeField] private TextMeshProUGUI _bestScore;
    [SerializeField] private ScoreCounter _scoreCounter;

    private void OnEnable()
    {
        _scoreCounter.ScoreChanged += OnScoreChanged;
        _scoreCounter.BestScoreChanged += OnBestScoreChanged;

        OnScoreChanged(_scoreCounter.CurrentScore);
        OnBestScoreChanged(_scoreCounter.BestScore);
    }

    private void OnDisable()
    {
        _scoreCounter.ScoreChanged -= OnScoreChanged;
        _scoreCounter.BestScoreChanged -= OnBestScoreChanged;
    }

    private void OnScoreChanged(int score)
    {
        if (_currentScore != null)
        {
            _currentScore.text = score.ToString();
        }
    }

    private void OnBestScoreChanged(int bestScore)
    {
        if (_bestScore != null)
        {
            _bestScore.text = bestScore.ToString();
        }
    }
}