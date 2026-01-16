using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Camera _camera;
    CharacterController _controller;
    public LayerMask _fieldLayer;

    public float speed;
    public float runSpeed;
    //카메라 x축 회전값 받아와서 charRot에 저장
    public float charRot;
    public static bool gliding;
    public float glidSpeed;
    public float descentSpeed;
    public float verticalSpeed;
    public float gravity;
    public float jumpHeight;
    public float flyTime;
    public float endTime;

    public bool fly; // 날기 여부 체크
    public bool blockMove; // 움직임 제어
    public static bool toggleCameraRotation; // 둘러보기 키 활성화
    public float smoothness = 10f;
    [HideInInspector] public StaminaController _staminaController;



    private Animator animator;


    void Start() 
    {
        animator = GetComponent<Animator>();
        _staminaController = GetComponent<StaminaController>();
        _camera = Camera.main;
        _controller = this.GetComponent<CharacterController>();
    }

    void Update()
    {
        if (!Interaction.Isinteract)
        {
            //카메라 둘러보기
            if (Input.GetKey(KeyCode.LeftAlt))
            {
                toggleCameraRotation = true; //둘러보기 활성화
            }
            else
            {
                toggleCameraRotation = false; // 둘러보기 비활성화
            }

        // if(!_staminaController.playerStamina.Equals(0f))
        // {
            //활공 활성화
            if (Input.GetKey(KeyCode.LeftShift) && !IsCheckGrounded())
            {
                Gliding(); //활공
                animator.SetBool("isFly", true);
                verticalSpeed = 0f;
            }
            else if (Input.GetKey(KeyCode.LeftControl) && !IsCheckGrounded())
            {
                Descent();
            }
            else
            {
                gliding = false;
                ApplyGravity();
                InputMovement();
                if (_camera.fieldOfView > 60)
                _camera.fieldOfView -= Time.deltaTime * 30;
            }

            //점프 적용
            if (Input.GetKeyDown("space"))
            {
                Jump();
                animator.SetBool("isFly", true);
            }
        // }
        // else
        // {
        //     ApplyGravity();
        //     InputMovement();
        // }
        }
        else
        {
            toggleCameraRotation = true; //둘러보기 활성화
        }
    }

    void LateUpdate()
    {
        if (toggleCameraRotation != true)
        {
            if (Input.GetKey(KeyCode.LeftShift) && !IsCheckGrounded()){
                Vector3 playerRotate = Vector3.Scale(_camera.transform.forward, new Vector3(1, 1, 1));
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(playerRotate), Time.deltaTime * smoothness);
            }
            else
            {
                Vector3 playerRotate = Vector3.Scale(_camera.transform.forward, new Vector3(1, 0, 1));
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(playerRotate), Time.deltaTime * smoothness);
            }
        }
    }

    void InputMovement()
    {
        Vector3 moveDirection;
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        moveDirection = forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal");
        _controller.Move(moveDirection.normalized * speed * Time.deltaTime);
        if(moveDirection != Vector3.zero)
        {
            animator.SetBool("isFly", true);
        }
    }

    //중력
    void ApplyGravity()
    {
        //중력에 의해 수직 속도가 감소하도록 합니다.
        verticalSpeed += gravity * Time.deltaTime;

        // 캐릭터를 아래로 이동시킵니다.
        Vector3 moveVector = new Vector3(0f, verticalSpeed, 0f);
        _controller.Move(moveVector * Time.deltaTime);

        // 최대 속도 제어
        if(verticalSpeed <= -10.0f)
        {
            verticalSpeed = -5.0f;
        }

        // 바닥에 닿았을 때 수직 속도를 리셋합니다.
        if (_controller.isGrounded)
        {
            _staminaController.Regenerate();
            animator.SetBool("isFly", false);
            verticalSpeed = 0f;
        }
    }

    public bool IsCheckGrounded() //레이어에 그라운드를 추가 후 맵 지면에 레이어 설정해야됨
    {
        // IsGrounded가 true라면 Raycast를 사용하지 않고 판정 종료
        if (IsJumping()) return true;

        // 발사하는 광선의 초기 위치와 방향
        var ray = new Ray(this.transform.position + Vector3.up * 0.1f, Vector3.down);

        // 탐색 거리
        var maxDistance = 3.0f;
        // 광선 디버그 용도
        Debug.DrawRay(transform.position + Vector3.up * 0.1f, Vector3.down * maxDistance, Color.red);
        // Raycast의 hit 여부로 판정
        // 지상에만 충돌로 레이어를 지정
        return Physics.Raycast(ray, maxDistance);
    }

    private bool IsJumping() 
    {
        // IsGrounded가 true라면 Raycast를 사용하지 않고 판정 종료
        if (_controller.isGrounded) return true;

        // 발사하는 광선의 초기 위치와 방향
        var ray = new Ray(this.transform.position + Vector3.up * 0.1f, Vector3.down);

        // 탐색 거리
        var maxDistance = 1.0f;
        // 광선 디버그 용도
        Debug.DrawRay(transform.position + Vector3.up * 0.1f, Vector3.down * maxDistance, Color.red);
        // Raycast의 hit 여부로 판정
        // 다른 오브젝트에 닿으면 True를 반환
        return Physics.Raycast(ray, maxDistance);
    }

    void Jump()
    {
        // 수직 속도에 점프의 높이를 적용하여 점프
        verticalSpeed = Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(gravity));
        _staminaController.StaminaFly();
    }

    void Descent()
    {
        verticalSpeed += descentSpeed * Time.deltaTime;
        Vector3 moveVector = new Vector3(0f, verticalSpeed, 0f);
        _controller.Move(moveVector * Time.deltaTime);
    }

    void Gliding()
    {
        gliding = true;

        Vector3 moveDirection;

        Vector3 forward = transform.TransformDirection(Vector3.forward);

        // 키를 누르고 있으면 자동으로 전진
        moveDirection = forward;

        charRot = CameraMovement.rotX;

        if(charRot >= 0f)
        {
            runSpeed = Mathf.Lerp(runSpeed, Mathf.Clamp(charRot, 100f, 120.0f), 0.1f);
            _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, 80.0f, 0.1f);
        }
        _controller.Move(moveDirection.normalized * runSpeed * Time.deltaTime);
        _staminaController.StaminaGlid();
    }
}