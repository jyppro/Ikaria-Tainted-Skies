using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeOut_Map : MonoBehaviour
{
    public FadeIn_Map fadeInMapScript;
    public Image fadeOutPage;
    private float fadeDuration = 1f;

    private void Start()
    {
        fadeInMapScript = this.GetComponent<FadeIn_Map>();
    }
    
    private void NextMap()
    {
        StartCoroutine(Fade_Out());
    }

    IEnumerator Fade_Out()
    {
        fadeOutPage.gameObject.SetActive(true);
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            fadeOutPage.color = new Color(0f, 0f, 0f, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        fadeOutPage.gameObject.SetActive(false);
        fadeInMapScript.Fade();
    }

    private void OnTriggerEnter(Collider other) { NextMap(); }
}
