using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
public class VoxelBaker : MonoBehaviour
{
    public GameObject room;

    private GameObject previouslyMadeRoom;

    private Vector3 center = new Vector3(0.5f, 0.5f, 0.5f);//center vs corner
    private Vector3 roomPivotOffset = new Vector3(-4f, -0.5f, -4f);//room has central pivot, want 0,0 to be corner
    private MeshCollider mc;

    public Vector3Int visualizeCellWithBox = Vector3Int.zero;

    public Vector3Int playerStart;
    public Vector3Int playerEnd;

    //if empty no guard spawns
    public List<Vector3Int> guardPatrolLocations;

    public Vector3Int dogHomeBase;
    public List<Vector3Int> dogPatrolDirections;

    public Vector3Int createBoxesAtCell;
    public List<Vector3Int> physicsBoxSpawnLocations;

    public List<Vector3Int> lasersX;
    public List<Vector3Int> lasersZ;

    [SerializeField]
    public List<cameraInformation> cameraInformation;

    public minigameType minigameType;
    public Vector3Int minigameLocation;
    public spriteProjection minigameProjection;

    public Vector3Int treasureLocation;
    public List<Sprite> treasureSprite;
    public spriteProjection treasureProjection;
    public float treasureScale = 1;

    public List<Vector3Int> furnitureLocations;

    public List<Vector3Int> pressurePlateLocations;

    [SerializeField]
    public List<TriggerGroup> trigs;

    public string roomName;
    

    //to change voxels must change the SO itself
    private bool[] voxels;

    //must rebake for effect
    public bool visualizeRoom;

    public void Bake(RoomSO so)
    {
        //creates temp room to raycast through
        if(previouslyMadeRoom != null) DestroyImmediate(previouslyMadeRoom);

        previouslyMadeRoom = (GameObject)PrefabUtility.InstantiatePrefab(room);
        mc = previouslyMadeRoom.GetComponent<MeshCollider>();

        createRoom();

        if(!visualizeRoom) DestroyImmediate(previouslyMadeRoom);

        so.room = room;
        so.playerStart = playerStart;
        so.playerEnd = playerEnd;
        so.guardPatrolLocations = guardPatrolLocations;
        so.physicsBoxSpawnLocations = physicsBoxSpawnLocations;
        so.furnitureLocations = furnitureLocations;
        so.voxels = voxels;
        so.lasersX = lasersX;
        so.lasersZ = lasersZ;
        so.cameras = cameraInformation; 
        so.minigameLocation = minigameLocation;
        so.minigameType = minigameType;
        so.treasureLocation = treasureLocation;
        so.treasureSprite = treasureSprite;
        so.furnitureLocations = furnitureLocations;
        so.treasureScale = treasureScale;
        so.treasureProjection = treasureProjection;
        so.minigameProjection = minigameProjection;
        so.minigameLocation = minigameLocation;
        so.trigs = trigs;
        so.pressurePlateLocations = pressurePlateLocations;
        so.dogHomeBase = dogHomeBase;
        so.dogPatrolDirections = dogPatrolDirections;
        so.createBoxesAtCell = createBoxesAtCell;
    }

    private void createRoom()
    {
        voxels = new bool[512];
        for (int x = 0; x < 8; x++)
        {
            for (int z = 0; z < 8; z++)
            {
                raycastThroughNoConvex(x, z);
            }
        }
        Debug.Log("Rebuilt map.");
    }

    private void raycastThroughNoConvex(int x, int z)
    {
        Vector3 localPoint = new Vector3(x, 8.0f, z) + roomPivotOffset + center;
        Vector3 worldPoint = mc.transform.TransformPoint(localPoint);
        //instantitate rays in world pos
        Ray ray = new Ray(worldPoint, Vector3.down);
        RaycastHit[] hits = Physics.RaycastAll(ray, 20f);
        if (hits.Length == 0) return;
        Vector3 currentHit = hits[0].point;// + 0.5f * Vector3.down;

        Debug.Log($"WS raycast: {worldPoint} in LS {localPoint} and hits at {currentHit.y} with hits: {hits.Length} and hit point {hits[0].point}");
        for (int y = 7; y >= 0; y--)
        {
            if (currentHit.y <= y)
            {
                voxels[x + y * 8 + z * 64] = true;
                Vector3 valid = new Vector3(x, y, z) + roomPivotOffset + center;
            }
            else voxels[x + y * 8 + z * 64] = false;
        }
        return;
    }

    private void OnDrawGizmos()
    {
        if(voxels != null && visualizeRoom && mc != null && voxels.Length == 512)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < 512; i++)
            {
                bool voxel = voxels[i];

                int x = i % 8;
                int y = (i / 8) % 8;
                int z = i / 64;

                Vector3 localPoint = new Vector3Int(x, y, z) + roomPivotOffset + center;

                if (!voxel) Gizmos.DrawWireCube(mc.transform.TransformPoint(localPoint), 0.8f * Vector3.one);
            }

            Gizmos.color = Color.blue;
            Vector3 boxPoint = visualizeCellWithBox + roomPivotOffset + center;
            Gizmos.DrawCube(mc.transform.TransformPoint(boxPoint), 1.5f * Vector3.one);
        }
    }
}
#endif