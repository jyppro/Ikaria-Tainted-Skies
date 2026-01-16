using UnityEngine;

public class Interaction : MonoBehaviour
{
    public float interactionRange = 3f;
    [SerializeField]
    private GameObject nearestObject;
    private bool isInRange = false;
    public LayerMask detectLayers;
    public static bool Isinteract = false;
    public static int record;
    DialogueManager theDM;

    private void Start() { theDM = FindObjectOfType<DialogueManager>(); }

    void Update()
    {
        // F 키를 누를 때 상호작용
        if (Input.GetKeyDown(KeyCode.F) && nearestObject != null && !Isinteract)
        {
            if(nearestObject.GetComponent<InteractionEvent>())
            {
                InteractionEvent interactionEvent = nearestObject.GetComponent<InteractionEvent>();
                RecordManager recordSystem = GameObject.Find("Manager").GetComponent<RecordManager>();
                theDM.ShowDialogue(nearestObject.transform.GetComponent<InteractionEvent>().GetDialgoue());
                // Debug.Log("상호작용: " + nearestObject.name);
                Isinteract = true;
                if(interactionEvent.recordNum != 0)
                {
                    recordSystem.ShowRecord(interactionEvent.recordNum);
                }
            }

            
            

            // 내가 추가한 코드
            if(nearestObject.GetComponent<InteractObj>()) // 가까운 오브젝트에 interactObj 스크립트가 들어있다면
            {
                nearestObject.GetComponent<InteractObj>().InteractToChange(); // 변화 실행
            }
            else
            {
                return;
            }

            if(nearestObject.GetComponent<CageDDR>())
            {
                nearestObject.GetComponent<CageDDR>().ddrGame();
            }
            else
            {
                return;
            }

            // 카메라 흔들림 실행
            if(nearestObject.GetComponent<CameraShake>())
            {
                nearestObject.GetComponent<CameraShake>().Shake();
            }
            else
            {
                return;
            }
        }

        // 주변 오브젝트 감지
        Collider[] colliders = new Collider[10]; // 원하는 배열 크기로 설정
        int colliderCount = Physics.OverlapSphereNonAlloc(transform.position, interactionRange, colliders, detectLayers);

        // 가장 가까운 오브젝트 찾기
        float closestDistance = float.MaxValue;
        nearestObject = null;
        isInRange = false;

        for (int i = 0; i < colliderCount; i++)
        {
            Collider collider = colliders[i];

            // 자기 자신인 경우 스킵
            if (collider.gameObject == gameObject) { continue; }

            float distance = Vector3.Distance(transform.position, collider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestObject = collider.gameObject;
                isInRange = true;
            }
        }

        // 주변 오브젝트에 interactObj가 들어있고, 해당 콜라이더가 트리거 상태라면 상호작용 실행
        if(nearestObject != null && !Isinteract && nearestObject.GetComponent<InteractObj>() 
            && nearestObject.GetComponent<Collider>().isTrigger)
        {
            theDM.ShowDialogue(nearestObject.transform.GetComponent<InteractionEvent>().GetDialgoue());
            // Debug.Log("상호작용: " + nearestObject.name);
            Isinteract = true;
            nearestObject.GetComponent<InteractObj>().InteractToChange(); // 변화 실행 : 오브젝트 파괴, 이동 등
        }
        else
        {
            return;
        }
    }
    
    // 상호작용 범위 표시를 위해 OnDrawGizmosSelected를 사용
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        // 범위 안에 오브젝트가 있을 때 표시
        if (isInRange)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, nearestObject.transform.position);
        }
    }
}