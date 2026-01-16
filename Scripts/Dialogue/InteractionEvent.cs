using UnityEngine;

public class InteractionEvent : MonoBehaviour
{
    [SerializeField] DialogueEvent dialgoue;
    public bool point;
    private bool isFirst = true;
    public bool isSecond = true;
    public int recordNum = 0; //record순서

    public Dialogue[] GetDialgoue()
    {
    int currentLayer = gameObject.layer; //레이어 검사

    if (currentLayer == 6 || currentLayer == 15) //NPC오브젝트인지 체크
    {
        if (isFirst) // 첫번째 대화가 진행됬는지 체크
        {
            dialgoue.dialogues = DatabaseManager.instance.GetDialogue((int)dialgoue.line.x, (int)dialgoue.line.y);
            isFirst = false;
            if(transform.GetComponent<MissionWayPoint>() != null) { transform.GetComponent<MissionWayPoint>().markerOn = true; }
            
            return dialgoue.dialogues;
        }
        else // 두번째 이후 대화라면 dialoguesB를 실행
        {
            dialgoue.dialoguesB = DatabaseManager.instance.GetDialogue((int)dialgoue.lineB.x, (int)dialgoue.lineB.y);
            isSecond = false;
            return dialgoue.dialoguesB;
        }
        
    }
    else //일반 대화오브젝트라면 자체 대화를 실행
    {
        return dialgoue.dialogues;
    }
    }
}