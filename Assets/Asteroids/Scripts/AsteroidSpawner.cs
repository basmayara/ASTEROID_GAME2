using System.Collections.Generic;
using UnityEngine;

// Only job (SOLID S): create waves of asteroids and split them when destroyed.
public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField] Asteroid asteroidPrefab;  // the prefab = Unity's built-in Prototype
    [SerializeField] int firstWaveCount = 3;
    [SerializeField] float baseSpeed = 1.5f;

    readonly List<Asteroid> alive = new List<Asteroid>();
    int currentWave = 1;

    public event System.Action WaveCleared; // announced when the last asteroid dies

    void OnEnable() { Asteroid.Destroyed += OnAsteroidDestroyed; }   // start listening
    void OnDisable() { Asteroid.Destroyed -= OnAsteroidDestroyed; }  // stop listening

    public void SpawnWave(int wave)
    {
        currentWave = wave;
        int count = firstWaveCount + wave - 1;
        for (int i = 0; i < count; i++)
            Spawn(RandomEdgePoint(), AsteroidSize.Large);
    }

    public void ClearAll()
    {
        foreach (Asteroid a in alive)
            if (a != null) Destroy(a.gameObject);
        alive.Clear();
    }

    void Spawn(Vector2 position, AsteroidSize size)
    {
        float sizeFactor = 1f + (3 - (int)size) * 0.5f;  // small asteroids are faster
        float speed = (baseSpeed + currentWave * 0.2f) * sizeFactor * Random.Range(0.8f, 1.2f);

        Asteroid asteroid = new AsteroidBuilder(asteroidPrefab)
            .At(position)
            .OfSize(size)
            .MovingTowards(Random.insideUnitCircle)
            .WithSpeed(speed)
            .Build();

        alive.Add(asteroid);
    }

    void OnAsteroidDestroyed(Asteroid asteroid)
    {
        alive.Remove(asteroid);

        if (asteroid.Size > AsteroidSize.Small)
        {
            AsteroidSize smaller = (AsteroidSize)((int)asteroid.Size - 1);
            Spawn(asteroid.transform.position, smaller);
            Spawn(asteroid.transform.position, smaller);
        }

        if (alive.Count == 0)
            WaveCleared?.Invoke();
    }

    static Vector2 RandomEdgePoint()
    {
        float hw = ScreenBounds.HalfWidth;
        float hh = ScreenBounds.HalfHeight;

        if (Random.value < 0.5f) // left or right edge
            return new Vector2(Random.value < 0.5f ? -hw : hw, Random.Range(-hh, hh));

        return new Vector2(Random.Range(-hw, hw), Random.value < 0.5f ? -hh : hh); // top or bottom
    }
}