using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    public GameObject CrushCoin;
    public GameObject PullCoin;

    [Space]
    [SerializeField]
    private Image coin1;
    [SerializeField]
    private Image coin2;
    [SerializeField]
    private Image coin3;
    [SerializeField]
    private Image coin4;
    [SerializeField]
    private Image coin5;
    [SerializeField]
    private Image coin6;
    [SerializeField]
    private Image coin7;
    [SerializeField]
    private Image coin8;
    [SerializeField]
    private Image coin9;
    [SerializeField]
    private Image coin10;
    [SerializeField]
    private Image coin11;
    [SerializeField]
    private Image coin12;
    [SerializeField]
    private Image coin13;
    [SerializeField]
    private Image coin14;
    [SerializeField]
    private Image coin15;
    [SerializeField]
    private Image coin16;
    [SerializeField]
    private Image coin17;
    [SerializeField]
    private Image coin18;
    [SerializeField]
    private Image coin19;
    [SerializeField]
    private Image coin20;
    [SerializeField]
    private Color On;

    void Start()
    {
        Grap.coinCnt = 0;
    }

    void Update()
    {
        switch (Grap.coinCnt)
        {
            case 1: coin1.color = On; break;
            case 2: coin2.color = On; break;
            case 3: coin3.color = On; break;
            case 4: coin4.color = On; break;
            case 5: coin5.color = On; break;
            case 6: coin6.color = On; break;
            case 7: coin7.color = On; break;
            case 8: coin8.color = On; break;
            case 9: coin9.color = On; break;
            case 10: coin10.color = On; break;
            case 11: coin11.color = On; break;
            case 12: coin12.color = On; break;
            case 13: coin13.color = On; break;
            case 14: coin14.color = On; break;
            case 15: coin15.color = On; break;
            case 16: coin16.color = On; break;
            case 17: coin17.color = On; break;
            case 18: coin18.color = On; break;
            case 19: coin19.color = On; break;
            case 20:
                CrushCoin.SetActive(false);
                PullCoin.SetActive(true);
                break;

        }
    }
}
