using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem; 
using TMPro;

public class GlassBreakMinigame : MonoBehaviour
{
    public GameObject GlassSprite;
    public GameObject GlassCrack1;
    public GameObject GlassCrack2;
    public GameObject GlassCrack3;
    public GameObject ActiveGlass;
    private int clicks;
    public Camera uiCamera;
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;
    public AudioSource audioSource;
    public AudioClip breakSound;
    public AudioClip[] hitSounds;
    public TextMeshProUGUI MoneyCount;
    public MinigameManager mm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActiveGlass = GlassSprite;
        GlassSprite.SetActive(true);
        GlassCrack1.SetActive(false);
        GlassCrack2.SetActive(false);
        GlassCrack3.SetActive(false);
        clicks = 6;
        originalPosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            Vector2 worldPos = uiCamera.ScreenToWorldPoint(mousePos);

            Collider2D hit = Physics2D.OverlapPoint(worldPos);

            if (hit != null && hit.gameObject == ActiveGlass)
            {
                clicks--;
                Shake();
                PlayRandomHit();
            }
        }
        if (clicks < 1){
            if (ActiveGlass == GlassSprite){
                ActiveGlass = GlassCrack1;
                GlassSprite.SetActive(false);
                GlassCrack1.SetActive(true);
                clicks = 6;
            }
            else if (ActiveGlass == GlassCrack1){
                ActiveGlass = GlassCrack2;
                GlassCrack1.SetActive(false);
                GlassCrack2.SetActive(true);
                clicks = 6;
            }
            else if (ActiveGlass == GlassCrack2){
                ActiveGlass = GlassCrack3;
                GlassCrack2.SetActive(false);
                GlassCrack3.SetActive(true);
                clicks = 6;
            }
            else if (ActiveGlass == GlassCrack3){
                mm.EndMinigame();
                //Debug.Log("Shattering!");
                audioSource.PlayOneShot(breakSound, 0.7f);
                gameObject.SetActive(false);
                Start();
            }
        }
    }

    void Shake(){
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine(){
        float elapsed = 0f;
        float duration = 0.15f; 

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            float factor = Mathf.SmoothStep(1f, 0f, t);

            float xOffset = Random.Range(-1f, 1f) * factor;
            float yOffset = Random.Range(-1f, 1f) * factor;

            transform.localPosition = originalPosition + new Vector3(xOffset, yOffset, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
    }

    void PlayRandomHit()
    {
        int randomIndex = Random.Range(0, hitSounds.Length);
        audioSource.PlayOneShot(hitSounds[randomIndex], 0.6f);
    }
}
