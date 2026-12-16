using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
public class PhysicsBoxScript : MonoBehaviour, ITriggerable
{
    Vector3Int currentCell;
    public triggerType triggerID = triggerType.spawnBoxes;
    public VoxelPathfinder pf;
    PlayerController pc;
    private bool isInitialized;
    public MapManager mm;
    public void initializeBox(Vector3Int cellPos, PlayerController pc, MapManager mini)
    {
        Debug.Log("Added box at: " + cellPos);
        isInitialized = true;
        this.pc = pc;
        mm = mini;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;
        pf = this.GetComponent<VoxelPathfinder>();
        pf.isDynamicBox = true;
        //sets box pos as a solid
        currentCell = cellPos;
        VoxelMap.validSpot[cellPos.x, cellPos.y, cellPos.z] = -1;
    }

    public void SetState(bool scratch)
    {
        Debug.Log("Attempting to initialize!");
        if(!isInitialized) mm.shouldBoxInitializeWhenTriggered(this.gameObject);
    }

    public void disableBox()
    {
        isInitialized = false;
    }

    //once player is interacting with box, triggers this function whenever
    //player interacts with grid (move to cell ...)
    public bool attemptMoveBox(Vector3Int targetBoxCell, Vector3Int playerPos)
    {
        if (!allowedCellList(targetBoxCell, playerPos, out Vector3Int targetCell, out Vector3Int finalBoxCell)) return false;
        pf.QueuePath(new List<Vector3Int> { finalBoxCell });
        pc.QueueCustomPath(new List<Vector3Int> { targetCell });
        recordTranslation(finalBoxCell);
        return true;
    }

    //private bool allowedCellList(Vector3Int targetBoxCell, Vector3Int playerPos, out Vector3Int targetCell, out Vector3Int finalBoxCell)

    public void highlightPositionsAroundActiveBox(Vector3Int playerCell)
    {
        Vector3 nullVec = new Vector3(999, 999, 999);
        Vector3Int adjVec = new Vector3Int(1, 0, 0);
        bool validAdj;
        //dot prod checks whether vector is in the same or negative direction
        //compares vec from player to box to the adjacency vector
        Vector3 dad = new Vector3((currentCell - playerCell).x, (currentCell - playerCell).y, (currentCell - playerCell).z);
        validAdj = Mathf.Abs(Vector3.Dot(dad.normalized, adjVec)) > 0.5f;
        if(VoxelMap.validateCell(currentCell + adjVec) && validAdj)
        {
            Vector3 wsAdja = VoxelMap.getPositionInWS(currentCell + adjVec);
            Shader.SetGlobalVector("_worldPos1", wsAdja);
        }
        else Shader.SetGlobalVector("_worldPos1", nullVec);


        adjVec = new Vector3Int(-1, 0, 0);
        validAdj = Mathf.Abs(Vector3.Dot(dad.normalized, adjVec)) > 0.5f;
        if(VoxelMap.validateCell(currentCell + adjVec) && validAdj)
        {
            Vector3 wsAdja = VoxelMap.getPositionInWS(currentCell + adjVec);
            Shader.SetGlobalVector("_worldPos2", wsAdja);
        }
        else Shader.SetGlobalVector("_worldPos2", nullVec);

        adjVec = new Vector3Int(0, 0, 1);
        validAdj = Mathf.Abs(Vector3.Dot(dad.normalized, adjVec)) > 0.5f;
        if(VoxelMap.validateCell(currentCell + adjVec) && validAdj)
        {
            Vector3 wsAdja = VoxelMap.getPositionInWS(currentCell + adjVec);
            Shader.SetGlobalVector("_worldPos3", wsAdja);
        }
        else Shader.SetGlobalVector("_worldPos3", nullVec);

        adjVec = new Vector3Int(0, 0, -1);
        validAdj = Mathf.Abs(Vector3.Dot(dad.normalized, adjVec)) > 0.5f;
        if(VoxelMap.validateCell(currentCell + adjVec) && validAdj)
        {
            Vector3 wsAdja = VoxelMap.getPositionInWS(currentCell + adjVec);
            Shader.SetGlobalVector("_worldPos4", wsAdja);
        }
        else Shader.SetGlobalVector("_worldPos4", nullVec);
        


    }

    private bool allowedCellList(Vector3Int targetBoxCell, Vector3Int playerPos, out Vector3Int targetCell, out Vector3Int finalBoxCell)
    {
        Vector3Int boxMovement = targetBoxCell - currentCell;
        targetCell = playerPos + boxMovement; 

        int dx = Mathf.Abs(playerPos.x - targetCell.x);
        int dy = Mathf.Abs(playerPos.y - targetCell.y);
        int dz = Mathf.Abs(playerPos.z - targetCell.z);

        finalBoxCell = currentCell;
        if (!(dx == 0 ^ dz == 0) || dy != 0)
        {
            targetCell = playerPos;
            return false;
        }

        int totalTranslations = Mathf.Abs(dx + dz);
        Debug.Log($"Before adjust: {boxMovement}");
        boxMovement.Clamp(-Vector3Int.one, Vector3Int.one);
        Vector3Int nextCell = currentCell;
        Vector3Int pPos = playerPos;
        Vector3Int tc = pPos;

        for (int i = 0; i < totalTranslations; i++)
        {
            Vector3Int currCell = nextCell;
            nextCell += boxMovement;

            pPos = tc;
            tc += boxMovement;

            //Debug.Log($"Checking move box from:{currCell} to {nextCell}");
            //Debug.Log($"Checking move player from:{pPos} to {tc}");

            //check individual cell
            if (!allowedCell(nextCell, currCell, pPos, boxMovement, tc))
            {
                if (i == 0) return false;
                targetCell = pPos;
                finalBoxCell = currCell;
                return true;
            }
        }
        finalBoxCell = targetBoxCell;
        return true;
    }

    private bool allowedCell(Vector3Int targetBoxCell, Vector3Int currentCell, Vector3Int playerPos, Vector3Int boxMovement, Vector3Int targetCell)
    {
        Vector3Int playerToBox = playerPos - currentCell;
        //ensure player is in one of the four adjacent tiles to currentCell
        int dx = Mathf.Abs(playerPos.x - currentCell.x);
        int dz = Mathf.Abs(playerPos.z - currentCell.z);
        if (dx + dz != 1) return false;

        //validate targetBoxCell and targetCell in map grid
        if (!VoxelMap.validCellWhenPushing(targetCell, targetBoxCell, currentCell)) return false;

        //player can move where box is now but not to any other cell
        if (VoxelMap.validSpot[targetCell.x, targetCell.y + 1, targetCell.z] < 0 && targetCell != currentCell) return false;

        //check diff in box locations (should only be ONE unit)

        if (Mathf.Abs(boxMovement.x) + Mathf.Abs(boxMovement.z) != 1) return false;
        
        //no verticle movement (maybe?)
        if (boxMovement.y != 0) return false;

        //ensure player pos and target cell are aligned (only shifting forward/backward)
        //vector from playerPos to targetCell

        //ensures box translation is along the same vector from the player to the box
        if (boxMovement != playerToBox && boxMovement != -playerToBox) return false;

        return true;
    }

    private void recordTranslation(Vector3Int newCell)
    {
        VoxelMap.modifyCell(currentCell, newCell);
        currentCell = newCell;
    }
}
