using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem; 

public class NumberCodeMinigame : MonoBehaviour
{
    private int nextNum = 1;
    private List<int> gridPositionsPool = new List<int>();
    public GameObject cameraUIObject;
    public MinigameManager miniman;
    public AudioSource audioSource;
    public AudioClip CorrectSound;
    public AudioClip WrongSound;
    public AudioClip FinishSound;

    private string[] tileNames = new string[] {
        "OneKey", "TwoKey", "ThreeKey", "FourKey", "FiveKey", 
        "SixKey", "SevenKey", "EightKey", "NineKey", "TenKey", 
        "ElevenKey", "TwelveKey", "ThirteenKey", "FourteenKey", 
        "FifteenKey", "SixteenKey", "SeventeenKey", "EighteenKey", 
        "NineteenKEy", "TwentyKey", "TwentyOneKey", "TwentyTwoKey", 
        "TwentyThreeKey", "TwentyFourKey", "TwentyFiveKey"};

    private GameObject[] tileObjects = new GameObject[25];

    [Header("Camera & Layout Setup")]
    public Camera uiCamera; 
    public float spacingX = 1.0f; 
    public float spacingY = 1.0f;

    void Awake()
    {
        for (int i = 0; i < tileNames.Length; i++)
        {
            tileObjects[i] = FindTileByName(tileNames[i]);

            if (tileObjects[i] != null)
            {
                KeyClick clicker = tileObjects[i].GetComponent<KeyClick>();
                if (clicker == null)
                {
                    clicker = tileObjects[i].AddComponent<KeyClick>();
                }
                clicker.Setup(this, i);
            }
        }
    }

    GameObject FindTileByName(string name)
    {
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in allTransforms)
        {
            if (t.hideFlags == HideFlags.None && t.name == name)
            {
                return t.gameObject;
            }
        }
        return null;
    }

    void OnEnable()
    {
        StartGame();
    }

    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {

            Debug.Log("clicked ");
            Vector2 screenPos = Pointer.current.position.ReadValue();

            Camera activeCam = uiCamera;

            if (activeCam != null)
            {
                
                float zDistance = Mathf.Abs(transform.position.z + 4f - activeCam.transform.position.z);
                Vector3 screenPointWithZ = new Vector3(screenPos.x, screenPos.y, zDistance);
                Vector3 worldPoint = activeCam.ScreenToWorldPoint(screenPointWithZ);
                
                Collider2D hit = Physics2D.OverlapPoint(worldPoint);

                if (hit != null)
                {
                    
                    KeyClick clicker = hit.gameObject.GetComponent<KeyClick>();
                    if (clicker != null)
                    {
                        OnTileClicked(clicker.keyIndex + 1, hit.gameObject);
                    }
                    else
                    {
                        KeyClick parentClicker = hit.gameObject.GetComponentInParent<KeyClick>();
                        if (parentClicker != null)
                        {
                            OnTileClicked(parentClicker.keyIndex + 1, parentClicker.gameObject);
                        }
                    }
                }
            }
        }
    }

    public void StartGame()
    {
        nextNum = 1;

        gridPositionsPool.Clear();
        for (int i = 0; i < 25; i++)
        {
            gridPositionsPool.Add(i);
        }
        Shuffle(gridPositionsPool);

        for (int i = 0; i < tileObjects.Length; i++)
        {
            GameObject key = tileObjects[i];

            if (key == null) continue;

            key.SetActive(true);

            int slotIndex = gridPositionsPool[i];

            int col = slotIndex % 5;
            int row = slotIndex / 5;

            float posX = (col - 2) * spacingX;
            float posY = (2 - row) * spacingY;

            key.transform.position = transform.position + new Vector3(posX, posY, 4f);
        }
    }

    public void OnTileClicked(int clickedNum, GameObject tile)
    {
        Debug.Log("clicked on " + clickedNum);
        if (clickedNum == nextNum)
        {
            tile.SetActive(false);
            nextNum++;
            audioSource.PlayOneShot(CorrectSound);

            if (nextNum > 25)
            {
                GameWin();
            }
        }
        else
        {
            StartGame();
            audioSource.PlayOneShot(WrongSound);
        }
    }

    void GameWin()
    {
        miniman.EndMinigame();
        gameObject.SetActive(false);
        audioSource.PlayOneShot(FinishSound);
    }

    void Shuffle(List<int> nums)
    {
        for (int i = nums.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            int temp = nums[i];
            nums[i] = nums[randomIndex];
            nums[randomIndex] = temp;
        }
    }
}