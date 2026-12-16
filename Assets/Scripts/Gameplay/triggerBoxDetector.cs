using UnityEngine;

public class triggerBoxDetector : MonoBehaviour
{
    public PhysicsBoxScript pbs;
    void OnTriggerEnter(Collider other)
    {
        //Debug.Log("collided!");
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered");
            //pc.playerDeath(playDeathType.laser);
        }
    }
}
