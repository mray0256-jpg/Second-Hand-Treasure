using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public PlayerController pc;
    private bool isInitialized;
    public bool isUnlocked;
    public List<Sprite> sprites = new List<Sprite>();
    private SpriteRenderer sr;
    public void initializeDoor(Vector3Int cellPos, PlayerController pc)
    {
        isInitialized = true;
        isUnlocked = false;
        sr = this.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = sprites[0];
        this.pc = pc;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;
        //idk how to draw sprite
    }

    public void unlockDoor()
    {
        isUnlocked = true;
        sr.sprite = sprites[1];
    }

    public void disableDoor()
    {
        isInitialized = false;
        isUnlocked = false;
    }
}
