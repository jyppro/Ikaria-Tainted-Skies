using UnityEngine;
using Cinemachine;
using UnityEngine.Playables;

public class TimeLinePlayer : MonoBehaviour
{
    public CinemachineBrain cinemachineBrain;
    public CinemachineVirtualCameraBase[] virtualCameras;
    private int currentCameraIndex = 0;
    public PlayableDirector timelineDirector;
    public GameObject cameraContainer;
    public GameObject Player;

    private void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        cameraContainer = GameObject.Find("CameraContainer");
        
        // 초기화면에 첫 번째 가상 카메라를 활성화합니다.
        SwitchToCamera(currentCameraIndex);
    }

    private void SwitchToCamera(int cameraIndex)
{
    // 현재 활성화된 가상 카메라를 비활성화합니다.
    if (cinemachineBrain.ActiveVirtualCamera != null)
    {
        cinemachineBrain.ActiveVirtualCamera.Priority = 0;
    }

    if (cameraIndex < virtualCameras.Length)
    {
        // 선택한 가상 카메라를 활성화합니다.
        virtualCameras[cameraIndex].Priority = 1;
    }
    else
    {
        cameraContainer.SetActive(true);
        Player.GetComponent<PlayerMovement>().enabled = true;
    }

    // Cinemachine 브레인을 강제로 업데이트하여 전환이 즉시 적용되도록 합니다.
    cinemachineBrain.enabled = false;
    cinemachineBrain.enabled = true;
}


    public void StartTimeline()
    {
        // 타임라인 실행
        timelineDirector.Play();
    }
}
