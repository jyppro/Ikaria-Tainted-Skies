using UnityEngine;

public class RecordManager : MonoBehaviour
{
    public GameObject record1;
    public GameObject record2;
    public GameObject record3;
    public GameObject record4;
    public GameObject record5;
    public GameObject record6;
    public GameObject record7;
    public GameObject record8;
    public GameObject record9;
    public GameObject record10;
    public GameObject record11;
    public GameObject record12;
    public GameObject record13;
    public GameObject record14;
    public GameObject record15;
    public GameObject record16;



    public void ShowRecord(int x) //각 NPC의 recordNum을 받아와서 해당 record를 활성화
    {
        switch (x)
        {
            case 1: record1.SetActive(true); break;
            case 2: record2.SetActive(true); break;
            case 3: record3.SetActive(true); break;
            case 4: record4.SetActive(true); break;
            case 5: record5.SetActive(true); break;
            case 6: record6.SetActive(true); break;
            case 7: record7.SetActive(true); break;
            case 8: record8.SetActive(true); break;
            case 9: record9.SetActive(true); break;
            case 10: record10.SetActive(true); break;
            case 11: record11.SetActive(true); break;
            case 12: record12.SetActive(true); break;
            case 13: record13.SetActive(true); break;
            case 14: record14.SetActive(true); break;
            case 15: record15.SetActive(true); break;
            case 16: record16.SetActive(true); break;
        }
    }
}