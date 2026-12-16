using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;

public class LevelShopScript : MonoBehaviour
{
    public List<LevelPackSO> levels;
    private List<LevelPackScript> levelPacks = new();
    public List<LevelSlopScript> slotScripts;
    public RectTransform[] Slots;
    public Sprite[] enableSprs;
    public AnimationCurve slideCurve;
    public GameplayManager gm;
    public Button slideLeft;
    public Button slideRight;
    public Button close;
    public Button skipBuysButton;
    public TMP_Text skipsLeftText;

    private int currentPanelIndex = 0;
    private bool canMove = true;

    private void Awake()
    {
        for(int i = 0; i < levels.Count; i++)
        {
            LevelPackSO currLevel = levels[i];
            levelPacks.Add(new LevelPackScript());
            levelPacks[i].intializePack(this, currLevel, enableSprs);
        }
        for(int i = 0; i < slotScripts.Count; i++)
        {
            slotScripts[i].SlotID = i;
        }
        this.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        slideLeft.onClick.AddListener(slidePanelsLeft);
        slideRight.onClick.AddListener(slidePanelsRight);
        close.onClick.AddListener(closeShop);
        skipBuysButton.onClick.AddListener(attemptBuySkips);
        canMove = true;
        currentPanelIndex = 0;
        loadLevelPanels();
    }

    private void OnDisable()
    {
        slideLeft.onClick.RemoveListener(slidePanelsLeft);
        slideRight.onClick.RemoveListener(slidePanelsRight);
        close.onClick.RemoveListener(closeShop);
        skipBuysButton.onClick.RemoveListener(attemptBuySkips);
    }

    public void loadLevelPanels()
    {
        for (int i = 0; i < Slots.Length; i++)
        {
            int loc = i - 2 + currentPanelIndex;
            if (loc < 0 || loc >= levels.Count) Slots[i].gameObject.SetActive(false);
            else
            {
                Slots[i].gameObject.SetActive(true);
                levelPacks[loc].setPackPanel(Slots[i].gameObject);
            }
        }
    }

    public void slidePanelsLeft()
    {
        if (!canMove) return;
        Debug.Log("Shifting deck left!");
        StartCoroutine(ShiftDeck(false));
    }

    public void slidePanelsRight()
    {
        if (!canMove) return;
        Debug.Log("Shifting deck right!");
        StartCoroutine(ShiftDeck(true));
    }

    IEnumerator ShiftDeck(bool shiftRight)//Coroutine animation used to move deck back and forth
    {
        if (shiftRight)
        {
            if (currentPanelIndex == 0) yield break;
            currentPanelIndex--;
        }
        else
        {
            if (currentPanelIndex >= levels.Count - 1) yield break;
            currentPanelIndex++;
        }

        Debug.Log("Valid shift!");
        canMove = false;
        float time = 0f;
        float rotateSpeed = 0.5f;

        Vector2[] startPos = new Vector2[Slots.Length];
        Vector2[] targetPos = new Vector2[Slots.Length];
        float[] startScale = new float[Slots.Length];
        float[] targetScale = new float[Slots.Length];


        for (int i = 0; i < Slots.Length; i++)
        {
            startPos[i] = Slots[i].anchoredPosition;
            startScale[i] = Slots[i].localScale.x;

            int targetSlot = shiftRight ? i + 1 : i - 1;
            if (targetSlot >= 0 && targetSlot < Slots.Length)
            {
                targetPos[i] = Slots[targetSlot].anchoredPosition;
                targetScale[i] = Slots[targetSlot].localScale.x;
            }
            else
            {
                targetPos[i] = startPos[i];
                targetScale[i] = startScale[i];
            }
        }

        while (time < rotateSpeed)
        {
            time += Time.deltaTime;
            float u = Mathf.Clamp01(time / rotateSpeed);
            float t = slideCurve.Evaluate(u);

            for (int i = 0; i < Slots.Length; i++)
            {
                Slots[i].anchoredPosition = Vector2.LerpUnclamped(startPos[i], targetPos[i], t);
                float s = Mathf.Lerp(startScale[i], targetScale[i], t);
                Slots[i].localScale = new Vector3(s, s, 1f);
            }

            yield return null;
        }
        yield return null;

        for (int i = 0; i < Slots.Length; i++)
        {
            Slots[i].anchoredPosition = startPos[i];
            Slots[i].localScale = new Vector3(startScale[i], startScale[i], 1f);
        }

        loadLevelPanels();
        canMove = true;
    }
    public List<RoomSO> getRooms(List<bool> forcedRooms, bool includeTutorials, out int startingShuffleIdx)
    {
        List<RoomSO> roomsNextLevel = new();
        startingShuffleIdx = 0;

        for (int i = 0; i < levelPacks.Count; i++)
        {
            LevelPackScript s = levelPacks[i];
            List<RoomSO> next = new();
            if (forcedRooms == null || i >= forcedRooms.Count) { if (s.isEnabled) next.AddRange(s.getRooms()); }
            else if (forcedRooms[i]) { next.AddRange(s.getRooms()); }

            //next, check whether the added levels are tutorials
            if(includeTutorials)
            {
                int currTutorials = s.getTutorials();
                for(int j = 0; j < currTutorials; j++)
                {
                    //always adds the first rooms as tutorials
                    if (next.Count == 0) break;
                    roomsNextLevel.Insert(startingShuffleIdx, next[0]);
                    next.RemoveAt(0);
                    startingShuffleIdx++;
                }
            }
            //adds the rest of the next list
            roomsNextLevel.AddRange(next);
        }
        if (roomsNextLevel.Count == 0) { if (includeTutorials) { startingShuffleIdx = levelPacks[0].getTutorials(); } return levelPacks[0].getRooms(); }
        return roomsNextLevel;
    }

    public void attemptBuySkips()
    {
        if(gm.attemptBuySkips(100))
        {
            skipsLeftText.text = $"Skips\nLeft: {gm.numSkips}\n$100";
        }
    }

    public void consumedSkips()
    {
        skipsLeftText.text = $"Skips\nLeft: {gm.numSkips}\n$100";
    }

    public bool attemptBuy(int price)
    {
        return gm.attemptBuyPack(price);
    }

    public void onAttemptBuy(int slotID)
    {
        int loc = slotID - 2 + currentPanelIndex;
        if (loc < 0 || loc >= levels.Count) return;
        levelPacks[loc].attemptBuyPack();
    }

    public void onAttemptEnable(int slotID)
    {
        int loc = slotID - 2 + currentPanelIndex;
        if (loc < 0 || loc >= levels.Count) return;
        levelPacks[loc].enablePack();
    }

    public void closeShop()
    {
        this.gameObject.SetActive(false);
    }
}
