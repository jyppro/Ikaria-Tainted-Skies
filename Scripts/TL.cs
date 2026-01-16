using UnityEngine;
using UnityEngine.Playables;

public class TL : MonoBehaviour
{
    public PlayableDirector TimeLine;
    public GameObject Decibel;

    public void PlayTimeLine()
    {
        if(DDRsetting.isClear && TimeLine != null)
        {
            TimeLine.Play();
        }
    }

    void OnDisable()
    {
        PlayTimeLine();
        Decibel.SetActive(false);
    }
}
