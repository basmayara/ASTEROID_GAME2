using UnityEngine;

// =====================================================================
// PATTERN: STATE
//
// Problem: before, GameManager.Update had a big "switch (state)" with all the rules.
// Every new state meant editing that switch (against SOLID O).
//
// Solution: each state is its own small class with the same 3 methods:
//   Enter() : what to do when we ENTER this state
//   Tick()  : what to do EVERY FRAME while we are in it
//   Exit()  : what to do when we LEAVE it
// The GameManager just keeps "the current state" and calls Tick() on it.
// The same key (like P) can do different things depending on the state, with no "if".
// =====================================================================
public interface IGameState
{
    GameState Id { get; }  // the label, used by the view
    void Enter();
    void Tick();
    void Exit();
}

public class MenuState : IGameState
{
    readonly GameManager game;
    public MenuState(GameManager game) { this.game = game; }

    public GameState Id => GameState.Menu;
    public void Enter() { Time.timeScale = 1f; }
    public void Tick() { if (game.InputProvider.ConfirmPressed) game.StartGame(); } // Enter starts
    public void Exit() { }
}

public class PlayingState : IGameState
{
    readonly GameManager game;
    public PlayingState(GameManager game) { this.game = game; }

    public GameState Id => GameState.Playing;
    public void Enter() { Time.timeScale = 1f; }
    public void Tick() { if (game.InputProvider.PausePressed) game.Pause(); }       // P pauses
    public void Exit() { }
}

public class PausedState : IGameState
{
    readonly GameManager game;
    public PausedState(GameManager game) { this.game = game; }

    public GameState Id => GameState.Paused;
    public void Enter() { Time.timeScale = 0f; }   // freeze everything
    public void Tick() { if (game.InputProvider.PausePressed) game.Resume(); }      // P resumes
    public void Exit() { Time.timeScale = 1f; }    // always unfreeze when leaving
}

public class GameOverState : IGameState
{
    readonly GameManager game;
    public GameOverState(GameManager game) { this.game = game; }

    public GameState Id => GameState.GameOver;
    public void Enter() { Time.timeScale = 1f; }
    public void Tick() { if (game.InputProvider.ConfirmPressed) game.StartGame(); } // Enter restarts
    public void Exit() { }
}