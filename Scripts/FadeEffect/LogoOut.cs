using UnityEngine;

public class LogoOut : MonoBehaviour
{
    [SerializeField] private GameObject logoUI;

    private void Update() 
    { 
        if (logoUI && Input.GetMouseButtonDown(0)) 
        {
            logoUI.SetActive(false);
        }
        else
        {
            return;
        }
    }
}
