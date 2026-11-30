using System.Collections;
using UnityEngine;

// The GAME MANAGER: rules, lives, waves. It does NOT touch the UI anymore (see ViewManager).

// Patterns:
//   STATE   : the current IGameState decides what each key does (see GameStates.cs).
//   FAÇADE  : the buttons only call StartGame / Resume / ReturnToMenu.
//   OBSERVER: it announces events (StateChanged, LivesChanged...) and listens to others.

// Not a Singleton: everything is given in the Inspector, so no global "Instance" is needed.

public class GameManager : MonoBehaviour
{
    [SerializeField] Ship ship;                  // drag "ship"
    [SerializeField] AsteroidSpawner spawner;    // drag "AsteroidSpawner"
    [SerializeField] MonoBehaviour inputSource;  // drag "Input"

    [Header("Rules")]
    [SerializeField] int startingLives = 3;
    [SerializeField] float respawnDelay = 1.5f;
    [SerializeField] float nextWaveDelay = 1.5f;

    // Events for the outside world (the ViewManager listens to them).
    public event System.Action<GameState> StateChanged;
    public event System.Action<int> LivesChanged;
    public event System.Action<int> WaveChanged;
    public event System.Action<int, int> ScoreChanged;

    public IInputProvider InputProvider { get; private set; } // the states use it

    ScoreManager score;
    IGameState currentState;
    IGameState menuState, playingState, pausedState, gameOverState;
    int lives;
    int wave;

    void Awake()
    {
        InputProvider = (IInputProvider)inputSource;
        score = new ScoreManager(new PlayerPrefsScoreStorage()); // dependency injection

        // We create the 4 states once and give them the GameManager (their "context").
        menuState = new MenuState(this);
        playingState = new PlayingState(this);
        pausedState = new PausedState(this);
        gameOverState = new GameOverState(this);
    }

    void OnEnable()
    {
        Asteroid.Destroyed += OnAsteroidDestroyed;
        ship.Destroyed += OnShipDestroyed;
        spawner.WaveCleared += OnWaveCleared;
        score.Changed += OnScoreChanged;
    }

    void OnDisable()
    {
        Asteroid.Destroyed -= OnAsteroidDestroyed;
        ship.Destroyed -= OnShipDestroyed;
        spawner.WaveCleared -= OnWaveCleared;
        score.Changed -= OnScoreChanged;
    }

    void Start()
    {
        ReturnToMenu(); // the game begins on the menu
    }

    // The whole old "switch (state)" became ONE line: the current state does the work.
    void Update()
    {
        if (currentState != null) currentState.Tick();
    }

    // ---------- Public actions (buttons and states call them) ----------

    public void StartGame()
    {
        StopAllCoroutines();

        score.Reset();
        lives = startingLives;
        wave = 1;

        spawner.ClearAll();
        ship.Respawn();
        spawner.SpawnWave(wave);

        LivesChanged?.Invoke(lives);
        WaveChanged?.Invoke(wave);
        ChangeState(playingState);
    }

    public void ReturnToMenu()
    {
        StopAllCoroutines();

        score.SaveIfBest();
        score.Reset();
        spawner.ClearAll();
        ship.gameObject.SetActive(false);

        ChangeState(menuState);
    }

    public void Pause() { ChangeState(pausedState); }
    public void Resume() { ChangeState(playingState); }

    // ---------- Reactions to events ----------

    void OnAsteroidDestroyed(Asteroid asteroid)
    {
        score.Add(asteroid.Points);
    }

    void OnScoreChanged(int current, int best)
    {
        ScoreChanged?.Invoke(current, best); // pass it on to whoever listens
    }

    void OnShipDestroyed()
    {
        lives--;
        LivesChanged?.Invoke(lives);

        if (lives <= 0) GameOver();
        else StartCoroutine(RespawnRoutine());
    }

    void OnWaveCleared()
    {
        StartCoroutine(NextWaveRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);
        ship.Respawn();
    }

    IEnumerator NextWaveRoutine()
    {
        yield return new WaitForSeconds(nextWaveDelay);
        wave++;
        WaveChanged?.Invoke(wave);
        spawner.SpawnWave(wave);
    }

    void GameOver()
    {
        score.SaveIfBest();
        ship.gameObject.SetActive(false);
        ChangeState(gameOverState);
    }

    // The ONLY place where the state changes: leave the old one, enter the new one, announce it.
    void ChangeState(IGameState next)
    {
        if (currentState != null) currentState.Exit();
        currentState = next;
        currentState.Enter();
        StateChanged?.Invoke(currentState.Id);
    }
}