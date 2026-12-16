using System.Collections;
using System.Collections.Generic;
using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;

public class GameplayManager : MonoBehaviour
{
    public MapManager map;
    public static GameplayManager Instance;

    public GameObject menuGO;
    public Button resetLevel;
    public Button resetGame;
    public Button skipLevel;

    public TMP_Text moneyText;
    public TMP_Text moneyMultiplierText;
    public TMP_Text menuMoneytext;
    public TMP_Text timerText;
    public GameObject blackscreen;
    private RawImage blackImage;

    public float gameCountDown = 600;
    private float timer;
    private float checkpointMoney;

    [HideInInspector]
    public int money;

    private string timerTxt = "Museum\nOpens in: ";
    private string moneyTxt = "Money:\n";

    [HideInInspector]
    public List<RoomSO> rooms;
    private int currentRoom = 0;

    public TMP_Text multiplierText;
    private float moneyMultiplier = 1.0f;

    public float blackScreenFadeTime = 0.3f;

    public GameObject gameOverScreen;
    private RawImage GameOverImage;
    public TMP_Text finalMoney;
    public TMP_Text finalRooms;
    public Button StartOverButton;
    public Button MainMenuButton;

    public GameObject startScreen;
    public Button beginButton;
    public TMP_Text beginningText;
    public AudioSource audioSource;
    public AudioClip[] GameOverSounds;
    public AudioClip ticktock;
    public AudioClip ching;
    public Texture[] gameOverTexs;

    private int currentPanel = 0;

    private bool load = false;
    private bool inGame = false;
    private bool played = false;

    public Material skyMat;
    public Animator animator;
    private int c = 12;
    public bool instantStart = false;
    private int roomsCompleted;
    public int numSkips = 3;
    public TMP_Text skipText;

    public int menuMoney;
    public float maxMoneyOnRun;
    public LevelShopScript shopScr;
    public GameObject mainMenu;
    public GameObject shopMenu;
    public Button OpenShop;
    public Button StartGameFromMainMenu;
    public Sprite emptyStartScreen;
    public Sprite windowExplosionStartScreen;
    public ParticleSystem windowParticles;
    public ParticleSystem smokeParticles;
    public Image a;
    public Image s;

    private void Start()
    {
        Camera.main.transform.rotation = Quaternion.Euler(0,135,0);
        skyMat.SetColor("_a", Color.black);
        skyMat.SetColor("_b", Color.black);

        deactivateOutline();

        resetLevel.onClick.AddListener(revertToCheckpoint);
        resetGame.onClick.AddListener(gameOver);
        Instance = this;

        StartOverButton.onClick.AddListener(StartOver);
        MainMenuButton.onClick.AddListener(openMenu);
        blackImage = blackscreen.GetComponent<RawImage>();

        beginningText.text = "Next";
        //startPanel.sprite = openingPanels != null && openingPanels.Count > 0 ? openingPanels[0] : null;

        OpenShop.onClick.AddListener(openShop);
        StartGameFromMainMenu.onClick.AddListener(StartGameFromMenu);

        beginButton.onClick.AddListener(Begin);
        GameOverImage = gameOverScreen.GetComponent<RawImage>();

        skipLevel.onClick.AddListener(Skip);

        playMenuMusic();
    }

    bool changingMoney = false;
    private void Update()
    {
        if(inGame)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                gameOver();
            }
            if (timer <= 30 && played == false){
                audioSource.PlayOneShot(ticktock);
                played = true;
            }
            timerText.text = timerTxt + $"{(int)timer / 60} : {(int)timer % 60}";

