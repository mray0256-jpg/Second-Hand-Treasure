using UnityEngine;
using System.Collections.Generic;

public class GuardController : MonoBehaviour, ITriggerable
{
    //time it takes for guard to return to patrol
    public float cooldown = 2.5f;
    public float timeSincePlayerSpotting = 0;
    private float patrolTime = 0;
    public float patrolWaitTime = 2.0f;

    private List<Vector3> patrolLocationsWS = new();
    private Vector3 guardDirection = new();
    private float lastChaseTime = 0;
    private float chaseWait = 0.2f;

    private bool isInitialized = false;
    private bool spotted = false;

    private int patrolTo = 1;
    private int maxGuardCellScore = 10;

    private float guardPatrolSpeed = 2.5f;
    private float guardChaseSpeed = 4.2f;

    public MinigameManager mgs;
    public GameObject player;
    private PlayerController pc;
    private CapsuleCollider playerMesh;
    public VoxelPathfinder pf;
    public Animator animator;
    private SpriteRenderer sr;
    public AudioSource audioSource;
    public AudioClip Spotted;

    public void initializeGuard(Vector3Int startCell, List<Vector3Int> patrolLocations, GameObject p, AudioSource aud, MinigameManager mgs)
    {
        patrolLocationsWS.Clear();
        patrolTo = 1;
        this.mgs = mgs;
        audioSource = aud;
        player = p;
        spotted = false;
        sr = this.GetComponentInChildren<SpriteRenderer>();
        pc = p.GetComponent<PlayerController>();
        isInitialized = true;
        playerMesh = player.GetComponent<CapsuleCollider>();
        this.transform.position = VoxelMap.getWSforCharacters(startCell) + 0.5f * Vector3.down;

        foreach(Vector3Int node in patrolLocations)
        {
            patrolLocationsWS.Add(VoxelMap.getWSforCharacters(node) + Vector3.down);
        }
    }

    public void disableGuard()
    {
        pf.EndPath();
        isInitialized = false;
    }

    public void SetState(bool scratch)
    {
        if (patrolTo != -1)
        {
            patrolTo--;
            patrolTo = patrolTo < 0 ? patrolLocationsWS.Count - 1 : patrolTo;
        }
        pf.EndPath();
        patrolTime = 0;
    }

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

    void Update()
    {
        if (!isInitialized) return;
        if (mgs.inGame) { pf.EndPath(); return; }

        Vector3 cameraSpaceDir = Camera.main.transform.InverseTransformDirection(pf.direction);
        if(Vector3.Dot(cameraSpaceDir, Vector2.right) < 0)
        {
            transform.GetChild(0).rotation = Quaternion.Euler(0,-45,0);
        }
        else
        {
            transform.GetChild(0).rotation = Quaternion.Euler(0, 135, 0);
        }


        if(Vector3.Dot(Camera.main.transform.forward, pf.direction) > 0)
        {
            animator.SetFloat("isFacingFront", 1);
        }
        else
        {
            animator.SetFloat("isFacingFront", 0);
        }

        //raycast per frame
        Vector3 playerDir = Vector3.Normalize(player.transform.position - this.transform.position);
        //adds cone of detection
        if (Vector3.Dot(playerDir, pf.direction) < 0.1f)
        {
            Ray ray = new Ray(this.transform.position, playerDir);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if(hit.collider.CompareTag("Player"))
                {
                    if (lastChaseTime > chaseWait && !(pf.movementSpeed > (guardChaseSpeed - 0.2f) && pf.isFollowingPath))
                    {
                        pf.EndPath();
                        if (spotted == false)
                        {
                            audioSource.PlayOneShot(Spotted);
                            spotted = true;
                        }
                        lastChaseTime = 0;
                        pf.voxelPathFinding(player.transform.position + Vector3.down, true, maxGuardCellScore);
                        timeSincePlayerSpotting = Time.time;
                        pf.movementSpeed = guardChaseSpeed;
                        patrolTo = -1;
                        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("aggWalk")) animator.Play("aggWalk");
                    }
                    else lastChaseTime += Time.deltaTime;
                }
            }
        }

        if (patrolTo == -1 && !pf.isFollowingPath) 
        { 
            if (timeSincePlayerSpotting + cooldown < Time.time) { Debug.Log("cooldown end!"); pf.EndPath(); timeSincePlayerSpotting = 0; patrolTo = closestPatrolPoint(); lastChaseTime = 0; } 
            if(!animator.GetCurrentAnimatorStateInfo(0).IsName("huh")) {animator.Play("huh"); spotted = false; }
        }
        else if (patrolTo == -1 && pf.isFollowingPath)
        {
            timeSincePlayerSpotting = Time.time;
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("aggWalk")) animator.Play("aggWalk");
        }
        else
        {
            pf.movementSpeed = guardPatrolSpeed;
            if (patrolTo == -1 || patrolTo >= patrolLocationsWS.Count)
            {
                Debug.Log("Error here!");
                patrolTo = 0;
            }
            if (!pf.isFollowingPath && (patrolTime + patrolWaitTime < Time.time))
            {
                pf.voxelPathFinding(patrolLocationsWS[patrolTo], true, maxGuardCellScore);
                patrolTo = (patrolTo + 1) % patrolLocationsWS.Count;
                patrolTime = Time.time;
            }
            if (pf.isFollowingPath)
            {
                patrolTime = Time.time;
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName("walk")) animator.Play("walk");
            }
            else
            {
                if (!animator.GetCurrentAnimatorStateInfo(0).IsName("idle")) animator.Play("idle");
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

    private int closestPatrolPoint()
    {
        Vector3 cell = this.transform.position;
        float closest = 1e10f;
        int idx = 0;
        for(int i = 0; i < patrolLocationsWS.Count; i++)
        {
            Vector3 target = patrolLocationsWS[i];
            float dist = Mathf.Abs(target.x - cell.x) + Mathf.Abs(target.y - cell.y) + Mathf.Abs(target.z - cell.z);
            if(dist < closest)
            {
                closest = dist;
                idx = i;
            }
        }
        return idx;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (Vector3 p in patrolLocationsWS) Gizmos.DrawSphere(p, 1);
        if(pf.targetPosition != null) Gizmos.DrawSphere(pf.targetPosition, 1);
    }
}
