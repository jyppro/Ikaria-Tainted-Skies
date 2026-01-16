using UnityEngine;
using UnityEngine.Playables;

public class InteractObj : MonoBehaviour
{
    public GameObject[] objectsToInteractWith; // 상호작용할 오브젝트 배열
    public GameObject[] activateObjs; // 활성화할 오브젝트 배열
    public GameObject[] disableObjs; // 비활성화할 오브젝트 배열

    public Vector3 newObjectPosition; // 옮길 위치 설정
    public bool destroyObject = false; // 오브젝트 파괴 여부
    public PlayableDirector timeline;
    public GameObject manager;

    public void InteractToChange()
    {
        // 타임라인 있으면 실행
        if(timeline != null) { timeline.Play(); }

        // 매니저가 있으면 다음바운더리로 변경
        if(manager != null) { manager.GetComponent<BoundaryManager>().ChangeToNextBoundary(); }

        // 배열이 모두 비어있으면 실행을 건너뜁니다.
        if (objectsToInteractWith.Length == 0 && activateObjs.Length == 0 && disableObjs.Length == 0) { return; }

        for (int i = 0; i < activateObjs.Length; i++)
        {
            GameObject activateObj = activateObjs[i];
            
            // 오브젝트 활성화
            activateObj?.SetActive(true);
        }

        for (int i = 0; i < disableObjs.Length; i++)
        {
            GameObject disableObj = disableObjs[i];
            
            // 오브젝트 비활성화
            disableObj?.SetActive(false);
        }

        // 상호작용할 오브젝트들을 반복하여 처리
        for (int i = 0; i < objectsToInteractWith.Length; i++)
        {
            GameObject objectToInteractWith = objectsToInteractWith[i];

            if (objectToInteractWith != null)
            {
                // 오브젝트를 새로운 위치로 이동
                if (newObjectPosition != Vector3.zero) { objectToInteractWith.transform.position = newObjectPosition; }

                // 오브젝트 파괴
                if (destroyObject) { Destroy(objectToInteractWith); }
            }
        }
    }
}
