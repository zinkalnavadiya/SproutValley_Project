using UnityEngine;

public class CollectApple : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Apple collected!");
            Destroy(gameObject); // remove the apple from the scene
        }
    }
}
