using TMPro;
using UnityEngine;

// The VIEW: it only displays. It makes no decision and does not know the game rules.
// It is driven by the ViewManager (not by the GameManager anymore).
public class HudView : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text highScoreText;
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text waveText;
    [SerializeField] TMP_Text finalScoreText;

    [Header("Panels")]
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;

    public void ShowScore(int score, int highScore)
    {
        scoreText.text = $"Score: {score}";
        highScoreText.text = $"Best: {highScore}";
    }

    public void ShowLives(int lives) { livesText.text = $"Lives: {lives}"; }

    public void ShowWave(int wave) { waveText.text = $"Wave {wave}"; }

    public void ShowFinalScore(int score, int highScore)
    {
        finalScoreText.text = $"Score: {score}\nBest: {highScore}";
    }

    // Shows only the panel that matches the state.
    public void ShowState(GameState state)
    {
        menuPanel.SetActive(state == GameState.Menu);
        pausePanel.SetActive(state == GameState.Paused);
        gameOverPanel.SetActive(state == GameState.GameOver);
    }
}