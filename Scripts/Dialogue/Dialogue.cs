using UnityEngine;

//인스펙터창에서 수정가능
[System.Serializable]
public class Dialogue
{
    [Tooltip("캐릭터 이름")]
    public string name;

    [Tooltip("대사 내용")]
    public string[] contexts;
}

[System.Serializable]
public class DialogueEvent
{
    //이벤트 이름
    public string name;
    public Vector2 line;
    public Dialogue[] dialogues;
    [Space] //두번째 이후 나올 대화
    public Vector2 lineB;
    public Dialogue[] dialoguesB;
}