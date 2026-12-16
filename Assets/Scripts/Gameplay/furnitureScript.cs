using UnityEngine;
using System.Collections.Generic;

public class furnitureScript : MonoBehaviour
{
    public PlayerController pc;
    public SpriteRenderer spr;

    public List<Sprite> furnitureOptions;
    private bool isInitialized;
    public void initializeFurn(Vector3Int cellPos, PlayerController pc)
    {
        spr = this.GetComponent<SpriteRenderer>();
        spr.sprite = furnitureOptions[Random.Range(0, furnitureOptions.Count)];
        isInitialized = true;
        this.pc = pc;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center + 0.5f * Vector3.down;

        //disables entire column
        for(int i = 0; i < 8; i++)
        {
            VoxelMap.validSpot[cellPos.x, i, cellPos.z] = -1;
        }
    }

    public void disableFurn()
    {
        isInitialized = false;
    }
}
