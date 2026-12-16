using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Experimental.GlobalIllumination;
using Unity.VisualScripting;

public class CameraScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerController pc;
    private GuardController gc;
    public GameObject lightGo;
    public MinigameManager mm;
    private List<Vector3Int> cameraCells;
    private bool isInitialized = false;
    private Vector3 currentDir;

    private float timerFromPosToPos = 2.0f;
    private float timeSinceLastPos = 0;
    private int currentPos = 0;
    private int nextPos = 0;
    private bool allowMoving = true;
    private float size;
    private bool killedPlayer = false;
    float timeSinceKill = 0;
    float timeSinceAlert = 0;
    float alertThreshold = 2f;

    float coneThreshold;

    private void Update()
    {
        if (!isInitialized || mm.inGame) return;
        //Debug.Log(cameraCells != null);
        //Debug.Log(cameraCells.Count > 1);
        //Debug.Log(gc != null);
        //move direction
        if(timeSinceKill + 3f < Time.time) killedPlayer = false;
        if (cameraCells != null && cameraCells.Count > 1 && allowMoving)
        {
            timeSinceLastPos += Time.deltaTime;
            if(timeSinceLastPos < timerFromPosToPos)
            {
                float t = timeSinceLastPos / timerFromPosToPos;
                t = Mathf.SmoothStep(0f, 1f, t);

                Vector3 posBetweenCells = Vector3.Lerp(VoxelMap.getPositionInWS(cameraCells[currentPos]), VoxelMap.getPositionInWS(cameraCells[nextPos]), t);
                currentDir = (posBetweenCells - this.transform.position).normalized;
                Quaternion newDir = Quaternion.LookRotation(currentDir);
                lightGo.transform.rotation = newDir;
            }
            else
            {
                timeSinceLastPos -= timerFromPosToPos;
                currentPos = nextPos;
                nextPos = (currentPos + 1) % cameraCells.Count;
            }
        }

        //camera sees player
        Vector3 playerDir = Vector3.Normalize((pc.gameObject.transform.position + Vector3.down) - this.transform.position);
        if (Vector3.Dot(currentDir, playerDir) >= coneThreshold && gc != null)
        {
            allowMoving = false;
            if(timeSinceAlert + alertThreshold < Time.time)
            {
                timeSinceAlert = Time.time;
                gc.instantAlert();
            }
        }
        else if (Vector3.Dot(currentDir, playerDir) >= coneThreshold)
        {
            if (!killedPlayer)
            {
                StartCoroutine(pc.playerDeath(playDeathType.cam));
                killedPlayer = true;
                timeSinceKill = Time.time;
            }
            else allowMoving = true;
        }
    }

    public void initializeCamera(bool isX, Vector3Int cellPos, PlayerController pc, GuardController gc, 
        List<Vector3Int> cameraCells, float timer, MinigameManager mm, float cameraSize, bool visibleSprite = true)
    {
        isInitialized = true;
        this.pc = pc;
        this.gc = gc;
        this.mm = mm;
        this.cameraCells = cameraCells;
        this.timerFromPosToPos = timer;
        this.size = cameraSize;
        timeSinceAlert = 0;
        lightGo.SetActive(true);
        Light sl = lightGo.GetComponent<Light>();
        
        sl.spotAngle = 18 * cameraSize;
        sl.innerSpotAngle = 18 * cameraSize - 5;
        coneThreshold = Mathf.Cos(sl.innerSpotAngle * 0.5f * Mathf.Deg2Rad);

        allowMoving = true;
        timeSinceLastPos = 0;
        currentPos = 0;
        nextPos = cameraCells.Count > 1 ? 1 : 0;
        //rotate and place on the back wall
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;
        currentDir = (VoxelMap.getPositionInWS(cameraCells[0]) - this.transform.position).normalized;
        lightGo.transform.rotation = Quaternion.LookRotation(currentDir);
        //this.transform.rotation = isX ? Quaternion.Euler(0, 90, 0) : Quaternion.Euler(0, 0, 0);
        if (!visibleSprite)
        {
            SpriteRenderer sr = this.GetComponent<SpriteRenderer>();
            sr.enabled = false;
        }
    }

    public void disableCamera()
    {
        lightGo.SetActive(false);
        allowMoving = true;
        isInitialized = false;
        this.transform.position = new Vector3(999, 999, 999);
        timeSinceLastPos = 0;
        currentPos = 0;
        size = 0;
        SpriteRenderer sr = this.GetComponent<SpriteRenderer>();
        sr.enabled = true;
    }
}
