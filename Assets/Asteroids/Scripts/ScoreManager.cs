using UnityEngine;

// Contract for saving the high score (SOLID I and D). ScoreManager depends on THIS,
// not on PlayerPrefs. In the tests we give it a fake storage.
public interface IScoreStorage
{
    int LoadHighScore();
    void SaveHighScore(int score);
}

// Concrete storage: Unity PlayerPrefs (a small save on the computer).
public class PlayerPrefsScoreStorage : IScoreStorage
{
    const string Key = "asteroids_high_score";

    public int LoadHighScore() => PlayerPrefs.GetInt(Key, 0);

    public void SaveHighScore(int score)
    {
        PlayerPrefs.SetInt(Key, score);
        PlayerPrefs.Save();
    }
}

// Plain C# class. Only job (SOLID S): the score and the high score.
// Not a Singleton: GameManager owns the only instance, nobody else needs a global one.
public class ScoreManager
{
    readonly IScoreStorage storage; // given from outside = dependency injection

    public int Score { get; private set; }
    public int HighScore { get; private set; }

    public event System.Action<int, int> Changed; // (score, highScore)

    public ScoreManager(IScoreStorage storage)
    {
        this.storage = storage;
        HighScore = storage.LoadHighScore();
    }

    public void Add(int points)
    {
        Score += points;
        if (Score > HighScore) HighScore = Score;
        Changed?.Invoke(Score, HighScore);
    }

    public void Reset()
    {
        Score = 0;
        Changed?.Invoke(Score, HighScore);
    }

    public void SaveIfBest()
    {
        storage.SaveHighScore(HighScore);
    }
}