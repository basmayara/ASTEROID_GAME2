using UnityEngine;



public class ViewManager : MonoBehaviour
{
    [SerializeField] GameManager game;  // drag the "GameManager" object
    [SerializeField] HudView hud;       // drag the "Canvas" (it has the HudView)

    int lastScore;
    int lastBest;

    void OnEnable()
    {
        game.StateChanged += OnStateChanged;
        game.LivesChanged += hud.ShowLives;
        game.WaveChanged += hud.ShowWave;
        game.ScoreChanged += OnScoreChanged;
    }

    void OnDisable()
    {
        game.StateChanged -= OnStateChanged;
        game.LivesChanged -= hud.ShowLives;
        game.WaveChanged -= hud.ShowWave;
        game.ScoreChanged -= OnScoreChanged;
    }

    // We remember the last score: we need it for the Game Over screen.
    void OnScoreChanged(int score, int best)
    {
        lastScore = score;
        lastBest = best;
        hud.ShowScore(score, best);
    }

    void OnStateChanged(GameState state)
    {
        if (state == GameState.GameOver)
            hud.ShowFinalScore(lastScore, lastBest);

        hud.ShowState(state);
    }
}