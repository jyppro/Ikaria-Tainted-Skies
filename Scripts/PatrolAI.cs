using UnityEngine;

public class PatrolAI : MonoBehaviour
{
    public Vector3[] points; // 순찰 지점들을 저장할 배열
    public float moveSpeed = 10.0f; // 몬스터의 이동 속도
    private int currentWaypointIndex = 0; // 현재 목표 지점의 인덱스

    void Start()
    {
        if (points.Length == 0)
        {
            // Debug.LogError("순찰 지점이 설정되지 않았습니다!");
            enabled = false; // 스크립트 비활성화
            return;
        }
    }

    void Update()
    {
         // 현재 위치에서 목표 위치로 이동
        Vector3 destination = points[currentWaypointIndex];
        Vector3 direction = destination - transform.position;
        direction.Normalize();
        transform.position += direction * moveSpeed * Time.deltaTime;

        // 목표 지점을 바라보는 회전을 계산
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.1f);

        // 목표 지점에 도달했을 때 다음 목표 지점으로 변경
        if (Vector3.Distance(transform.position, destination) < 0.1f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % points.Length;
        }
    }
}
