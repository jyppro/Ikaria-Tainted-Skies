using UnityEngine;
using UnityEngine.UI;

public class DDRsetting : MonoBehaviour
{
    int cntClear = 0;
    int cntArrow = 0;

    public GameObject arrowImg1;
    public GameObject arrowImg2;
    public GameObject arrowImg3;
    public GameObject arrowImg4;
    public GameObject arrowImg5;
    public GameObject arrowImg6;
    public GameObject arrowImg7;
    public GameObject ddrPan;

    public Sprite upArrow;
    public Sprite downArrow;
    public Sprite leftArrow;
    public Sprite rightArrow;
    public Sprite noneArrow;
    public static bool isClear = false;

    int[] aroArray = new int[7];

    void start()
    {
        cntClear = 0;
        cntArrow = 0;
        for (int i = 0; i < aroArray.Length; i++) { aroArray[i] = 0; }
        UpdateArrowImages();
    }

    void Update()
    {
        if (cntClear < 3)
        {
            if (ArrayIsZero(aroArray))
            {
                for (int i = 0; i < aroArray.Length; i++) { aroArray[i] = Random.Range(1, 5); }
                UpdateArrowImages();
            }

            if (cntArrow < 7)
            {
                int A = CheckUserInput();
                int B = aroArray[cntArrow];
                if (A == B)
                {
                    GameObject arrowObj = GetArrowObject(cntArrow);
                    arrowObj.GetComponent<Image>().sprite = noneArrow;
                    aroArray[cntArrow] = 0;
                    cntArrow++;
                }
            }
            else
            {
                cntArrow = 0;
                cntClear++;
            }
        }
        else
        {
            isClear = true;
            ddrPan.SetActive(false);
        }
    }

    bool ArrayIsZero(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] != 0)
            {
                return false;
            }
        }
        return true;
    }

    int CheckUserInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            return 1;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            return 2;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            return 3;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            return 4;
        }
        else
        {
            return 0;
        }
    }

    void UpdateArrowImages()
    {
        arrowImg1.GetComponent<Image>().sprite = GetArrowSprite(aroArray[0]);
        arrowImg2.GetComponent<Image>().sprite = GetArrowSprite(aroArray[1]);
        arrowImg3.GetComponent<Image>().sprite = GetArrowSprite(aroArray[2]);
        arrowImg4.GetComponent<Image>().sprite = GetArrowSprite(aroArray[3]);
        arrowImg5.GetComponent<Image>().sprite = GetArrowSprite(aroArray[4]);
        arrowImg6.GetComponent<Image>().sprite = GetArrowSprite(aroArray[5]);
        arrowImg7.GetComponent<Image>().sprite = GetArrowSprite(aroArray[6]);
    }

    Sprite GetArrowSprite(int direction)
    {
        switch (direction)
        {
            case 1:
                return upArrow;
            case 2:
                return downArrow;
            case 3:
                return leftArrow;
            case 4:
                return rightArrow;
            default:
                return noneArrow;
        }
    }

    GameObject GetArrowObject(int direction)
    {
        switch (direction)
        {
            case 0:
                return arrowImg1;
            case 1:
                return arrowImg2;
            case 2:
                return arrowImg3;
            case 3:
                return arrowImg4;
            case 4:
                return arrowImg5;
            case 5:
                return arrowImg6;
            case 6:
                return arrowImg7;
            default:
                return null;
        }
    }
}
