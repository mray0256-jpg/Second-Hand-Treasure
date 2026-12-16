using UnityEngine;
using System.Collections.Generic;

public class DogScript : MonoBehaviour, ITriggerable
{
    //time it takes for guard to return to patrol
    public float cooldown = 2.5f;
    public float timeSincePlayerSpotting = 0;
    private float patrolTime = 0;
    public float patrolWaitTime = 1.2f;
    public float telegraphDirectionTime = 0.8f;
    private float telegraphDirPrev = 0;
    private bool telegraphing = false;

    private Vector3Int homeBase;
    private List<Vector3Int> patrollingDirections;
    private Vector3Int currentPatrollingDir;
    private Vector3 direction;
    private int patrolTo;
    //private Vector3 dogDirection = new();
    private float lastChaseTime = 0;
    private float chaseWait = 0.2f;

    private bool isInitialized = false;
    private bool spotted = false;
    private bool headHome = false;

    private int maxDogCellScore = 10;

    private float dogPatrolSpeed = 2.0f;
    private float dogChaseSpeed = 5.0f;
    public triggerType triggerID = triggerType.guard;

    public Transform visual;
    public MinigameManager mgs;
    public GameObject player;
    private PlayerController pc;
    private CapsuleCollider playerMesh;
    public VoxelPathfinder pf;
    public Animator animator;
    private SpriteRenderer sr;
    public AudioSource audioSource;
    public AudioClip Spotted;

    public void initializeDoggie(Vector3Int startCell, List<Vector3Int> patrollingDirs, GameObject p, AudioSource aud, MinigameManager mgs)
    {
        homeBase = startCell;
        patrollingDirections = patrollingDirs;
        currentPatrollingDir = patrollingDirs[0];
        patrolTo = 0;
        this.mgs = mgs;
        audioSource = aud;
        player = p;
        spotted = false;
        telegraphing = false;
        telegraphDirPrev = 0;
        sr = this.GetComponentInChildren<SpriteRenderer>();
        pc = p.GetComponent<PlayerController>();
        isInitialized = true;
        playerMesh = player.GetComponent<CapsuleCollider>();
        this.transform.position = VoxelMap.getWSforCharacters(startCell) + 0.5f * Vector3.down;
    }

    public void disableDog()
    {
        pf.EndPath();
        isInitialized = false;
    }

    /*
     * probably wont be used by the dog
    public void instantAlert()
    {
        pf.EndPath();
        pf.voxelPathFinding(player.transform.position + Vector3.down, true, maxGuardCellScore);
        timeSincePlayerSpotting = Time.time;
        pf.movementSpeed = guardChaseSpeed;
        patrolTo = -1;
        if (spotted == false && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(Spotted);
            spotted = true;
        }
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("aggWalk")) animator.Play("aggWalk");
    }
    */

