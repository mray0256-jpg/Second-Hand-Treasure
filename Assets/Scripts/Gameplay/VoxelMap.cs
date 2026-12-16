using System.Collections.Generic;
using UnityEngine;

public enum dynamicCellType
{
    physicsBox
};

public static class VoxelMap
{
    public static Vector3 center = new Vector3(0.5f, 0.5f, 0.5f);
    public static Vector3 roomOffset = new Vector3(-4f, -0.5f, -4f);
    private static List<Vector3Int> laserLocations;
    //private static GameObject currentRoom;
    public static int[,,] validSpot;
    private static MeshCollider mc;

    public static void initializeRoomSO(RoomSO room, GameObject go)
    {
        validSpot ??= new int[8, 8, 8];
        mc = go.GetComponent<MeshCollider>();
        for (int i = 0; i < 512; i++)
        {
            bool voxel = room.voxels[i];

            int x = i % 8;
            int y = (i / 8) % 8;
            int z = i / 64;

            validSpot[x, y, z] = voxel ? 0 : -1;
        }
        laserLocations ??= new List<Vector3Int>();
        laserLocations.Clear();
        foreach (Vector3Int laserPos in room.lasersX) { validSpot[laserPos.x, laserPos.y, laserPos.z] = 20; laserLocations.Add(laserPos); }
        foreach (Vector3Int laserPos in room.lasersZ) { validSpot[laserPos.x, laserPos.y, laserPos.z] = 20; laserLocations.Add(laserPos); }
    }

    public static bool validateCell(Vector3Int point)
    {
        if (point.x > 7 || point.x < 0 || point.y > 7 || point.y < 0 || point.z > 7 || point.z < 0) return false;
        return true;
    }

    public static bool getPositionInGrid(Vector3 pointWS, out Vector3Int point)
    {
        point = Vector3Int.FloorToInt(mc.transform.InverseTransformPoint(pointWS) - roomOffset);
        if (point.x > 7 || point.x < 0 || point.y > 7 || point.y < 0 || point.z > 7 || point.z < 0) return false;
        return true;
    }

    public static Vector3 getPositionInWS(Vector3Int cell)
    {
        return mc.transform.TransformPoint(cell) + roomOffset;
    }

    //characters stand atop the cell, not in the center of it
    public static Vector3 getWSforCharacters(Vector3Int cell)
    {
        return getPositionInWS(cell) + center + Vector3.up;
    }
    public static bool isCellAir(Vector3Int tile)
    {
        if(!validateCell(tile)) return false;
        if (tile.y == 7 || tile.y == 0) return false;//cannot be in the floor or ceiling
        if (validSpot[tile.x, tile.y, tile.z] < 0 || validSpot[tile.x, tile.y + 1, tile.z] < 0) return false;//blocks in the location
        if (validSpot[tile.x, tile.y - 1, tile.z] >= 0) return false;//no floor
        return true;
    }
    public static bool validCellWhenPushing(Vector3Int newPlayerCell, Vector3Int newBoxCell, Vector3Int oldBoxCell)
    {
        if (!validateCell(newPlayerCell)) return false;
        if (newPlayerCell.y == 7 || newPlayerCell.y == 0) return false;//cannot be in the floor or ceiling
        if (validSpot[newPlayerCell.x, newPlayerCell.y + 1, newPlayerCell.z] < 0) return false;//blocks in the way
        if(newPlayerCell != oldBoxCell)
        {
            if (validSpot[newPlayerCell.x, newPlayerCell.y, newPlayerCell.z] < 0) return false;//player walking into preexisting block
        }
        if (validSpot[newPlayerCell.x, newPlayerCell.y - 1, newPlayerCell.z] >= 0) return false;//no floor

        if (validSpot[oldBoxCell.x, oldBoxCell.y + 1, oldBoxCell.z] < 0) return false;//block above old location

        if (!validateCell(newBoxCell)) return false;
        if (newBoxCell.y == 7 || newBoxCell.y == 0) return false;//cannot be in the floor or ceiling
        if (validSpot[newBoxCell.x, newBoxCell.y, newBoxCell.z] < 0) return false;//blocks in the location
        if (validSpot[newBoxCell.x, newBoxCell.y - 1, newBoxCell.z] >= 0) return false;//no floor

        return true;
    }

    public static void disableLocation(Vector3Int cell)
    {
        if (!validateCell(cell)) return;
        validSpot[cell.x, cell.y, cell.z] = 0;
    }

    public static void enableLocation(Vector3Int cell, int newCost)
    {
        if (!validateCell(cell) || validSpot[cell.x, cell.y, cell.z] != 0) return;
        validSpot[cell.x, cell.y, cell.z] = newCost;
    }

    //sets prev to air and new to solid
    public static void modifyCell(Vector3Int prevCell, Vector3Int newCell)
    {
        if (validSpot == null) return;
        if(validSpot[prevCell.x, prevCell.y, prevCell.z] > 0)
        {
            Debug.LogError($"Nothing at cell {prevCell} to begin with!");
            return;
        }

        if(!laserLocations.Contains(prevCell)) validSpot[prevCell.x, prevCell.y, prevCell.z] = 0;
        else validSpot[prevCell.x, prevCell.y, prevCell.z] = 20;
        validSpot[newCell.x, newCell.y, newCell.z] = -1;
    }
}
