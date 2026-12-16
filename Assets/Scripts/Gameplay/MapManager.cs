using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Data;
using Unity.VisualScripting;
using UnityEngine.Rendering;


//this script owns each level and all of its components
public class MapManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject currentMap;
    public GameObject player;
    public GameObject gameManager;

    public GameObject guardPrefab;
    public GameObject dogPrefab;
    public GameObject physicsBoxPrefab;
    public GameObject laserPrefab;
    public GameObject cameraPrefab;
    public GameObject doorPrefab;
    public GameObject ventPrefab;

    public GameObject glassPrefab;
    public GameObject swipePrefab;
    public GameObject keypadPrefab;

    public GameObject treasurePrefab;
    public GameObject furniturePrefab;

    public GameObject pressurePlatePrefab;

    public MinigameManager mm;
    private RoomSO currentRoom;

    private int maxGuards = 1;
    private int maxDogs = 1;
    private int maxBoxes = 5;
    private int maxLasers = 42;
    private int maxCameras = 5;
    private int maxFurniture = 10;
    private int maxPressurePlates = 5;

    private List<GameObject> guardPool;
    private List<GameObject> dogPool;
    public List<GameObject> boxPool;
    public List<GameObject> laserPool;
    public List<GameObject> cameraPool;
    private List<GameObject> doorPool;
    private List<GameObject> minigamePool;
    private List<GameObject> treasurePool;
    private List<GameObject> furniturePool;
    private List<GameObject> pressurePlatePool;

    private Vector3 unusedLocation = new Vector3(-10, -10, -10);
    private int boxesInUse = 0;
    private Vector3Int boxSpawnLoc;

    void Awake()
    {
        guardPool = new List<GameObject>();
        dogPool = new List<GameObject>();
        boxPool = new List<GameObject>();
        laserPool = new List<GameObject>();
        cameraPool = new List<GameObject>();
        doorPool = new List<GameObject>();
        minigamePool = new List<GameObject>();
        treasurePool = new List<GameObject>();
        furniturePool = new List<GameObject>();
        pressurePlatePool = new List<GameObject>();
        for (int i = 0; i < maxGuards; i++) { guardPool.Add(Instantiate(guardPrefab, this.transform)); guardPool[i].transform.localPosition = unusedLocation; }
        for (int i = 0; i < maxDogs; i++) { dogPool.Add(Instantiate(dogPrefab, this.transform)); dogPool[i].transform.localPosition = unusedLocation; }
        for (int i = 0; i < maxBoxes; i++) { boxPool.Add(Instantiate(physicsBoxPrefab, this.transform)); boxPool[i].transform.localPosition = unusedLocation; boxPool[i].GetComponent<PhysicsBoxScript>().mm = this; }
        for (int i = 0; i < maxLasers; i++) { laserPool.Add(Instantiate(laserPrefab, this.transform)); laserPool[i].transform.localPosition = unusedLocation; }
        for (int i = 0; i < maxCameras; i++) { cameraPool.Add(Instantiate(cameraPrefab, this.transform)); cameraPool[i].transform.localPosition = unusedLocation; }
        for (int i = 0; i < maxFurniture; i++) { furniturePool.Add(Instantiate(furniturePrefab, this.transform)); furniturePool[i].transform.localPosition = unusedLocation; }
        for (int i = 0; i < maxPressurePlates; i++) { pressurePlatePool.Add(Instantiate(pressurePlatePrefab, this.transform)); pressurePlatePool[i].transform.localPosition = unusedLocation; }
        doorPool.Add(Instantiate(doorPrefab, this.transform)); doorPool[0].transform.localPosition = unusedLocation;
        doorPool.Add(Instantiate(ventPrefab, this.transform)); doorPool[1].transform.localPosition = unusedLocation;

        minigamePool.Add(Instantiate(glassPrefab, this.transform)); minigamePool[0].transform.localPosition = unusedLocation;
        minigamePool.Add(Instantiate(swipePrefab, this.transform)); minigamePool[1].transform.localPosition = unusedLocation;
        minigamePool.Add(Instantiate(keypadPrefab, this.transform)); minigamePool[2].transform.localPosition = unusedLocation;

        treasurePool.Add(Instantiate(treasurePrefab, this.transform)); treasurePool[0].transform.localPosition = unusedLocation;
    }

    public void loadRoom(RoomSO nextRoom)
    {
        if (currentMap != null) Destroy(currentMap);

        currentMap = Instantiate(nextRoom.room, this.transform);
        currentMap.transform.localPosition = Vector3.zero;
        currentMap.name = nextRoom.name;
        currentRoom = nextRoom;

        resetExtras();
        VoxelMap.initializeRoomSO(nextRoom, currentMap);

        PlayerController pc = player.GetComponent<PlayerController>();
        pc.setPos(VoxelMap.getWSforCharacters(nextRoom.playerStart) + 0.5f * Vector3.down);

        //prepare guards
        GuardController gc = null;
        for (int i = 0; i < maxGuards; i++)
        {
            if (nextRoom.guardPatrolLocations == null || nextRoom.guardPatrolLocations.Count <= i) break;
            gc = guardPool[i].GetComponent<GuardController>();
            gc.initializeGuard(nextRoom.guardPatrolLocations[0], nextRoom.guardPatrolLocations, player, gameManager.GetComponent<AudioSource>(), mm);
        }

        //prepare dogs
        DogScript dscr;
        for (int i = 0; i < maxDogs; i++)
        {
            if (nextRoom.dogPatrolDirections == null || nextRoom.dogPatrolDirections.Count <= i) break;
            dscr = dogPool[i].GetComponent<DogScript>();
            dscr.initializeDoggie(nextRoom.dogHomeBase, nextRoom.dogPatrolDirections, player, gameManager.GetComponent<AudioSource>(), mm);
        }

        //prepare lasers
        int laserPoolIdx = 0;

        //x
        if (nextRoom.lasersX != null)
        {
            for (int i = 0; i < nextRoom.lasersX.Count && laserPoolIdx < maxLasers; i++, laserPoolIdx++)
            {
                LaserScript ls = laserPool[laserPoolIdx].GetComponent<LaserScript>();
                ls.initializeLaser(true, nextRoom.lasersX[i], pc);
            }
        }

        //z
        if (nextRoom.lasersZ != null)
        {
            for (int i = 0; i < nextRoom.lasersZ.Count && laserPoolIdx < maxLasers; i++, laserPoolIdx++)
            {
                LaserScript ls = laserPool[laserPoolIdx].GetComponent<LaserScript>();
                ls.initializeLaser(false, nextRoom.lasersZ[i], pc);
            }
        }

        //prepare boxes
        for (int i = 0; i < maxBoxes; i++)
        {
            if (nextRoom.physicsBoxSpawnLocations == null || nextRoom.physicsBoxSpawnLocations.Count <= i) break;
            PhysicsBoxScript pbs = boxPool[i].GetComponent<PhysicsBoxScript>();
            pbs.initializeBox(nextRoom.physicsBoxSpawnLocations[i], pc, this);
        }
        boxesInUse = nextRoom.physicsBoxSpawnLocations.Count;
        boxSpawnLoc = nextRoom.createBoxesAtCell;

        //prepare cameras
        for (int i = 0; i < maxCameras; i++)
        {
            if (nextRoom.cameras == null || nextRoom.cameras.Count <= i) break;
            CameraScript cams = cameraPool[i].GetComponent<CameraScript>();
            cams.initializeCamera(true, nextRoom.cameras[i].CameraCell, pc, gc, nextRoom.cameras[i].CameraPositions, nextRoom.cameras[i].timeToMovePositions, mm, nextRoom.cameras[i].cameraSize, nextRoom.cameras[i].visible);
        }

        //prepare door, if it's pos is higher than 1 is a vent
        DoorScript d;
        if(nextRoom.isVent) d = doorPool[1].GetComponent<DoorScript>();
        else d = doorPool[0].GetComponent<DoorScript>();
        d.initializeDoor(nextRoom.playerEnd, pc);
        pc.setDoor(d);

        //prepare minigame
        minigameScript ms;
        if (nextRoom.minigameType == minigameType.glassCase) ms = minigamePool[0].GetComponent<minigameScript>();
        else if (nextRoom.minigameType == minigameType.Swipe) ms = minigamePool[1].GetComponent<minigameScript>();
        else ms = minigamePool[2].GetComponent<minigameScript>();
        ms.initializeMinigame(nextRoom.minigameLocation, pc, nextRoom.minigameType, d, nextRoom.minigameProjection);

        //prepare treasure
        treasureScript treas = treasurePool[0].GetComponent<treasureScript>();
        
        treas.initializeTreasure(nextRoom.treasureLocation, pc, nextRoom.treasureSprite, 
            nextRoom.minigameType == minigameType.Swipe || nextRoom.minigameType == minigameType.Numberpad, nextRoom.treasureProjection, nextRoom.treasureScale);

        pc.setTreas(treas);

        //prepare furniture
        for (int i = 0; i < maxFurniture; i++)
        {
            if (nextRoom.furnitureLocations == null || nextRoom.furnitureLocations.Count <= i) break;
            furnitureScript furn = furniturePool[i].GetComponent<furnitureScript>();
            furn.initializeFurn(nextRoom.furnitureLocations[i], pc);
        }

        //prepare pressure plates
        for (int i = 0; i < maxPressurePlates; i++)
        {
            if (nextRoom.pressurePlateLocations == null || nextRoom.pressurePlateLocations.Count <= i) break;
            PressurePlateScript pps = pressurePlatePool[i].GetComponent<PressurePlateScript>();
            pps.initializePlate(nextRoom.pressurePlateLocations[i], pc, nextRoom.trigs[i], this, gameManager.GetComponent<AudioSource>());
        }
    }

    public float getMultiplier()
    {
        if (currentMap == null) return 1.0f;
        return Mathf.Max(currentRoom.moneyMultiplier, 1.0f);
    }

    public void shouldBoxInitializeWhenTriggered(GameObject box)
    {
        int idx = boxPool.IndexOf(box);
        if(idx == boxesInUse && VoxelMap.validSpot[boxSpawnLoc.x, boxSpawnLoc.y, boxSpawnLoc.z] == 0)
        {
            Debug.Log("Spawning box: " + idx);
            PhysicsBoxScript pbs = box.GetComponent<PhysicsBoxScript>();
            PlayerController pc = player.GetComponent<PlayerController>();
            pbs.initializeBox(boxSpawnLoc, pc, this);
            boxesInUse++;
        }
    }

    public List<ITriggerable> getTrigger(TriggerTarget t)
    {
        List<GameObject> obj = getObjects(t.type);
        if (obj == null) return null;
        Vector2Int num = t.triggerRange;
        List<ITriggerable> newPool = new();
        for(int i = num.x; i < Mathf.Min(obj.Count, num.y); i++)
        {
            newPool.Add(obj[i].GetComponent<ITriggerable>());
        }
        return newPool;
    }

    private List<GameObject> getObjects(triggerType type)
    {
        switch (type)
        {
            case (triggerType.laser):
                return laserPool;
            case (triggerType.guard):
                return dogPool;
            case (triggerType.spawnBoxes):
                return boxPool;
            default:
                return null;
        }
    }

    public void resetExtras()
    {
        //reset guards
        for (int i = 0; i < maxGuards; i++)
        {
            if(guardPool == null) Debug.Log("nullout of bounds >:(");
            if (i >= guardPool.Count) Debug.Log("out of bounds >:(");
            guardPool[i].transform.localPosition = unusedLocation;
            GuardController gc = guardPool[i].GetComponent<GuardController>();
            gc.disableGuard();
        }

        //reset dogs
        for (int i = 0; i < maxDogs; i++)
        {
            if (dogPool == null) Debug.Log("nullout of bounds >:(");
            if (i >= dogPool.Count) Debug.Log("out of bounds >:(");
            dogPool[i].transform.localPosition = unusedLocation;
            DogScript dscr = dogPool[i].GetComponent<DogScript>();
            dscr.disableDog();
        }

        //reset boxes
        for (int i = 0; i < maxBoxes; i++)
        {
            if (boxPool == null) Debug.Log("nullout of bounds >:(");
            if (i >= boxPool.Count) Debug.Log("out of bounds >:(");
            boxPool[i].transform.localPosition = unusedLocation;
            PhysicsBoxScript pbs = boxPool[i].GetComponent<PhysicsBoxScript>();
            pbs.disableBox();
        }

        //reset lasers
        for (int i = 0; i < maxLasers; i++)
        {
            if (laserPool == null) Debug.Log("nullout of bounds >:(");
            if (i >= laserPool.Count) Debug.Log("out of bounds >:(");
            laserPool[i].transform.localPosition = unusedLocation;
            LaserScript ls = laserPool[i].GetComponent<LaserScript>();
            ls.disableLaser();
        }

        //reset cameras
        for (int i = 0; i < maxCameras; i++)
        {
            if (cameraPool == null) Debug.Log("nullout of bounds >:(");
            if (i >= cameraPool.Count) Debug.Log("out of bounds >:(");
            cameraPool[i].transform.localPosition = unusedLocation;
            CameraScript cams = cameraPool[i].GetComponent<CameraScript>();
            cams.disableCamera();
        }

        for (int i = 0; i < 2; i++)
        {
            doorPool[i].transform.localPosition = unusedLocation;
            DoorScript d = doorPool[i].GetComponent<DoorScript>();
            d.disableDoor();
        }

        //reset minigames
        for(int i = 0; i < 3; i++)
        {
            minigamePool[i].SetActive(true);
            minigamePool[i].transform.localPosition = unusedLocation;
            minigameScript ms = minigamePool[i].GetComponent<minigameScript>();
            ms.disableMinigame();
        }

        //reset treasure
        treasurePool[0].SetActive(true);
        treasurePool[0].transform.localPosition = unusedLocation;
        treasureScript treas = treasurePool[0].GetComponent<treasureScript>();
        treas.disableTreasure();

        //reset furn
        for (int i = 0; i < maxFurniture; i++)
        {
            furniturePool[i].SetActive(true);
            furniturePool[i].transform.localPosition = unusedLocation;
            furnitureScript fs = furniturePool[i].GetComponent<furnitureScript>();
            fs.disableFurn();
        }

        //reset pressure plates
        for(int i = 0; i < maxPressurePlates; i++)
        {
            pressurePlatePool[i].SetActive(true);
            pressurePlatePool[i].transform.localPosition = unusedLocation;
            PressurePlateScript pps = pressurePlatePool[i].GetComponent<PressurePlateScript>();
            pps.disablePlate();
        }
    }
}