    void Update()
    {
        if (!isInitialized) return;
        if (mgs.inGame) 
        { 
            pf.EndPath(); 
            patrolTo = patrolTo--;
            patrolTo = patrolTo < 0 ? patrollingDirections.Count - 1 : patrolTo;
            return; 
        }

        Vector3 cameraSpaceDir = Camera.main.transform.InverseTransformDirection(direction);
        bool sameSign = cameraSpaceDir.x * cameraSpaceDir.z > 0;
        if (!sameSign)
        {
            visual.rotation = Quaternion.Euler(0, -45, 0);
        }
        else
        {
            visual.rotation = Quaternion.Euler(0, 135, 0);
        }

        if (Vector3.Dot(Camera.main.transform.forward, direction) > 0)
        {
            animator.SetFloat("isFacingFront", 1);
        }
        else
        {
            animator.SetFloat("isFacingFront", 0);
        }
        if(telegraphing) if (!animator.GetCurrentAnimatorStateInfo(0).IsName("huh")) animator.Play("huh");

        //raycast per frame
        Vector3 playerDir = Vector3.Normalize(player.transform.position - this.transform.position);
        //wider cone than normal guard?
        if (Vector3.Dot(playerDir, direction) < 0f)
        {
            Ray ray = new Ray(this.transform.position, playerDir);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.CompareTag("Player") && hit.transform.position.y <= this.transform.position.y + 1.5f)
                {
                    if (lastChaseTime > chaseWait && !(pf.movementSpeed > (dogChaseSpeed - 0.2f) && pf.isFollowingPath))
                    {
                        pf.EndPath();
                        if (spotted == false)
                        {
                            audioSource.PlayOneShot(Spotted);
                            spotted = true;
                        }
                        lastChaseTime = 0;
                        patrolTo = -1;
                        pf.voxelPathFinding(player.transform.position + Vector3.down, true, maxDogCellScore);
                        direction = pf.direction;
                        timeSincePlayerSpotting = Time.time;
                        pf.movementSpeed = dogChaseSpeed;
                        telegraphing = false;
                        telegraphDirPrev = 0;
                        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Chasing")) animator.Play("Chasing");
                    }
                    else lastChaseTime += Time.deltaTime;
                }
            }
        }

        if (patrolTo == -1 && !pf.isFollowingPath)
        {
            if (timeSincePlayerSpotting + cooldown < Time.time) { Debug.Log("cooldown end!"); pf.EndPath(); timeSincePlayerSpotting = 0; patrolTo = 0; headHome = true; lastChaseTime = 0; }
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("huh")) { animator.Play("huh"); spotted = false; }
        }
        else if (patrolTo == -1 && pf.isFollowingPath)
        {
            timeSincePlayerSpotting = Time.time;
            direction = pf.direction;
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Chasing")) animator.Play("Chasing");
        }
        else
        {
            pf.movementSpeed = dogPatrolSpeed;
            if (patrolTo == -1 || patrolTo >= patrollingDirections.Count)
            {
                Debug.Log("Error here!");
                patrolTo = 0;
            }
            if (!pf.isFollowingPath && (patrolTime + patrolWaitTime < Time.time))
            {

                bool skipPatrolDir = false;
                if (headHome) { pf.voxelPathFinding(VoxelMap.getPositionInWS(homeBase), true, maxDogCellScore); headHome = false; }
                else
                {
                    if (telegraphDirPrev < telegraphDirectionTime)
                    {
                        skipPatrolDir = true;
                        direction = patrollingDirections[patrolTo] * -1;
                        telegraphing = true;
                        telegraphDirPrev += Time.deltaTime;
                    }
                    else
                    {
                        if (dogPathfinder(out List<Vector3Int> targetCells, patrolTo)) pf.QueuePath(targetCells);
                        else skipPatrolDir = true;
                        telegraphDirPrev = 0;
                        patrolTo = (patrolTo + 1) % patrollingDirections.Count;
                    }
                }
                if (!skipPatrolDir) patrolTime = Time.time;
                else patrolTime = 0;
            }
            if (pf.isFollowingPath)
            {
                //patrolling
                telegraphing = false;
                direction = pf.direction;
                patrolTime = Time.time;
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Walking")) animator.Play("Walking");
            }
            else if(!telegraphing)
            {
                //idling between patrols
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName("DogIdle")) animator.Play("DogIdle");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("collided!");
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Player entered");
            pc.playerDeath(playDeathType.guard);
        }
    }

    //dog recalculates their path
    public void SetState(bool scratch)
    {
        if(patrolTo != -1)
        {
            patrolTo--;
            patrolTo = patrolTo < 0 ? patrollingDirections.Count - 1 : patrolTo;
        }
        pf.EndPath();
        telegraphDirPrev = telegraphDirectionTime + 0.2f;
        patrolTime = 0;
    }

    private bool dogPathfinder(out List<Vector3Int> targetCells, int direction)
    {
        targetCells = new();
        if(!VoxelMap.getPositionInGrid(this.transform.position + Vector3.down, out Vector3Int currentCell))
        {
            Debug.LogError("Dog location error!");
            return false;
        }

        Vector3Int dogMovement = patrollingDirections[direction];
        dogMovement.Clamp(-Vector3Int.one, Vector3Int.one);

        Vector3Int nextCell = currentCell;
        //Debug.Log($"Attempting to move from: {currentCell} in the direction of {dogMovement}!");

        for (int i = 0; i < 8; i++)
        {
            Vector3Int currCell = nextCell;
            nextCell += dogMovement;

            //check individual cell
            if (!VoxelMap.isCellAir(nextCell) || VoxelMap.validSpot[nextCell.x, nextCell.y, nextCell.z] > maxDogCellScore)
            {
                if (i == 0) return false;
                return true;
            }

            targetCells.Add(nextCell);
        }
        return true;
    }

    /*
    private int closestPatrolPoint()
    {
        Vector3 cell = this.transform.position;
        float closest = 1e10f;
        int idx = 0;
        for (int i = 0; i < patrolLocationsWS.Count; i++)
        {
            Vector3 target = patrolLocationsWS[i];
            float dist = Mathf.Abs(target.x - cell.x) + Mathf.Abs(target.y - cell.y) + Mathf.Abs(target.z - cell.z);
            if (dist < closest)
            {
                closest = dist;
                idx = i;
            }
        }
        return idx;
    }
    */

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    foreach (Vector3 p in patrolLocationsWS) Gizmos.DrawSphere(p, 1);
    //    if (pf.targetPosition != null) Gizmos.DrawSphere(pf.targetPosition, 1);
    //}
}
