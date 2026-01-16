using UnityEngine;
using UnityEngine.SceneManagement;

public class BoundaryManager : MonoBehaviour
{
    [SerializeField] private Collider[] boundaryColliders; // 바운더리 콜라이더 배열
    private Collider playerCollider; // 플레이어의 콜라이더
    public GameObject Player; // 플레이어 가져오기
    private int currentBoundaryIndex = 0; // 현재 활성화된 바운더리 인덱스

    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");

        // 플레이어의 콜라이더 가져오기
        playerCollider = Player.GetComponent<Collider>();

        // 초기 바운더리 설정
        SetBoundary(currentBoundaryIndex);
    }

    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { SetBoundary(currentBoundaryIndex); } // 현재 활성화된 바운더리 설정

    private void LateUpdate() { ConstrainPlayerToBoundary(); }

    private void ConstrainPlayerToBoundary()
    {
        // 경계 콜라이더와 플레이어 콜라이더가 모두 할당되어 있는지 확인
        if (boundaryColliders == null || playerCollider == null) { return; }

        Vector3 newPosition = Player.transform.position;

        for (int i = 0; i < 3; i++) // 범위 밖으로 못나가게 하기
        {
            float minBound = boundaryColliders[currentBoundaryIndex].bounds.min[i] + playerCollider.bounds.extents[i];
            float maxBound = boundaryColliders[currentBoundaryIndex].bounds.max[i] - playerCollider.bounds.extents[i];
            newPosition[i] = Mathf.Clamp(newPosition[i], minBound, maxBound);
        }
        Player.transform.position = newPosition;
    }

    // 현재 활성화된 바운더리 설정
    public void SetBoundary(int index)
    {
        if (boundaryColliders != null && index >= 0 && index < boundaryColliders.Length)
        {
            boundaryColliders[index].gameObject.SetActive(true);

            // 다른 바운더리를 비활성화
            for (int i = 0; i < boundaryColliders.Length; i++)
            {
                if (i != index) { boundaryColliders[i].gameObject.SetActive(false); }
            }
        }
    }

    public void ChangeToNextBoundary()
    {
        // 바운더리 인덱스가 유효한 범위 내에 있는지 먼저 확인
        if (currentBoundaryIndex < boundaryColliders.Length - 1)
        {
            // 현재 바운더리 인덱스를 증가시킴
            currentBoundaryIndex++;

            // 새로운 바운더리 설정
            SetBoundary(currentBoundaryIndex);
        } else { return; }
    }
}
