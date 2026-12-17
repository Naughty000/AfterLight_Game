using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance { get; private set; }

    void Awake() { Instance = this; }

    public void SpawnBurst(Vector3 position, Color color, int amount = 15)
    {
        for (int i = 0; i < amount; i++)
        {
            // Create a tiny square sprite using our Art helper. 
            // 10 is the sorting order, meaning it draws ON TOP of everything else.
            var go = Art.Box("Particle", position, new Vector2(0.15f, 0.15f), color, 10);

            // Add physics to it so it flies out and falls down
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 1.5f;

            // Give it a random direction to fly in (mostly upwards)
            Vector2 randomDir = new Vector2(Random.Range(-5f, 5f), Random.Range(2f, 7f));
            rb.linearVelocity = randomDir;

            // Destroy the square after 0.5 seconds so the game doesn't lag
            Destroy(go, 0.5f);
        }
    }
}