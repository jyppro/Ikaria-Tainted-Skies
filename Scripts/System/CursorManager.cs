using UnityEngine;
using UnityEngine.UI;

public class CursorManager : MonoBehaviour
{
    [SerializeField] GameObject Option;
    [SerializeField] Button backBtn;

    public static bool IsSetting = false;


    void Update()
    {
        if (Interaction.Isinteract || IsSetting)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!IsSetting)
            {
                SettingOn();
            }
            else
            {
                backBtn.onClick.Invoke();
                SettingOff();
            }
        }
    }

    void SettingOn()
    {
        Option.SetActive(true);
        IsSetting = true;
        Time.timeScale = 0;
    }

    public void SettingOff()
    {
        Option.SetActive(false);
        IsSetting = false;
        Time.timeScale = 1;
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
