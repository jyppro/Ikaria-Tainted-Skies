using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject Main;
    public GameObject CineMachineManager;
    public GameObject cameraContainer;
    public GameObject Player;
    public int CurrentChapter;
    

    void Awake()
    {
        // 클리어한 챕터 정보를 읽어옴
        CurrentChapter = GameDataManager.GetClearedChapter();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 화면을 클릭했을 때
        {
            if(CurrentChapter < 1) // 첫 시작 이라면
            {
                return;
            }
            else // 진행된 챕터가 존재한다면
            {
                Main.SetActive(true);
            }
        }
    }
}
