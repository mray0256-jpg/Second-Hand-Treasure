using UnityEngine;
using UnityEngine.UI;

public class LevelSlopScript : MonoBehaviour
{
    public Button buyPackButton;
    public Button enablePackButton;
    public LevelShopScript levelShop;
    public int SlotID;

    private void OnEnable()
    {
        buyPackButton.onClick.AddListener(attemptBuyPack);
        enablePackButton.onClick.AddListener(enablePack);
    }

    private void OnDisable()
    {
        buyPackButton.onClick.RemoveListener(attemptBuyPack);
        enablePackButton.onClick.RemoveListener(enablePack);
    }

    void attemptBuyPack()
    {
        levelShop.onAttemptBuy(SlotID);
    }
    void enablePack()
    {
        levelShop.onAttemptEnable(SlotID);
    }
}
