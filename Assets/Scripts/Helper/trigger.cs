using UnityEngine;

public class trigger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool entered;
    public string tag2Look4;
    public string objectEntered;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        
        foreach (ContactPoint2D contact in collision.contacts)
        {
            //Debug.Log(collision.collider.gameObject.tag);
            if(collision.collider.gameObject.tag == tag2Look4)
            {
                entered = true;
                objectEntered = collision.collider.gameObject.name;
            }
        }
        
    }
    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            //Debug.Log(collision.collider.gameObject.tag);
            if(collision.collider.gameObject.tag == tag2Look4)
            {
                entered = false;
                objectEntered = collision.collider.gameObject.name;
            }
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            //Debug.Log(collision.collider.gameObject.tag);
            if(collision.collider.gameObject.tag == tag2Look4)
            {
                entered = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log(other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = true;
        }
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        //Debug.Log(other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //Debug.Log(other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = false;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            //Debug.Log(collision.collider.gameObject.tag);
            if(collision.collider.gameObject.tag == tag2Look4)
            {
                entered = false;
                objectEntered = collision.collider.gameObject.name;
            }
        }
    }
    void OnCollisionExit(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            //Debug.Log(collision.collider.gameObject.tag);
            if(collision.collider.gameObject.tag == tag2Look4)
            {
                entered = false;
                objectEntered = collision.collider.gameObject.name;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log(other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = true;
            objectEntered = other.gameObject.name;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        //Debug.Log(other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = true;
            objectEntered = other.gameObject.name;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //Debug.Log("Exited trigger: " + other.gameObject.tag);
        if(other.gameObject.tag == tag2Look4)
        {
            entered = false;
            objectEntered = other.gameObject.name;
        }
    }
}
