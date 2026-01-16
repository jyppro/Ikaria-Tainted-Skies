using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static int clearedChapter = 0; // 예시로 클리어한 챕터를 0로 초기화
    public static int Coin = 0;
    public static int Dialogue = 0;
    public static Vector3 myVector;


    private void Start()
    {
        // 게임 시작 시 저장된 클리어한 챕터 불러오기
        if (PlayerPrefs.HasKey("ClearedChapter"))
        {
            clearedChapter = PlayerPrefs.GetInt("ClearedChapter");
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("ClearedChapter", clearedChapter);
        PlayerPrefs.SetInt("Coin", Coin);
        PlayerPrefs.SetInt("Dialogue", Dialogue);

        // Vector3를 PlayerPrefs로 저장
        PlayerPrefs.SetFloat("PosX", myVector.x);
        PlayerPrefs.SetFloat("PosY", myVector.y);
        PlayerPrefs.SetFloat("PosZ", myVector.z);
    }

    public static void Load()
    {
        PlayerPrefs.GetInt("ClearedChapter");
        PlayerPrefs.GetInt("Coin");
        PlayerPrefs.GetInt("Dialogue");

        // Vector3를 PlayerPrefs에서 불러오기
        Vector3 loadedVector = new Vector3
        (
            PlayerPrefs.GetFloat("PosX"),
            PlayerPrefs.GetFloat("PosY"),
            PlayerPrefs.GetFloat("PosZ")
        );
    }

    public static void Reset() { PlayerPrefs.DeleteAll(); }

    // 챕터 클리어 시 호출할 함수
    public static void ChapterClear(int chapterNumber)
    {
        if (chapterNumber > clearedChapter)
        {
            // 높은 챕터 번호만 저장 (이전 챕터를 거치지 않고 클리어한 경우)
            clearedChapter = chapterNumber;

            // PlayerPrefs에 클리어한 챕터 저장
            PlayerPrefs.SetInt("ClearedChapter", clearedChapter);
            PlayerPrefs.Save(); // 변경사항 저장
        }
    }

    // PlayerPrefs에 저장된 클리어한 챕터를 반환하는 함수
    public static int GetClearedChapter() { return clearedChapter; }
}
