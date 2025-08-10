using UnityEngine;

public class GoldenApple : MonoBehaviour
{
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.yellow;
            Debug.Log("Golden Apple glowing yellow!");
        }
        else
        {
            Debug.LogWarning("SpriteRenderer not found on GoldenApple!");
        }

        // Optionally destroy after timeout
        Invoke("DestroySelf", 5f); // Golden apple lasts 5 seconds
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Golden Apple Collected!");

            // TODO: Add points or effects here
            Destroy(gameObject);
        }
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }
}
