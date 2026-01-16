using UnityEngine;
using UnityEngine.UI;

public class DecibelSystem : MonoBehaviour
{
    public Slider decibelSlider;
    public float moveIncreaseRate; // 증가 속도
    public float flyIncreaseRate; //나는 증가 속도
    public float decreaseRate; // 감소 속도
    public float maxDecibel; // 최대 데시벨
    public Image fillImage;

    private float currentDecibel = 0.0f;

    void Update()
    {
        // 키 입력을 받아 게이지 증가
        if (Input.GetKey(KeyCode.W))
        {
            currentDecibel += moveIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        } else if (Input.GetKey(KeyCode.A))
        {
            currentDecibel += moveIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            currentDecibel += moveIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            currentDecibel += moveIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }
        else if (Input.GetKey(KeyCode.LeftShift))
        {
            currentDecibel += moveIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }
        // 시간이 지남에 따라 게이지 감소
        else
        {
            currentDecibel -= decreaseRate * Time.deltaTime;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }

        if (Input.GetKeyDown(KeyCode.Space)){
            currentDecibel += flyIncreaseRate;
            currentDecibel = Mathf.Clamp(currentDecibel, 0.0f, maxDecibel);
        }

        // 슬라이더의 값
        float sliderValue = decibelSlider.value;

        // 색상 변경
        if (sliderValue <= 0.5f)
        {
            // 초록색
            fillImage.color = Color.green;
        }
        else if (sliderValue <= 0.7f)
        {
            // 노란색
            fillImage.color = Color.yellow;
        }
        else if (sliderValue <= 0.9f)
        {
            // 주황색
            fillImage.color = new Color(1.0f, 0.5f, 0.0f); // 주황색 RGB 값
        }
        else
        {
            // 빨간색
            fillImage.color = Color.red;
        }

        // fill amount 설정
        fillImage.fillAmount = sliderValue;

        // UI에 반영
        UpdateDecibelUI();
    }

    void UpdateDecibelUI()
    {
        // UI 슬라이더 업데이트
        decibelSlider.value = currentDecibel / maxDecibel;
    }
}