            string col = "red";
            if(timer % 2 > 1) col = "black";
            timerText.text = timerTxt + "\n" + "<color=" + col + ">" + $"{(int)timer / 60} : " +((int)timer % 60 < 10 ? "0": "")+ $"{(int)timer % 60}" + "</color>";
            if(!changingMoney) moneyText.text = moneyTxt + $"{money:F0}";
        }
    }

    public List<bool> forcedRooms;
    private void startGame()
    {
        activateOutline();
        menuGO.SetActive(true);
        currentRoom = 0;
        money = 0;
        moneyMultiplier = 1.0f;
        moneyMultiplierText.text = $"Mult:\nx{moneyMultiplier:F1}";
        played = false;
        roomsCompleted = 0;
        timer = gameCountDown;
        rooms.Clear();
        rooms = shopScr.getRooms(forcedRooms, true, out int startingShuffleIdx);
        shuffleWithTutorials(startingShuffleIdx);
        loadNextRoom(true);
        inGame = true;
    }

    private void shuffleWithTutorials(int startingShuffleIdx = -1)
    {
        if (startingShuffleIdx != -1)
        {
            //shuffles tutorials
            ListExtensions.Shuffle(rooms, 0, startingShuffleIdx - 1);

            //shuffles regular levels
            ListExtensions.Shuffle(rooms, startingShuffleIdx);
        }
        //shuffles all
        else ListExtensions.Shuffle(rooms);
    }

    public void Skip()
    {
        if (numSkips <= 0) return;
        else numSkips--;
        skipText.text = $"Skips\nLeft:{numSkips}";
        shopScr.consumedSkips();
        loadNextRoom(false, true, true);
    }

    public void loadNextRoom(bool isFirst = false, bool nextRoom = true, bool skipped = false)
    {
        if (nextRoom)
        {
            //get current money multiplier
            if(!skipped && !isFirst)
            {
                float newMultiplier = map.getMultiplier();
                StartCoroutine(moneyMultBerryBerry(moneyMultiplier * newMultiplier));
            }

            currentRoom = isFirst ? 0 : currentRoom + 1;
        }

        //reshuffles room order on completion
        if (currentRoom >= rooms.Count) { shuffleWithTutorials(); currentRoom = 0; }
        if (nextRoom && !isFirst) roomsCompleted++;
        StartCoroutine(fadeIn(loadWhenBlack, isFirst));
    }

    private void loadWhenBlack()
    {
        startScreen.SetActive(false);
        RoomSO toLoad = rooms[currentRoom];
        map.loadRoom(toLoad);

        checkpointMoney = money;
    }

    public void Begin()
    {
        if(c <= 0 || instantStart)
        {
            PlayWindowCutscene();
        }
        else if(c == 1)
        {
            beginningText.text = "Begin Heist?";
            //currentPanel++;
        }
        else
        {
            beginningText.text = "Next";
            //currentPanel++;
        }
        c--;
        animator.SetTrigger("a");
    }
    IEnumerator CameraPan()
    {
        float time = 0;
        Camera.main.transform.rotation = Quaternion.Euler(0, 135, 0);
        skyMat.SetColor("_a", Color.black);
        skyMat.SetColor("_b", Color.black);
        yield return new WaitForSeconds(0.6f);
        float timeToPan = 1.8f;
        while (time < timeToPan)
        {
            float t = time / timeToPan;
            Camera.main.transform.rotation = Quaternion.Lerp(Quaternion.Euler(0,135,0),Quaternion.Euler(35.26f,135,0), t);
            skyMat.SetColor("_a", Color.Lerp(Color.black, new Color(0.3540832f, 0.3724749f, 0.5169811f, 1), t));
            skyMat.SetColor("_b", Color.Lerp(Color.black,  new Color(0.2901961f, 0.3254901f, 0.427451f, 1), t));
            yield return null;
            time += Time.deltaTime;
        }

        //ensure camera panned correctly
        Camera.main.transform.rotation = Quaternion.Euler(35.26f, 135, 0);
    }
    public void addMoney(float amount)
    {
        Debug.Log($"Amount: {amount} and multiplied: {amount * moneyMultiplier}");
        amount *= moneyMultiplier;
        StartCoroutine(moneyBerryBerry((int)amount + money));
        audioSource.PlayOneShot(ching);
    }

    public new ParticleSystem particleSystem;

    public IEnumerator moneyBerryBerry(float newMoney)
    {
        float animationTime = 1f;
        float initialMoney = money;
        money = (int)newMoney;

        float time = 0;
        changingMoney = true;
        while (time < animationTime)
        {
            time += Time.deltaTime;
            float t = time / animationTime;
            float m = (int)Mathf.Lerp(initialMoney, newMoney, t);
            moneyText.text = moneyTxt + $"{m:F0}";
            particleSystem.Play();
            yield return null;
        }
        changingMoney = false;
    }

    public IEnumerator moneyMultBerryBerry(float newMult)
    {
        float animationTime = 1f;
        float initialMult = moneyMultiplier;
        moneyMultiplier = newMult;
        yield return new WaitForSeconds(0.6f);
        float time = 0;
        while (time < animationTime)
        {
            time += Time.deltaTime;
            float t = time / animationTime;
            float m = Mathf.Lerp(initialMult, newMult, t);
            moneyMultiplierText.text =  $"Mult:\nx{m:F2}";
            yield return null;
        }
    }


    public void revertToCheckpoint()
    {
        money = (int)checkpointMoney;

        loadNextRoom(currentRoom == 0, false);
    }

    private void deactivateOutline()
    {
        Shader.SetGlobalFloat("_b", 1);
    }
    private void activateOutline()
    {
        Shader.SetGlobalFloat("_b", 0);
    }

    private void gameOver()
    {
        deactivateOutline();
        beginButton.gameObject.SetActive(true);
        GetComponent<Animator>().enabled = true;
        s.enabled = true;
        StartCoroutine(fadeMusic(0.5f));

        //Debug.Log("reset extras!");
        map.resetExtras();

        inGame = false;
        menuGO.SetActive(false);
        gameOverScreen.SetActive(true);
        StartCoroutine(fadeGameOver());

        RectTransform startPanel = startScreen.GetComponent<RectTransform>();
        startPanel.localScale = originalScale;
        startPanel.localPosition = originalPos;

        Texture endScreen;
        if(money > 2000)
        {
            endScreen = gameOverTexs[0];
            audioSource.PlayOneShot(GameOverSounds[0]);
        }
        else
        {
            endScreen = gameOverTexs[1];
            audioSource.PlayOneShot(GameOverSounds[1]);
        }

        gameOverScreen.GetComponent<RawImage>().texture = endScreen;

        menuMoney += money;
        menuMoneytext.text = "Money:\n" + menuMoney;

        finalMoney.text = "Money\nearned:\n " + money;
        finalRooms.text = "Rooms\nfinished:\n " + roomsCompleted;
    }
    private IEnumerator fadeGameOver()
    {
        float timeSinceStart = 0;
        while (timeSinceStart < blackScreenFadeTime)
        {
            timeSinceStart += Time.deltaTime;

            float t = timeSinceStart / blackScreenFadeTime;

            Color c = GameOverImage.color;
            float a = Mathf.SmoothStep(0f, 1f, t);
            c.a = a;

            GameOverImage.color = c;

            yield return null;
        }
    }

    private void StartOver()
    {
        playGameMusic();
        gameOverScreen.SetActive(false);
        startGame();
    }

    private IEnumerator fadeIn(Action func, bool quickLoad = false)
    {
        blackscreen.SetActive(true);
        float timeSinceStart = 0;
        while (timeSinceStart < blackScreenFadeTime)
        {
            timeSinceStart += Time.deltaTime;

            float t = (timeSinceStart / blackScreenFadeTime);

            Color c = blackImage.color;
            float a = Mathf.SmoothStep(0f, 1.4f, t);
            c.a = a;

            blackImage.color = c;

            yield return null;
        }

        func?.Invoke();
        StartCoroutine(fadeOut(quickLoad));
    }
    private IEnumerator fadeOut(bool quickLoad)
    {
        float timeSinceStart = 0;

        while (timeSinceStart < blackScreenFadeTime)
        {
            timeSinceStart += Time.deltaTime;

            float t = timeSinceStart / blackScreenFadeTime;

            Color c = blackImage.color;
            float a = Mathf.SmoothStep(1.4f, 0f, t);
            c.a = a;

            blackImage.color = c;

            yield return null;
        }

        blackscreen.SetActive(false);
    }

    #region mainMenu
    public AudioClip bad;
    public bool attemptBuyPack(int price)
    {
        if(menuMoney >= price)
        {
            StartCoroutine(moneyMenuBerryBerry(menuMoney - price));
            audioSource.PlayOneShot(ching);
            return true;
        }
        audioSource.PlayOneShot(bad);
        return false;
    }

    public bool attemptBuySkips(int price)
    {
        if (menuMoney >= price)
        {
            StartCoroutine(moneyMenuBerryBerry(menuMoney - price));
            numSkips++;
            skipText.text = $"Skips\nLeft:{numSkips}";
            audioSource.PlayOneShot(ching);
            return true;
        }
        audioSource.PlayOneShot(bad);
        return false;
    }


    public IEnumerator moneyMenuBerryBerry(float newMoney)
    {
        float animationTime = 1f;
        float initialMoney = menuMoney;
        menuMoney = (int)newMoney;
        float time = 0;

        while (time < animationTime)
        {
            time += Time.deltaTime;
            float t = time / animationTime;
            float m = (int)Mathf.Lerp(initialMoney, newMoney, t);
            menuMoneytext.text = "Money:\n" + m;
            yield return null;
        }
    }

    public void openMenu()
    {
        playMenuMusic();
        startScreen.SetActive(false);
        gameOverScreen.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void openShop()
    {
        shopMenu.SetActive(true);
    }

    public void StartGameFromMenu()
    {
        if (!instantStart) StartCoroutine(fadeIn(changeActive));
        else StartCoroutine(fadeMenu());
    }

    private bool incutscene = false;
    public Image fadeScreen;
    public void changeActive()
    {
        mainMenu.SetActive(false);
        startScreen.SetActive(true);
    }

    IEnumerator fadeMenu()
    {
        fadeScreen.gameObject.SetActive(true);

        float time = 0;
        float timeToFade = 0.5f;
        while(time < timeToFade)
        {
            time += Time.deltaTime;
            float t = time / timeToFade;

            Color c = fadeScreen.color;
            c.a = t;
            fadeScreen.color = c;

            yield return null;
        }
        yield return new WaitForSeconds(0.6f);
        scratch();
    }

    private void scratch()
    {
        Color c = fadeScreen.color;
        c.a = 0;
        fadeScreen.color = c;
        fadeScreen.gameObject.SetActive(false);
        changeActive();
        PlayWindowCutscene();
    }

    public void PlayWindowCutscene()
    {
        if (incutscene) return;
        GetComponent<Animator>().enabled = false;
        beginButton.gameObject.SetActive(false);
        a.sprite = emptyStartScreen;
        s.enabled = false;
        StartCoroutine(windowExplosion());
    }

    public Vector3 targetScale = new Vector3(1.5f, 1.5f, 1.0f);
    public Vector3 targetPosition = new Vector3(1.5f, 1.5f, 1.0f);
    private Vector3 originalPos;
    private Vector3 originalScale;

    public AudioClip glassExplosion;
    IEnumerator windowExplosion()
    {
        yield return new WaitForSeconds(0.2f);
        incutscene = true;
        float time = 0;
        float zoomTime = 2;
        RectTransform startPanel = startScreen.GetComponent<RectTransform>();
        originalScale = startPanel.localScale;
        originalPos = startPanel.localPosition;
        
        StartCoroutine(fadeMusic(1.5f));
        while (time < zoomTime)
        {
            time += Time.deltaTime;
            float t = time / zoomTime;
            float u = Mathf.SmoothStep(0, 1, t);

            startPanel.localScale = Vector3.Lerp(originalScale, targetScale, u);
            startPanel.localPosition = Vector3.Lerp(originalPos, targetPosition, u);

            yield return null;
        }

        audioSource.clip = glassExplosion;
        playGameMusic();
        audioSource.Play();

        a.sprite = windowExplosionStartScreen;
        time = 0;
        windowParticles.Emit(18); 
        smokeParticles.Emit(12);
        StartCoroutine(ShakeUI(startPanel, 0.6f, 50f));
        yield return new WaitForSeconds(1.2f);

        //begin new music
        incutscene = false;
        startGame();
        instantStart = true;
        StartCoroutine(CameraPan());
    }

    public IEnumerator ShakeUI(RectTransform target, float duration, float magnitude)
    {
        Vector3 originalPosition = target.localPosition;
        float time = 0;

        while (time < duration)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * magnitude * (1 - time / duration);//shaking slows
            target.localPosition = originalPosition + (Vector3)offset;

            time += Time.deltaTime;
            yield return null;
        }

        target.localPosition = originalPosition;
    }

    public AudioClip menuMusic;
    public AudioClip gameMusic;

    void playMenuMusic()
    {
        AudioSource music = Camera.main.GetComponent<AudioSource>();
        music.volume = 1;
        music.clip = menuMusic;
        music.Play();
    }

    void playGameMusic()
    {
        AudioSource music = Camera.main.GetComponent<AudioSource>();
        music.volume = 1;
        music.clip = gameMusic;
        music.Play();
    }

    IEnumerator fadeMusic(float fadeTime)
    {
        float time = 0;
        AudioSource music = Camera.main.GetComponent<AudioSource>();
        float startVolume = music.volume;
        while (time < fadeTime)
        {
            time += Time.deltaTime;
            music.volume = Mathf.Lerp(startVolume, 0, time / fadeTime);
            yield return null;
        }
        music.Stop();
    }

    #endregion
}
public static class ListExtensions
{
    public static void Shuffle<T>(this List<T> list, int startShuffle = 0, int endShuffle = -1)
    {
        if (endShuffle < 0 || endShuffle >= list.Count) endShuffle = list.Count - 1;
        for (int i = endShuffle; i > startShuffle; i--)
        {
            int j = UnityEngine.Random.Range(startShuffle, i + 1); // Inclusive min, exclusive max
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}