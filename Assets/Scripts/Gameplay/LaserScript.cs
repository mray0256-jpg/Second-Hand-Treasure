using UnityEngine;

public class LaserScript : MonoBehaviour, ITriggerable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerController pc;
    private bool isInitialized;
    private bool isX;
    private bool isDisabled;
    public Vector3Int cell;
    public triggerType triggerID = triggerType.laser;

    public void initializeLaser(bool isX, Vector3Int cellPos, PlayerController pc)
    {
        isInitialized = true;
        this.pc = pc;
        this.isX = isX;
        cell = cellPos;
        isDisabled = false;
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center;
        this.transform.rotation = isX ? Quaternion.Euler(0, 90, 0) : Quaternion.Euler(0, 0, 0);
        VoxelMap.enableLocation(cellPos, 20);
    }

    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("collided!");
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player died to laser!");
            pc.playerDeath(playDeathType.laser);
        }
    }

    public void disableLaser()
    {
        if (isInitialized && cell != null && VoxelMap.validateCell(cell) && VoxelMap.validSpot[cell.x, cell.y, cell.z] > 1) VoxelMap.disableLocation(cell);
        isInitialized = false;
        this.transform.position = new Vector3(999, 999, 999);
    }

    public void SetState(bool active)
    {
        Debug.Log("Changing state of laser to: " + active);
        if (active) { disableLaser(); isDisabled = true; }
        else if (isDisabled = true && cell != null && VoxelMap.validateCell(cell) && pc != null) initializeLaser(isX, cell, pc);
    }
}
