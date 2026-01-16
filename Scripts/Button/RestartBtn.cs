using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartBtn : MonoBehaviour
{
    public void ReloadCurrentScene()
    {
        GameDataManager.Reset(); // 게임 데이터 초기화

        // 현재 씬의 이름을 얻어옴
        string currentSceneName = SceneManager.GetActiveScene().name;

        // 현재 씬을 다시 로드
        SceneManager.LoadScene(currentSceneName);
    }
}
