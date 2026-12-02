using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private int _currentScore;
    private int _bestScore;

    public event Action<int> ScoreChanged;
    public event Action<int> BestScoreChanged;

    public int CurrentScore => _currentScore;
    public int BestScore => _bestScore;

    public void AddPoint()
    {
        _currentScore++;

        ScoreChanged?.Invoke(_currentScore);
    }

    public void EndRun()
    {
        if (_currentScore > _bestScore)
        {
            _bestScore = _currentScore;

            BestScoreChanged?.Invoke(_bestScore);
        }
    }

    public void ResetScore()
    {
        _currentScore = 0;

        ScoreChanged?.Invoke(_currentScore);
    }
}