using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public enum playDeathType
{ 
    laser,
    guard,
    cam
};

public enum interactableType
{ 
    none,
    minigames,
    boxes,
    doors,
    treasure
};


public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private VoxelPathfinder pf;
    [SerializeField] private Camera cam;
    [SerializeField] private GameObject interactPopup;
    public Animator animator;
    public trigger t;
    private bool canMove = true;
    public Material mat;
    public AudioSource audioSource;
    public AudioClip walkSound;
    public AudioClip deathSound;
    public AudioClip laserSound;
    public AudioClip cameraSound;
    public AudioClip creak;
    [SerializeField] private GameplayManager gm;
    [SerializeField] private MinigameManager mini;
    public Transform visual;
    public MapManager mapman;

    private interactableType interacting;
    private bool canInteract = true;

    PhysicsBoxScript pbs;
    private bool interactingWithBox;
    private bool movingBox;

    public minigameType roomGame;
    DoorScript d;

    public minigameScript ms;
    private treasureScript treas;

    private bool interactWTreasure = false;
    private bool dying = false;
    private bool invincible = false;
    string currentMinigame;

    public Vector3 direction = Vector3.forward;

    private void OnEnable()
    {
        clickAction.action.performed += OnClick;
        clickAction.action.Enable();

        interactAction.action.performed += interact;
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        clickAction.action.performed -= OnClick;
        clickAction.action.Disable();

        interactAction.action.performed -= interact;
        interactAction.action.Disable();
    }

    void Start()
    {
        canMove = true;
        mat.SetFloat("_ZTest", 4);
    }

    private void Update()
    {
        if (mini.inGame || dying)
        {
            return;
        }

        if (movingBox)
        {
            if (pbs != null)
            {
                movingBox = pbs.pf.isFollowingPath;
            }
            else movingBox = false;
        }

        //Debug.Log($"Can interact? {canInteract} :: current interactable? {interacting} :: colliders? {highestPriority()}");

        Vector3 cameraSpaceDir = Camera.main.transform.InverseTransformDirection(direction);
        float dot = Vector3.Dot(cameraSpaceDir, Vector2.right);
        //Debug.Log($"{name}: pf.direction={pf.direction}, cameraSpaceDir={cameraSpaceDir}, dot={dot}");
        if (dot > 0)
        {
            visual.rotation = Quaternion.Euler(0,-45,0);
        }
        else
        {
            visual.rotation = Quaternion.Euler(0, 135, 0);
        }
        


        if(Vector3.Dot(Camera.main.transform.forward, direction) > 0)
        {
            animator.SetFloat("isFacingFront", 1);
        }
        else
        {
            animator.SetFloat("isFacingFront", 0);
        }
        //Debug.Log("running");
        if (pf.isFollowingPath && !audioSource.isPlaying){
            audioSource.PlayOneShot(walkSound);
        }
        if(interactingWithBox)
        {
            VoxelMap.getPositionInGrid(this.transform.position, out Vector3Int playerCell);
            pbs.highlightPositionsAroundActiveBox(playerCell);
            
        }
        else
        {
            Vector3 nullVec = new Vector3(999, 999, 999);
            Shader.SetGlobalVector("_worldPos1", nullVec);
            Shader.SetGlobalVector("_worldPos2", nullVec);
            Shader.SetGlobalVector("_worldPos3", nullVec);
            Shader.SetGlobalVector("_worldPos4", nullVec);
        }

        if(t.entered && canMove)
        {
            Debug.Log("Died!");
            canMove = false;
            
            if(t.objectEntered == "Laser(Clone)")
            {
                if(!animator.GetCurrentAnimatorStateInfo(0).IsName("DeathLaser")) animator.Play("DeathLaser");
                StartCoroutine(playerDeath(playDeathType.laser));
            }
            else
            {
                if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Death")) animator.Play("Death");
                StartCoroutine(playerDeath(playDeathType.guard));
            }
            pf.EndPath();
            mat.SetFloat("_ZTest", 8);
            t.entered = false;
            
        }
        else if(canMove)
        {
            if(pf.isFollowingPath)
            {
                direction = pf.direction;

                if(pf.movingVertically)
                {
                    if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Jump")) animator.Play("Jump");
                }
                else if(interactingWithBox)
                {
                    if(!animator.GetCurrentAnimatorStateInfo(0).IsName("push")) animator.Play("push");
                }
                else if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Walk")) animator.Play("Walk");
                
            }
            else
            {
                if(interactingWithBox)
                {
                    if(!animator.GetCurrentAnimatorStateInfo(0).IsName("pushIdle")) animator.Play("pushIdle");
                }
                else if(!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")) animator.Play("Idle");
            }
        }
    }
        

    private void enableInteractionButton()
    {
        interactPopup.SetActive(true);
        canInteract = true;
    }

    private void disableInteractionButton()
    {
        interactPopup.SetActive(false);
        canInteract = true;
    }

    private void disableBoxRaycasts()
    {
        int ignoreLayer = LayerMask.NameToLayer("Ignore Raycast");
        List<GameObject> boxes = mapman.boxPool;
        foreach(GameObject box in boxes)
        {
            //Debug.Log("Set to ignore raycast!");
            if(box.transform.position.y + 0.75f >= this.transform.position.y) box.layer = LayerMask.NameToLayer("Ignore Raycast");
        }
    }

    private void enableBoxRaycast()
    {
        List<GameObject> boxes = mapman.boxPool;
        foreach (GameObject box in boxes)
        {
            //Debug.Log("Set to default!");
            box.layer = LayerMask.NameToLayer("Default");
        }
    }

    private void interact(InputAction.CallbackContext context)
    {
        if (!canInteract || dying) return;
        canInteract = false;

        switch (interacting) 
        {
            case interactableType.none:
                canInteract = true;
                break;

            case interactableType.boxes:
                direction = (pbs.transform.position - this.transform.position).normalized;
                if (interactingWithBox || pf.isFollowingPath)
                {
                    interactingWithBox = false;
                    interacting = interactableType.none;
                    enableBoxRaycast();
                    canInteract = true;
                }
                else
                {
                    interactingWithBox = true;
                    disableBoxRaycasts();
                    canInteract = false;
                    
                }
                break;
            case interactableType.doors:
                if (!d.isUnlocked)
                {
                    interacting = interactableType.none;
                    canInteract = true;
                }
                else
                {
                    invincible = true;
                    gm.loadNextRoom();
                    audioSource.PlayOneShot(creak);
                    interacting = interactableType.none;
                    canInteract = true;
                }
                break;

            case interactableType.minigames:
                Debug.Log("Beginnign minigame: " + currentMinigame);
                mini.StartMinigame(currentMinigame);
                break;

            case interactableType.treasure:
                Debug.Log("grabbing treasure");
                gm.addMoney(treas.getRandomTreasureValue());
                treas.gameObject.SetActive(false);
                HashSet<Collider> toRemove = new HashSet<Collider>();
                foreach(Collider c in colliders)
                {
                    if(c.CompareTag("treasure")) toRemove.Add(c);
                }
                foreach (var item in toRemove)
                {
                    colliders.Remove(item);
                }
                interacting = interactableType.none;
                d.unlockDoor();
                break;

            default:
                break;
        }

        canInteract = true;
        interactPopup.SetActive(false);
    }

    public void setDoor(DoorScript d)
    {
        this.d = d;
    }

    public void setTreas(treasureScript s)
    {
        treas = s;
    }

    public void onMinigameEnd()
    {
        //per minigame effect
        switch (currentMinigame)
        {
            case "numberPad":
                disableAllCameras(); break;
            case "IDcardSwipe":
                disableAllLasers(); break;
            default:
                break;
        }

        treas.disableBars();
        canInteract = true;
        interacting = interactableType.none;
        Collider[] cs = new Collider[2];
        cs = ms.GetComponentsInChildren<Collider>();
        OnTriggerExit(cs[0]);
        OnTriggerExit(cs[1]);
        ms.gameObject.SetActive(false);
        interactWTreasure = true;
    }

    public IEnumerator playerDeath(playDeathType death)
    {
        if (dying || invincible) yield break;
        dying = true;
        pf.EndPath();
        Debug.Log($"Player died to: {death}");
        if(death == playDeathType.cam)
        {
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("CameraSpotted")) animator.Play("CameraSpotted");
        }
        CapsuleCollider c = this.GetComponent<CapsuleCollider>();
        c.enabled = false;
        switch (death)
        {
            case playDeathType.cam:
                audioSource.PlayOneShot(cameraSound);
                break;
            case playDeathType.laser:
                audioSource.PlayOneShot(laserSound);
                break;
            default:
                audioSource.PlayOneShot(deathSound);
                break;
        }

        
        yield return new WaitForSeconds(1.5f);
        gm.revertToCheckpoint();
    }

    private void disableAllCameras()
    {
        List<GameObject> cameras = mapman.cameraPool;
        foreach (GameObject cam in cameras)
        {
            CameraScript camscr = cam.GetComponent<CameraScript>();
            camscr.disableCamera();
        }
    }

    private void disableAllLasers()
    {
        List<GameObject> lasers = mapman.laserPool;
        foreach (GameObject las in lasers)
        {
            LaserScript laserscr = las.GetComponent<LaserScript>();
            laserscr.disableLaser();
        }
    }

    public void setPos(Vector3 newPosWS)
    {
        invincible = false;
        dying = false;
        this.transform.position = newPosWS;
        pf.EndPath();
        colliders.Clear();
        canMove = true;
        interactingWithBox = false;
        enableBoxRaycast();
        interactWTreasure = false;
        CapsuleCollider c = this.GetComponent<CapsuleCollider>();
        c.enabled = true;
        colliders.Clear();
        disableInteractionButton();
        interacting = interactableType.none;
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")) animator.Play("Idle");
        mat.SetFloat("_ZTest", 4);
    }

    Dictionary<string, interactableType> tagComparer = new()
    {
        ["box"] = interactableType.boxes,
        ["minigame"] = interactableType.minigames,
        ["door"] = interactableType.doors,
        ["treasure"] = interactableType.treasure
    };

    HashSet<Collider> colliders = new HashSet<Collider>();

    void OnTriggerStay(Collider other)
    {
        if (!canInteract) return;
        switch (other.gameObject.tag)
        {
            case "box":
                VoxelMap.getPositionInGrid(other.transform.position, out Vector3Int loc);
                if (other.transform.position.y + 0.3f > transform.position.y || VoxelMap.validSpot[loc.x, loc.y + 1, loc.z] < 0) break;
                colliders.Add(other);
                pbs = other.transform.parent.GetComponent<PhysicsBoxScript>();
                break;
            case "door":
                if (!d.isUnlocked) return;
                colliders.Add(other);
                d = other.transform.parent.GetComponent<DoorScript>();
                break;
            case "minigame":
                colliders.Add(other);
                ms = other.transform.parent.GetComponent<minigameScript>();
                currentMinigame = ms.getMinigameName();
                break;
            case "treasure":
                if (!interactWTreasure) return;
                colliders.Add(other);
                treas = other.transform.parent.GetComponent<treasureScript>();
                break;

            default:
                break;
        }

        interacting = highestPriority();
        if (interacting != interactableType.none && !interactingWithBox) enableInteractionButton();
    }

    private interactableType highestPriority()
    {
        int highest = 0;
        interactableType m = interactableType.none;
        foreach (Collider c in colliders)
        {
            switch (c.gameObject.tag)
            {
                case "box":
                    highest = Mathf.Max(highest, 1);
                    if (highest == 1) m = interactableType.boxes;
                    break;
                case "door":
                    highest = Mathf.Max(highest, 4);
                    if (highest == 4) m = interactableType.doors;
                    break;
                case "minigame":
                    highest = Mathf.Max(highest, 2);
                    if (highest == 2) m = interactableType.minigames;
                    break;
                case "treasure":
                    highest = Mathf.Max(highest, 3);
                    if (highest == 3) m = interactableType.treasure;
                    break;

                default:
                    break;
            }
        }
        return m;
    }

    void OnTriggerExit(Collider other)
    {
        if (!tagComparer.TryGetValue(other.gameObject.tag, out interactableType tag)) return;
        colliders.Remove(other);
        interacting = highestPriority();
        if (interacting == interactableType.none || colliders.Count == 0) disableInteractionButton();
    }

    public void QueueCustomPath(List<Vector3Int> customPath)
    {
        pf.QueuePath(customPath, true);
    }

    [SerializeField] LayerMask interactableLayers;
    void OnClick(InputAction.CallbackContext context)
    {
        if(!canMove || mini.inGame || dying) return;
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = cam.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit,100f, interactableLayers))
        {
            //to place a block would be + normal * epsilon
            //to select block is - normal * epsilon
            if (!interactingWithBox || interacting != interactableType.boxes)
            {
                if (movingBox) return;
                pf.voxelPathFinding(hit.point + hit.normal * 0.5f);
            }
            else
            {
                Vector3 pointWS = hit.point + hit.normal * 0.5f;
                Vector3 Pos = this.transform.position + Vector3.down;//for 2-tall characters by default position is 1 unit too high
                if (!VoxelMap.getPositionInGrid(Pos, out Vector3Int start)) { Debug.Log("Character is in invalid location!"); return; }
                //Debug.Log("Beginning pathfinding");
                //convert to local space
                if (!VoxelMap.getPositionInGrid(pointWS, out Vector3Int end)) return;
                if (!pbs.attemptMoveBox(end, start))
                {
                    if (movingBox) return;
                    pf.voxelPathFinding(hit.point + hit.normal * 0.5f);
                    interacting = interactableType.none;
                    interactingWithBox = false;
                    enableBoxRaycast();
                }
                else movingBox = true;
            }
        }
    }

    public Vector3 selectCell(RaycastHit hit)
    {
        return hit.point - hit.normal * 0.5f;
    }

    public Vector3 placeOnCell(RaycastHit hit)
    {
        return hit.point + hit.normal * 0.5f;
    }
}
