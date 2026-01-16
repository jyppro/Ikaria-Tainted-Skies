using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueBtn : MonoBehaviour
{
    public int Cleared;

    private void Start()
    {
        // 클리어한 챕터 정보를 읽어옴
        Cleared = GameDataManager.GetClearedChapter();
    }

    public void ContinueGame()
    {
        // 모든 데이터 로드
        GameDataManager.Load();

        // 저장된 챕터가 유효하면 해당 챕터의 위치 또는 씬으로 이동
        string sceneName = "Chapter" + (Cleared + 1);
        SceneManager.LoadScene(sceneName);
    }
}
