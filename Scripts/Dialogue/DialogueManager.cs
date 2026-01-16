using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] GameObject go_DialogueBar;
    [SerializeField] GameObject go_NameBar;
    [SerializeField] Text txt_Dialogue;
    [SerializeField] Text txt_Name;

    Dialogue[] dialogues;
    Interaction theIC;

    bool isDialogue = false;
    bool isNext = false; // 특정 키 입력 대기

    [Header("텍스트 출력 딜레이")]
    [SerializeField] float textDelay;

    int lineCount = 0; // 대화 카운트
    int contextCount = 0; //대사 카운트

    private void Start()
    {
        theIC = FindObjectOfType<Interaction>();
    }

    void Update()
    {
        if (isDialogue)
        {
            if (isNext)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    isNext = false;
                    txt_Dialogue.text = "";
                    if (++contextCount < dialogues[lineCount].contexts.Length)
                    {
                        StartCoroutine(TypeWriter());
                    }
                    else
                    {
                        contextCount = 0;
                        if(++lineCount < dialogues.Length)
                        {
                            StartCoroutine(TypeWriter());
                        }
                        else
                        {
                            EndDialogue();
                        }
                    }
                }
            }
        }
    }

    public void ShowDialogue(Dialogue[] p_dialogues)
    {
        isDialogue = true;
        txt_Dialogue.text = "";
        txt_Name.text = "";
        dialogues = p_dialogues;

        StartCoroutine(TypeWriter());
    }

    public void EndDialogue()
    {
        isDialogue = false;
        contextCount = 0;
        lineCount = 0;
        dialogues = null;
        isNext = false;
        Interaction.Isinteract = false;
        SettingUI(false);
    }

    IEnumerator TypeWriter()
    {
        SettingUI(true);
        string t_ReplaceText = dialogues[lineCount].contexts[contextCount];
        t_ReplaceText = t_ReplaceText.Replace("`", ",");
        t_ReplaceText = t_ReplaceText.Replace("\\n", "\n");
        
        bool t_balck = false, t_red = false, t_yellow = false;
        bool t_ignore = false;

        for(int i = 0; i < t_ReplaceText.Length; i++)
        {
            switch (t_ReplaceText[i])
            {
                case 'ⓑ': t_balck = true; t_red = false; t_yellow = false; t_ignore = true; break;
                case 'ⓡ': t_balck = false; t_red = true; t_yellow = false; t_ignore = true; break;
                case 'ⓨ': t_balck = false; t_red = false; t_yellow = true; t_ignore = true; break;
            }
            string t_letter = t_ReplaceText[i].ToString();

            if (!t_ignore)
            {
                if (t_balck) { t_letter = "<color=#FFFFFF>" + t_letter + "</color>"; }
                else if (t_red) { t_letter = "<color=#FF0000>" + t_letter + "</color>"; }
                else if (t_yellow) { t_letter = "<color=#FFFF00>" + t_letter + "</color>"; }
                txt_Dialogue.text += t_letter;
            }
            t_ignore = false;
            
            yield return new WaitForSeconds(textDelay);
        }
        isNext = true;
    }

    void SettingUI(bool p_flag)
    {
        go_DialogueBar.SetActive(p_flag);

        if (p_flag)
        {
            if (dialogues[lineCount].name == "")
            {
                go_NameBar.SetActive(false);
            }
            else
            {
                go_NameBar.SetActive(true);
                txt_Name.text = dialogues[lineCount].name;
            }
        }
        else //대화가 진행중이 아닐때 이름창도 강제종료
        {
            go_NameBar.SetActive(p_flag);
        }
    }
}