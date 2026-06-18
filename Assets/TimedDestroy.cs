using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    public float lifetime = 20f; // Kitne seconds baad destroy ho

    void Start()
    {
        // Lifetime seconds baad ye object delete ho jayega
        Destroy(gameObject, lifetime);
    }
}