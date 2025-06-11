using UnityEngine;

public class CropWatering : MonoBehaviour
{
    public float interactRange = 1.5f;
    public KeyCode waterKey = KeyCode.E;

    void Update()
    {
        if (Input.GetKeyDown(waterKey))
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

            foreach (var hit in hits)
            {
                CropGrowth crop = hit.GetComponent<CropGrowth>();
                if (crop != null)
                {
                    crop.WaterCrop();
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
