using UnityEngine;



public class AsteroidBuilder
{
    readonly Asteroid prefab;  

    Vector2 position = Vector2.zero;
    AsteroidSize size = AsteroidSize.Large;
    Vector2 direction = Vector2.right;
    float speed = 1f;

    public AsteroidBuilder(Asteroid prefab)
    {
        this.prefab = prefab;
    }

    public AsteroidBuilder At(Vector2 position) { this.position = position; return this; }
    public AsteroidBuilder OfSize(AsteroidSize size) { this.size = size; return this; }
    public AsteroidBuilder WithSpeed(float speed) { this.speed = speed; return this; }

    public AsteroidBuilder MovingTowards(Vector2 direction)
    {
        // A zero direction would make a motionless asteroid, so use a safe default.
        this.direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        return this;
    }

    // Last step: really create the asteroid.
    public Asteroid Build()
    {
        Asteroid asteroid = Object.Instantiate(prefab, position, Quaternion.identity); // Unity's Prototype
        asteroid.Init(size, direction * speed);
        return asteroid;
    }
}