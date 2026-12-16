using UnityEngine;
using System.Collections.Generic;

//interface all triggerable scripts have
public interface ITriggerable
{
    void SetState(bool pressed);
}

public enum triggerType
{
    none,
    laser,
    guard,
    spawnBoxes
}

public class PressurePlateScript : MonoBehaviour
{
    private List<string> validTags = new List<string> { "BoxForPlate", "Player", "gaurd" };
    private HashSet<Collider> colliders = new HashSet<Collider>();
    private List<ITriggerable> triggerables = new();
    private MapManager mm;
    private AudioSource audiosrc;
    public AudioClip[] updown;

    public PlayerController pc;
    private bool isInitialized;
    private bool isPlatePressed;

    private Vector3 disabledVec = new Vector3(0, -0.02f, 0);
    private Vector3 enabledVec = new Vector3(0, 0.025f, 0);
    public void initializePlate(Vector3Int cellPos, PlayerController pc, TriggerGroup trigs, MapManager mm, AudioSource a)
    {
        isInitialized = true;
        this.pc = pc;
        this.mm = mm;
        this.audiosrc = a;
        colliders?.Clear();
        this.transform.position = VoxelMap.getPositionInWS(cellPos) + VoxelMap.center + 0.5f * Vector3.down;
        triggerables.Clear();
        foreach (TriggerTarget trig in trigs.targets)
        {
            triggerables.AddRange(mm.getTrigger(trig));
        }
    }

    public void disablePlate()
    {
        isInitialized = false;
    }

    private void triggerStates(bool active)
    {
        if (isPlatePressed == active || !isInitialized) return;
        isPlatePressed = !isPlatePressed;
        if (isPlatePressed == true) transform.GetChild(0).transform.localPosition = disabledVec;
        else transform.GetChild(0).transform.localPosition = enabledVec;
        int clip = isPlatePressed ? 1 : 0;
        audiosrc.PlayOneShot(updown[clip]);

        foreach (var triggerable in triggerables)
        {
            triggerable.SetState(active);
        }
    }
 
    private void OnTriggerEnter(Collider other)
    {
        if (validTags.Contains(other.tag) && isInitialized)
        {
            colliders.Add(other);
            triggerStates(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!isInitialized) return;
        colliders.Remove(other);
        if (colliders.Count == 0)
        {
            triggerStates(false);
        }
    }

}
