using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder;

public class minigameScript : MonoBehaviour
{
    public PlayerController pc;
    private bool isInitialized;
    public bool isCompleted;
    public List<Sprite> sprites = new List<Sprite>();
    private SpriteRenderer sr;
    private minigameType mt;
    private DoorScript d;
    public void initializeMinigame(Vector3Int cellPos, PlayerController pc, minigameType mt, DoorScript d, spriteProjection minigameProjection)
    {
        isInitialized = true;
        isCompleted = true;
        sr = this.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = sprites[0];

        float rotation = 135f;
        Vector3 linearTransformation = Vector3.zero;
        switch (minigameProjection)
        {
            case spriteProjection.zWall:
                linearTransformation = new Vector3(0, 0, 0.52f);
                rotation = 0;
                break;
            case spriteProjection.xWall:
                linearTransformation = new Vector3(0.48f, 0, 0);
                rotation = 90;
                break;
            default:
                break;
        }

        //apply rotation & linear transformation
        sr.transform.localPosition += linearTransformation;
        sr.transform.localRotation = Quaternion.Euler(new Vector3(0, rotation, 0));

        this.pc = pc;
        this.mt = mt;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;
        //idk how to draw sprite
    }

    public void completeMinigame()
    {
        d.unlockDoor();
        isCompleted = true;
    }

    public void disableMinigame()
    {
        if(sr != null) sr.transform.localPosition = Vector3.zero;
        isInitialized = false;
        isCompleted = false;
    }

    public string getMinigameName()
    {
        if (mt == minigameType.glassCase) return "glass";
        else if (mt == minigameType.Numberpad) return "numberPad";
        else return "IDcardSwipe";
    }
}
