using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private StartWindow _startWindow;
    [SerializeField] private GameOverWindow _gameOverWindow;
    [SerializeField] private GameplayHUD _hud;

    [SerializeField] private Bird _bird;
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private BulletSpawner _bulletSpawner;
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private CameraFollower _cameraFollower;

    private void OnEnable()
    {
        _bird.Died += OnBirdDied;

        _enemySpawner.KilledByBullet += OnKilledByBullet;
    }

    private void OnDisable()
    {
        _bird.Died -= OnBirdDied;

        _enemySpawner.KilledByBullet -= OnKilledByBullet;
    }

    private void Start()
    {
        _startWindow.Show();
        _hud.Hide();
        _gameOverWindow.Hide();

        _bird.enabled = false;
        _enemySpawner.enabled = false;
        _bulletSpawner.enabled = false;

        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        _startWindow.Hide();
        _hud.Show();

        _bird.ResetState();
        _cameraFollower.ResetToBird();

        _bird.enabled = true;
        _enemySpawner.enabled = true;
        _bulletSpawner.enabled = true;

        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        _gameOverWindow.Hide();
        _hud.Show();

        _enemySpawner.ClearAllActive();
        _bulletSpawner.ClearAllActive();

        _scoreCounter.ResetScore();
        _bird.ResetState();
        _cameraFollower.ResetToBird();

        _bird.enabled = true;
        _enemySpawner.enabled = true;

        Time.timeScale = 1f;
    }

    private void OnBirdDied()
    {
        int finalScore = _scoreCounter.CurrentScore;
        int oldBest = _scoreCounter.BestScore;
        bool isNewRecord = finalScore > oldBest;

        _scoreCounter.EndRun();

        _enemySpawner.ClearAllActive();
        _bulletSpawner.ClearAllActive();

        _hud.Hide();

        _gameOverWindow.ShowWithRecord(isNewRecord);

        _bird.enabled = false;
        _enemySpawner.enabled = false;

        Time.timeScale = 0f;
    }

    private void OnKilledByBullet()
    {
        _scoreCounter.AddPoint();
    }
}