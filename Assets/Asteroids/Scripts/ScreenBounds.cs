using UnityEngine;

// Static helper: size of the screen in world units + screen wrapping.
// Static class = no object, no state to protect, so no need for a Singleton.
public static class ScreenBounds
{
    static Camera cam; // cache: Camera.main is slow, so we look it up only once

    static Camera Cam
    {
        get
        {
            if (cam == null) cam = Camera.main;
            return cam;
        }
    }

    public static float HalfHeight => Cam.orthographicSize;               
    public static float HalfWidth => Cam.orthographicSize * Cam.aspect;   // height * (width/height)

    public static void Wrap(Transform t, float margin = 0.5f)
    {
        Vector3 p = t.position;
        float hw = HalfWidth + margin;
        float hh = HalfHeight + margin;

        if (p.x > hw) p.x = -hw;
        else if (p.x < -hw) p.x = hw;

        if (p.y > hh) p.y = -hh;
        else if (p.y < -hh) p.y = hh;

        t.position = p;
    }
}