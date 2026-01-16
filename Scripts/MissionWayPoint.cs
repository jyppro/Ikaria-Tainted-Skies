using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionWayPoint : MonoBehaviour
{
    public Image img;
    public Transform player;
    public Transform target;
    public Transform maincam;
    public TMP_Text meter;
    public Vector3 offset;
    public GameObject marker;
    public Toggle markerActivate;
    public bool markerOn = false;

    public void Update()
    {
        if (markerOn == true && !CursorManager.IsSetting && markerActivate.isOn)
        {
            marker.SetActive(true);
            Waypoint();
        }
        else
        {
            marker.SetActive(false);
        }

        if (Vector3.Distance(target.position, player.position) < 5)
        {
            markerOn = false;
        }
    }

    void Waypoint()
    {
        float minX = img.GetPixelAdjustedRect().width / 2;
        float maxX = Screen.width - minX;

        float minY = img.GetPixelAdjustedRect().height / 2;
        float maxY = Screen.height - minY;

        Vector2 pos = Camera.main.WorldToScreenPoint(target.position + offset);

        if (Vector3.Dot((target.position - maincam.position), maincam.forward) < 0)
        {
            //타겟이 뒤에있다면
            if (pos.x < Screen.width / 2)
            {
                pos.x = maxX;
            }
            else
            {
                pos.x = minX;
            }
        }

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        img.transform.position = pos;
        meter.text = ((int)Vector3.Distance(target.position, player.position)).ToString() + "m";
    }
}