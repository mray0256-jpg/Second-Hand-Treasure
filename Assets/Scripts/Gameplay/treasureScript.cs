using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class treasureScript : MonoBehaviour
{
    public PlayerController pc;
    public SpriteRenderer spr;

    private bool isInitialized;
    public bool isStolen;
    public GameObject gasf;
    public void initializeTreasure(Vector3Int cellPos, PlayerController pc, List<Sprite> treasureSprite, bool b, spriteProjection projection, float scale = 1)
    {
        float rotation = 135f;
        Vector3 linearTransformation = Vector3.zero;
        switch (projection)
        {
            case spriteProjection.zWall:
                linearTransformation = new Vector3(0, 0, 0.5f);
                rotation = 0;
                break;
            case spriteProjection.xWall:
                linearTransformation = new Vector3(0.5f, 0, 0);
                rotation = 90;
                break;
            default:
                break;
        }
        //apply rotation & linear transformation

        spr.transform.localPosition += linearTransformation;
        spr.transform.localRotation = Quaternion.Euler(new Vector3(0, rotation, 0));

        spr.sprite = treasureSprite[Random.Range(0, treasureSprite.Count)];
        Vector2 maxSize = new Vector2(1f, 1f);
        Vector2 spriteSize = spr.sprite.bounds.size;
        Vector2 spriteASdgSize = gasf.GetComponent<SpriteRenderer>().sprite.bounds.size;

        float scl = Mathf.Min(
            maxSize.x / spriteSize.x,
            maxSize.y / spriteSize.y);

        float Asdscl = Mathf.Min(
            maxSize.x / spriteASdgSize.x,
            maxSize.y / spriteASdgSize.y);

        spr.transform.localScale = Vector3.one * scl * scale;
        isInitialized = true;
        isStolen = false;
        this.pc = pc;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;

        //this.transform.localScale *= scale;
        gasf.SetActive(b);
        gasf.transform.localScale = Vector3.one * Asdscl * scale;
        gasf.transform.localPosition += linearTransformation;
        gasf.transform.localRotation = Quaternion.Euler(new Vector3(0, rotation, 0));

        //enable colldiers...
        //idk how to draw sprite
        BoxCollider[] colliders = GetComponentsInChildren<BoxCollider>();
        foreach (BoxCollider box in colliders)
        {
            box.enabled = false;
        }
    }

    public void disableTreasure()
    {
        isInitialized = false;
        isStolen = false;
        spr.transform.localScale = Vector3.one;
        gasf.SetActive(true);
        spr.transform.localPosition = new Vector3(0, -0.5f, 0);
        gasf.transform.localPosition = new Vector3(-0.03f, -0.5f, 0.12f);
    }

    public void disableBars()
    {
        gasf.SetActive(false);
        BoxCollider[] colliders = GetComponentsInChildren<BoxCollider>();
        foreach (BoxCollider box in colliders)
        {
            box.enabled = true;
        }
        gasf.transform.localScale = Vector3.one;
    }

    public float getRandomTreasureValue()
    {
        return UnityEngine.Random.Range(250, 750);
    }

    //public string getMinigameName()
    //{
    //    if (mt == minigameType.glassCase) return "glass";
    //    else if (mt == minigameType.Numberpad) return "numberPad";
    //    else return "IDcardSwipe";
    //}
}
