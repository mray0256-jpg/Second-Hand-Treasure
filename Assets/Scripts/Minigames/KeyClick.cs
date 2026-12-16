using UnityEngine;

public class KeyClick : MonoBehaviour
{
    public NumberCodeMinigame manager;
    public int keyIndex;

    public void Setup(NumberCodeMinigame gameManager, int index)
    {
        manager = gameManager;
        keyIndex = index;
    }
}