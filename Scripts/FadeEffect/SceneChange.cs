using UnityEngine;

public class SceneChange : MonoBehaviour
{
    public string SceneName;
    public int ChapterNum;

    private void OnTriggerEnter(Collider other)
    {
        GameDataManager.ChapterClear(ChapterNum);
        LoadingSceneController.Instance.LoadScene(SceneName);
    }
}
