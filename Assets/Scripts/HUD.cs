using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public TMP_Text appleText;
    private int apples = 0;

    public void AddApple()
    {
        apples++;
        appleText.text = "Apples: " + apples;
    }
}
