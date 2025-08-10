using UnityEngine;

public class DropZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Draggable"))
        {
            Debug.Log("Fruit Dropped in Basket!");
            Destroy(other.gameObject); // Collect it
        }
    }
}
