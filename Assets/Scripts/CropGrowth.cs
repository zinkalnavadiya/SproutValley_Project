using UnityEngine;

public class CropGrowth : MonoBehaviour
{
    public Sprite[] growthStages;
    public float timeBetweenStages = 5f;

    private int currentStage = 0;
    private float timer = 0f;
    private SpriteRenderer sr;

    public bool isWatered = false; // New flag

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = growthStages[currentStage];
    }

    void Update()
    {
        if (!isWatered) return; // Only grow if watered

        timer += Time.deltaTime;

        if (timer >= timeBetweenStages && currentStage < growthStages.Length - 1)
        {
            currentStage++;
            sr.sprite = growthStages[currentStage];
            timer = 0f;
            isWatered = false; // Needs to be watered again for next stage
        }
    }

    public void WaterCrop()
    {
        isWatered = true;
        Debug.Log("Crop has been watered!");
    }

    public bool IsFullyGrown()
    {
        return currentStage == growthStages.Length - 1;
    }
}
