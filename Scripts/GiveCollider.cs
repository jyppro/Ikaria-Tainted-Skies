using UnityEngine;

public class GiveCollider : MonoBehaviour
{
    public Collider targetCollider;
    public int newLayer = 6;

    void Update()
    {
        if (targetCollider != null && !targetCollider.gameObject.activeSelf)
        {
            gameObject.layer = newLayer;
        }
    }
}
