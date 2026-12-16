using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem; 
public class IDSwipeMinigame : MonoBehaviour
{
    static int gameType = 0;   
    public GameObject IDCard3D, swiperGO, IDCardMask, confirmButton, mouseIcon;
    public SpriteRenderer longCardSR, backHalfSwiperSR, frontHalfSwiperSR, confirmLightSR;
    public List<Sprite> longCardSprites, swiperSprites, confirmLightSprites = new List<Sprite>();
    public Camera UICam;
    private float clampMaskMin, clampMaskMax;
    public trigger mouseTrigger;
    public bool gameStart;
    public PolygonCollider2D swiperCol;
    public AudioSource audioSource;
    public AudioClip CorrectSound;
    public AudioClip WrongSound;
    
    void OnEnable()
    {
        SetUpGame();
    }

    void Update()
    {
        float worldPosX = Mathf.Clamp(UICam.ScreenToWorldPoint(new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, 0)).x, clampMaskMin, clampMaskMax);
        IDCardMask.transform.position = new Vector3(worldPosX, IDCardMask.transform.position.y, IDCardMask.transform.position.z);
        
        mouseTrigger.gameObject.transform.position = new Vector3(UICam.ScreenToWorldPoint(new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, 0)).x, UICam.ScreenToWorldPoint(new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, 0)).y,  mouseTrigger.gameObject.transform.position.z);

        if(worldPosX == clampMaskMax && gameStart)
        {
            WinGame();
        }
        if(!mouseTrigger.entered && gameStart)
        {
            FailGame();
        }
    }
    void FailGame()
    {
        gameStart = false;
        confirmLightSR.gameObject.SetActive(true);
        confirmButton.GetComponent<SpriteRenderer>().sprite = confirmLightSprites[2];
        confirmLightSR.sprite = confirmLightSprites[0];
        audioSource.PlayOneShot(WrongSound);
        SetUpGame();
    }
    void WinGame()
    {
        gameStart =false;
        confirmLightSR.gameObject.SetActive(true);
        confirmButton.GetComponent<SpriteRenderer>().sprite = confirmLightSprites[3];
        confirmLightSR.sprite = confirmLightSprites[1];
        audioSource.PlayOneShot(CorrectSound);
        
        StartCoroutine(EndGame());
    }
    void SetUpGame()
    {
        Vector3 startPos, endPos; //for card anim

        switch(gameType)
        {
            case 0 :
                gameStart =false;
                mouseTrigger.tag2Look4 = "NONE";
                longCardSR.sprite = longCardSprites[0];
                backHalfSwiperSR.sprite = swiperSprites[0];
                frontHalfSwiperSR.sprite = swiperSprites[0];
                swiperCol.CreateFromSprite(longCardSR.sprite);
                swiperGO.transform.localPosition = new Vector3(0,0,0);
                confirmButton.transform.localPosition = new Vector3(-1.35000002f,1.07000005f,49);
                confirmButton.GetComponent<SpriteRenderer>().sprite = confirmLightSprites[2];
                clampMaskMin = -0.3f;
                clampMaskMax = 1.85f;
                IDCard3D.SetActive(true);
                longCardSR.gameObject.SetActive(false);
                mouseIcon.SetActive(false);

                startPos = new Vector3(-6.53000021f,2.4000001f,IDCard3D.transform.localPosition.z);
                endPos = new Vector3(-1.03999996f,-0.5f,IDCard3D.transform.localPosition.z);
                StartCoroutine(IDCardStartAnim(startPos, endPos));

                break;
            case 1 :
                gameStart =false;
                mouseTrigger.tag2Look4 = "NONE";
                longCardSR.sprite = longCardSprites[1];
                backHalfSwiperSR.sprite = swiperSprites[1];
                frontHalfSwiperSR.sprite = swiperSprites[1];
                swiperCol.CreateFromSprite(longCardSR.sprite);
                confirmButton.GetComponent<SpriteRenderer>().sprite = confirmLightSprites[2];
                clampMaskMin = -5.84f;
                clampMaskMax = 7.28f;
                IDCard3D.SetActive(true);
                longCardSR.gameObject.SetActive(false);
                mouseIcon.SetActive(false);
                swiperGO.transform.localPosition = new Vector3(0,0,0);
                confirmButton.transform.localPosition = new Vector3(-6.82999992f,2.4000001f,49);

                startPos = new Vector3(-6.53000021f,2.4000001f,IDCard3D.transform.localPosition.z);
                endPos = new Vector3(-6.53000021f,0.939999998f,IDCard3D.transform.localPosition.z);
                StartCoroutine(IDCardStartAnim(startPos, endPos));

                break;
            case 2 :
                gameStart =false;
                mouseTrigger.tag2Look4 = "NONE";
                longCardSR.sprite = longCardSprites[2];
                backHalfSwiperSR.sprite = swiperSprites[2];
                frontHalfSwiperSR.sprite = swiperSprites[2];
                swiperCol.CreateFromSprite(longCardSR.sprite);
                confirmButton.GetComponent<SpriteRenderer>().sprite = confirmLightSprites[2];
                clampMaskMin = -6.5f;
                clampMaskMax = 8.1f;
                IDCard3D.SetActive(true);
                longCardSR.gameObject.SetActive(false);
                mouseIcon.SetActive(false);
                swiperGO.transform.localPosition = new Vector3(0,-4.03999996f,0);
                confirmButton.transform.localPosition = new Vector3(-7.88000011f,0.579999983f,49);

                startPos = new Vector3(-6.53000021f,2.4000001f,IDCard3D.transform.localPosition.z);
                endPos = new Vector3(-7.51999998f,-0.980000019f,IDCard3D.transform.localPosition.z);
                StartCoroutine(IDCardStartAnim(startPos, endPos));

                break;
            default:
                break;
        }
    }
     
    public static void SetGameType(int l)
    {
        gameType = l;
    }
    IEnumerator EndGame()
    {
        float time = 0;
        
        
        while(time < 1)
        {
            time += Time.deltaTime;
            yield return null;
        }

        transform.GetComponentInParent<MinigameManager>().EndMinigame();
    }

    IEnumerator IDCardStartAnim(Vector3 startPos, Vector3 endPos)
    {
        IDCard3D.transform.localPosition = startPos;
        IDCard3D.transform.rotation = Quaternion.Euler(0,0,0);
        float time = 0;
        
        while(time < 1)
        {
            IDCard3D.transform.rotation = Quaternion.Lerp(Quaternion.Euler(0,0,0),Quaternion.Euler(0,180,0), time * 1);
            time += Time.deltaTime;
            yield return null;
        }

        time = 0;
        while(time < 1)
        {
            IDCard3D.transform.localPosition = Vector3.Lerp(startPos, endPos, time * 1);
            time += Time.deltaTime;
            yield return null;
        }

        time = 0;
        mouseIcon.SetActive(true);
        while(time < 0.2f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        time = 0;
        mouseIcon.SetActive(false);
        while(time < 0.2f)
        {
            time += Time.deltaTime;
            yield return null;
        }
        time = 0;
        mouseIcon.SetActive(true);
        while(time < 0.2f)
        {
            time += Time.deltaTime;
            yield return null;
        }

        mouseTrigger.tag2Look4 = "card";
        while(!mouseTrigger.entered) yield return null;
        mouseTrigger.tag2Look4 = "card2";
        
        mouseIcon.SetActive(false);
        IDCard3D.SetActive(false);
        longCardSR.gameObject.SetActive(true);
        confirmLightSR.gameObject.SetActive(false);
        gameStart = true;

    }
}
