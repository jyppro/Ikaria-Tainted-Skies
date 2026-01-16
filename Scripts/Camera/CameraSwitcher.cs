using UnityEngine;
using Cinemachine;
using UnityEngine.Playables;

public class CameraSwitcher : MonoBehaviour
{
    public CinemachineBrain cinemachineBrain;
    public CinemachineVirtualCameraBase[] virtualCameras;
    private int currentCameraIndex = 0;
    public PlayableDirector timelineDirector;
    public GameObject cameraContainer;
    public GameObject Player;
    public int CurrentChapter;
    private bool isFinish = false;

    private void Start()
    {
        // 클리어한 챕터 정보를 읽어옴
        CurrentChapter = GameDataManager.GetClearedChapter();
        Player = GameObject.FindGameObjectWithTag("Player");
        cameraContainer = GameObject.Find("CameraContainer");
        Player.GetComponent<PlayerMovement>().enabled = false;
        cameraContainer.SetActive(false);
        
        // 초기화면에 첫 번째 가상 카메라를 활성화합니다.
        SwitchToCamera(currentCameraIndex);
    }

    private void Update()
    {
        // 진행중인 챕터가 존재하지 않을 경우
        if (CurrentChapter < 1)
        {
            if (Input.GetMouseButtonDown(0) && isFinish == false)
            {
                // 다음 가상 카메라로 전환
                currentCameraIndex++;
                SwitchToCamera(currentCameraIndex);
                if (timelineDirector && isFinish == false) { StartTimeline(); }
            }

            if (isFinish)
            {
                cameraContainer.SetActive(true);
                Player.GetComponent<PlayerMovement>().enabled = true;
            }
        }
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
            // 모든 가상 카메라를 비활성화
            for (int i = 0; i < virtualCameras.Length; i++)
            {
                virtualCameras[i].Priority = 0;
            }

            isFinish = true;
        }

        // Cinemachine 브레인을 강제로 업데이트하여 전환이 즉시 적용되도록 합니다.
        cinemachineBrain.enabled = false;
        cinemachineBrain.enabled = true;
    }

    private void StartTimeline()
    {
        // 가상 카메라를 활성화하여 원하는 시점에서의 시점 정보를 적용합니다.
        // 타임라인을 실행합니다.
        timelineDirector.Play();
    }
}
