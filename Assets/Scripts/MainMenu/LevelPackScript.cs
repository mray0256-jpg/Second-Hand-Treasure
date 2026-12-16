using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class LevelPackScript
{
    public bool isBought = false;
    public bool isEnabled = false;
    public LevelPackSO mySO;
    public LevelShopScript shopData;
    public GameObject packPanel;
    public Sprite[] enabledSprites;
    
    public void attemptBuyPack()
    {
        if (isBought) Debug.LogError("Attemped to buy already bought pack!");

        if (!shopData.attemptBuy(mySO.packPrice)) return;
        //pack bought!
        isBought = true;
        RawImage packIcon = packPanel.transform.GetChild(0).GetComponent<RawImage>();
        Color c = packIcon.color;
        c.r = 1.0f;
        c.g = 1.0f;
        c.b = 1.0f;
        packIcon.color = c;
        packPanel.transform.GetChild(2).gameObject.SetActive(false);
        //buyPackButton = null;
        //enablePackButton = packPanel.transform.GetChild(1).GetComponent<Button>();
        isEnabled = false;
        enablePack();
    }

    public void enablePack()
    {
        isEnabled = !isEnabled;
        Image enableIcon = packPanel.transform.GetChild(1).GetComponent<Image>();
        enableIcon.sprite = isEnabled ? enabledSprites[0] : enabledSprites[1];
    }

    public List<RoomSO> getRooms()
    {
        return mySO.packRooms;
    }

    public void setPackPanel(GameObject panel)
    {
        packPanel = panel;
        RawImage packIcon = panel.transform.GetChild(0).GetComponent<RawImage>();
        packIcon.texture = mySO.packTex;
        panel.transform.GetChild(1).GetComponent<Image>().sprite = isEnabled ? enabledSprites[0] : enabledSprites[1];
        if (isBought)
        {
            //buyPackButton = null;
            //enablePackButton = panel.transform.GetChild(1).GetComponent<Button>();
            Color c = packIcon.color;
            c.r = 1.0f;
            c.g = 1.0f;
            c.b = 1.0f;
            packIcon.color = c;
            panel.transform.GetChild(2).gameObject.SetActive(false);
        }
        else
        {
            Button buyPackButton = panel.transform.GetChild(2).GetComponent<Button>();
            TMP_Text buttonText = buyPackButton.transform.GetComponentInChildren<TMP_Text>();
            buttonText.text = mySO.packDescription;
            isEnabled = false;
            //enablePackButton = null;
            Color c = packIcon.color;
            c.r = 0.5f;
            c.g = 0.5f;
            c.b = 0.5f;
            packIcon.color = c;
            panel.transform.GetChild(2).gameObject.SetActive(true);
        }
    }
    
    public int getTutorials()
    {
        return mySO.tutorialLevels;
    }
    public void intializePack(LevelShopScript ls, LevelPackSO so, Sprite[] enabledSprs)
    {
        if(so.defaultPack)
        {
            isBought = true;
            isEnabled = true;
        }
        shopData = ls;
        mySO = so;
        enabledSprites = enabledSprs;
    }
}
