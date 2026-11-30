using UnityEngine;

public enum AsteroidSize
{
    Small = 1,
    Medium = 2,
    Large = 3
}


public class Asteroid : SpaceObject
{

    public static event System.Action<Asteroid> Destroyed;

    public AsteroidSize Size { get; private set; }

    public int Points => Size switch
    {
        AsteroidSize.Large => 20,
        AsteroidSize.Medium => 50,
        _ => 100
    };

    bool hit;

   
    public void Init(AsteroidSize size, Vector2 initialVelocity)
    {
        Size = size;
        velocity = initialVelocity;

        float scale = size switch
        {
            AsteroidSize.Large => 1.6f,
            AsteroidSize.Medium => 0.9f,
            _ => 0.5f
        };
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void Hit()
    {
        if (hit) return;
        hit = true;
        Destroyed?.Invoke(this);
        Destroy(gameObject);
    }
}