using UnityEngine;
using UnityEngine.InputSystem; 
public class PassMouse2Shader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            Shader.SetGlobalVector("_MousePos", hit.point);
            //Debug.Log("ds");
        }
        //Shader.SetGlobalVector("_MousePos", Vector3.zero);
    }
}
