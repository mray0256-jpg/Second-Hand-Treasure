using System.Collections;
using UnityEngine;

public class MinigameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerController pc;
    void Start()
    {
        //StartMinigame("IDcardSwipe");
        Shader.SetGlobalFloat("_IsMinigame", 0);
        
    }

    public bool inGame = false;

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartMinigame(string name)
    {
        Shader.SetGlobalFloat("_IsMinigame", 1);
        inGame = true;
        switch(name)
        {
            case "numberPad" :
                transform.GetChild(0).gameObject.SetActive(true);
                transform.GetChild(1).gameObject.SetActive(false);
                transform.GetChild(2).gameObject.SetActive(false);
                break;
            case "IDcardSwipe" :
                transform.GetChild(0).gameObject.SetActive(false);
                transform.GetChild(1).gameObject.SetActive(true);
                IDSwipeMinigame.SetGameType(Random.Range(0,3));
                transform.GetChild(2).gameObject.SetActive(false);
                break;
            case "glass":
                transform.GetChild(0).gameObject.SetActive(false);
                transform.GetChild(1).gameObject.SetActive(false);
                transform.GetChild(2).gameObject.SetActive(true);
                break;
            default:
                transform.GetChild(0).gameObject.SetActive(false);
                transform.GetChild(1).gameObject.SetActive(false);
                transform.GetChild(1).gameObject.SetActive(false);
                break;
        }
    }
    public void EndMinigame()
    {
        Shader.SetGlobalFloat("_IsMinigame", 0);
        StartCoroutine(complete());
        transform.GetChild(0).gameObject.SetActive(false);
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetChild(2).gameObject.SetActive(false);
        pc.onMinigameEnd();
    }

    private IEnumerator complete()
    {
        yield return new WaitForSeconds(0.3f);
        inGame = false;
    }
}
