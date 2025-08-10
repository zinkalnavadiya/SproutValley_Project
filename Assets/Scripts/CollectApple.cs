using UnityEngine;

public class CollectApple : MonoBehaviour
{
    public ScoreManager scoreManager;
    private AudioSource audioSource;
    private bool collected = false;

    void Start()
    {
        if (scoreManager == null)
        {
            scoreManager = FindFirstObjectByType<ScoreManager>();
        }

        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!collected && other.CompareTag("Player"))
        {
            collected = true;
            scoreManager.AddScore(1);

            if (audioSource != null)
            {
                audioSource.Play();
            }

            // Disable visual and collider immediately
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // Destroy after sound finishes
            Destroy(gameObject, audioSource.clip.length);
        }
    }
}
