using UnityEngine;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct cameraInformation
{
    public List<Vector3Int> CameraPositions;
    public Vector3Int CameraCell;
    public float timeToMovePositions;
    public float cameraSize;
    public bool visible;
};


[System.Serializable]
public class TriggerTarget
{
    public triggerType type;
    public Vector2Int triggerRange;
}

[System.Serializable]
public class TriggerGroup
{
    public List<TriggerTarget> targets;
}

public enum minigameType
{ 
    glassCase,
    Swipe,
    Numberpad
}

public enum spriteProjection 
{ 
    none,
    xWall,
    zWall
};

[CreateAssetMenu(fileName = "RoomSO", menuName = "Scriptable Objects/RoomSO")]
public class RoomSO : ScriptableObject
{
    public GameObject room;
    public Vector3Int playerStart;
    public Vector3Int playerEnd;
    public bool isVent;

    //if empty no guard spawns
    public List<Vector3Int> guardPatrolLocations;

    //if empty no dog spawns
    public Vector3Int dogHomeBase;
    public List<Vector3Int> dogPatrolDirections;

    public Vector3Int createBoxesAtCell;
    public List<Vector3Int> physicsBoxSpawnLocations;

    public List<Vector3Int> lasersX;
    public List<Vector3Int> lasersZ;

    [SerializeField]
    public List<cameraInformation> cameras;

    public spriteProjection minigameProjection;
    public Vector3Int minigameLocation;
    public minigameType minigameType;

    public Vector3Int treasureLocation;
    public List<Sprite> treasureSprite;
    public spriteProjection treasureProjection;
    public float treasureScale = 1;
    public float moneyMultiplier = 1;

    public List<Vector3Int> furnitureLocations;

    public List<Vector3Int> pressurePlateLocations;
    public List<TriggerGroup> trigs;

    public bool[] voxels;
}
