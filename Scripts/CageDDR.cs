using UnityEngine;

public class CageDDR : MonoBehaviour
{
    public GameObject DDR;

    public void ddrGame()
    {
        if(Grap.isGrap)
        {
            DDR.SetActive(true);
        }
    }
}
