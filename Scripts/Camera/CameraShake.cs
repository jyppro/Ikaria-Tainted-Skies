using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public Transform cameraTransform; // 카메라의 Transform
    public Transform mainCam; // 카메라 컨테이너 Transform
    public float shakeDuration_V = 0.1f; // 지진 지속 시간
    public float shakeDuration_M = 0.1f; // 지진 지속 시간
    public float shakeMagnitude = 0.3f; // 지진 효과 크기

    private Vector3 originalPosition_V; // 가상카메라 원래 위치
    private Vector3 originalPosition_M; // 메인카메라 원래 위치
    private float elapsedShakeTime = 0f; // 경과된 지진 시간

    public void Shake()
    {
        StartCoroutine(ShakeCamera());
    }

    // 카메라를 흔들리게 하는 코루틴
    private IEnumerator ShakeCamera()
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        originalPosition_V = cameraTransform.localPosition;
        originalPosition_M = mainCam.localPosition;
        elapsedShakeTime = 0f;

        while (elapsedShakeTime < shakeDuration_V)
        {
            // 무작위한 위치로 카메라를 이동
            Vector3 randomShake_V = Random.insideUnitSphere * shakeMagnitude;
            cameraTransform.localPosition = originalPosition_V + randomShake_V;

            // 경과된 지진 시간을 업데이트
            elapsedShakeTime += Time.deltaTime;

            yield return null; // 한 프레임 대기
        }

        // 지진 효과가 종료되면 카메라를 원래 위치로 복귀시킴
        cameraTransform.localPosition = originalPosition_V;


        elapsedShakeTime = 0f;

        while (elapsedShakeTime < shakeDuration_M)
        {
            // 메인캠
            Vector3 randomShake_M = Random.insideUnitSphere * shakeMagnitude;
            mainCam.localPosition = originalPosition_M + randomShake_M;

            // 경과된 지진 시간을 업데이트
            elapsedShakeTime += Time.deltaTime;

            yield return null; // 한 프레임 대기
        }
    }
}
