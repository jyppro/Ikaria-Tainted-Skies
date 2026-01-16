using UnityEngine;

public class Grap : MonoBehaviour
{
    public LayerMask grapLayers;
    public LayerMask coinLayers;
    public float GrapRange = 3f;
    [SerializeField]
    private Transform nearestObject;
    public Transform foot;
    private bool isInRange = false;
    private Rigidbody nearestObjectRigidbody;
    public static int coinCnt;
    public static bool isGrap;
    

    void Update()
    {
        Collider[] colliders = new Collider[10];
        int colliderCount = Physics.OverlapSphereNonAlloc(transform.position, GrapRange, colliders, grapLayers | coinLayers);

        float closestDistance = float.MaxValue;
        nearestObject = null;
        isInRange = false;



        for (int i = 0; i < colliderCount; i++)
        {
            Collider collider = colliders[i];

            if (collider.gameObject == gameObject)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, collider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestObject = collider.transform;
                nearestObjectRigidbody = nearestObject.GetComponent<Rigidbody>();
                isInRange = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.F) && nearestObject != null && IsObjectInLayer(nearestObject.gameObject, coinLayers)) // 코인 획득
            {
                coinCnt++;
                if(nearestObject.GetComponent<InteractObj>()) // 가까운 오브젝트에 interactObj 스크립트가 들어있다면
                {
                    nearestObject.GetComponent<InteractObj>().InteractToChange(); // 변화 실행
                }
                Destroy(nearestObject.gameObject);
            }
        
            if (Input.GetMouseButton(0) && nearestObject != null && IsObjectInLayer(nearestObject.gameObject, grapLayers))
            {
                Gripping();
            }
            else if (Input.GetMouseButtonUp(0) && nearestObject != null && isGrap)
            {
                Drop();
            }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, GrapRange);

        if (isInRange)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawLine(transform.position, nearestObject.transform.position);
        }
    }

    void Gripping()
    {
        isGrap = true;
        nearestObjectRigidbody.useGravity = false;
        nearestObjectRigidbody.isKinematic = true;

        nearestObject.SetParent(foot);
        nearestObject.localPosition = new Vector3(0.0f, 0.1f, 0.1f);
    }

    void Drop()
    {
        isGrap = false;
        nearestObjectRigidbody.useGravity = true;
        nearestObjectRigidbody.isKinematic = false;

        nearestObject.SetParent(null);
    }

    bool IsObjectInLayer(GameObject obj, LayerMask layerMask)
    {
        int objLayerMask = 1 << obj.layer;
        return (layerMask.value & objLayerMask) != 0;
    }
}
