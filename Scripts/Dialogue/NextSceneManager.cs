using UnityEngine;

public class NextSceneManager : MonoBehaviour
{
    public string SceneName;
    public int ChapterNum;
    public GameObject Obj;
    private bool IsDone = false;

    void Update()
    {
        if(Obj.GetComponent<InteractionEvent>().isSecond == false && !Interaction.Isinteract && !IsDone)
        {
            IsDone = true;
            GameDataManager.ChapterClear(ChapterNum);
            LoadingSceneController.Instance.LoadScene(SceneName);
        }
    }
}
