using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Playables;

public class FadeIn_Map : MonoBehaviour
{
    public GameObject player;
    public GameObject cameraContainer;
    public Image fadeInPage;
    private float fadeDuration = 1f;
    public PlayableDirector timeline;
    public Vector3 PlayerPosition;

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        cameraContainer = GameObject.Find("CameraContainer");
    }

    public void Fade() { StartCoroutine(FadeInCoroutine()); }

    private IEnumerator FadeInCoroutine()
    {
        fadeInPage.gameObject.SetActive(true);
        float elapsedTime = 0f;

        if(timeline) { this.Production(); }
        if(PlayerPosition != Vector3.zero) { player.transform.position = PlayerPosition; }
        

        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            fadeInPage.color = new Color(0f, 0f, 0f, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        fadeInPage.gameObject.SetActive(false);
        this.gameObject.SetActive(false);
    }

    public void Production()
    {
        player.GetComponent<PlayerMovement>().enabled = false;
        cameraContainer.SetActive(false);
        timeline?.Play();
    }
}