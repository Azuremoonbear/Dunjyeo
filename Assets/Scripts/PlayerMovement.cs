using UnityEngine;

// 이 스크립트는 'CharacterController' 컴포넌트가
// 같은 오브젝트에 반드시 존재해야 한다고 명시합니다.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    // --- 변수 설정 ---
    
    // [Inspector] public 변수
    [Header("카메라와 마우스 설정")]
    public Transform playerCamera; // 1인칭 시점 카메라
    public float mouseSensitivity = 100f; // 마우스 감도

    [Header("이동 속도")]
    public float currentSpeed = 5.0f; // 현재 이동 속도 (이 값을 PlayerController가 변경)

    [Header("점프 및 중력")]
    public float jumpHeight = 1.5f; // 점프 높이 (Inspector에서 조절 가능)

    // [Private] 내부 계산용 변수
    private CharacterController controller;
    private float gravity = -9.81f; // 중력값
    private Vector3 playerVelocity; // 중력이 적용된 속도
    private float xRotation = 0f; // 카메라의 상하 회전값 저장

    // --- 초기화 ---
    void Start()
    {
        // CharacterController 컴포넌트를 자동으로 찾아옴
        controller = GetComponent<CharacterController>();

        // 게임 시작 시 마우스 커서를 숨기고 잠금
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // --- 매 프레임 실행 ---
    void Update()
    {
        // 1. 땅에 닿았는지 확인
        // (isGrounded는 controller.isGrounded 값입니다)
        bool isGrounded = controller.isGrounded; 
        if (isGrounded && playerVelocity.y < 0)
        {
            // 땅에 닿아있다면 중력 속도를 리셋 (계속 떨어지지 않게)
            playerVelocity.y = -2f; 
        }

        // 중력 계산
        playerVelocity.y += gravity * Time.deltaTime;
        // 중력에 의한 이동 적용
        controller.Move(playerVelocity * Time.deltaTime);


        // 2. WASD 키보드 입력 (이동)
        float xInput = Input.GetAxis("Horizontal"); // A, D 키
        float zInput = Input.GetAxis("Vertical");   // W, S 키

        // 이동 방향 계산 (플레이어가 바라보는 방향 기준)
        Vector3 moveDirection = transform.right * xInput + transform.forward * zInput;

        // 실제 이동 (속도와 Time.deltaTime 적용)
        controller.Move(moveDirection * currentSpeed * Time.deltaTime);

        // 3. 점프 입력 (Spacebar)
        // (Input.GetButtonDown("Jump")는 기본적으로 Spacebar입니다)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 점프! (물리학 공식: v = sqrt(h * -2 * g))
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 4. 중력 계산 (항상 적용)
        playerVelocity.y += gravity * Time.deltaTime;
        
        // 5. 중력/점프에 의한 '수직' 이동 적용
        controller.Move(playerVelocity * Time.deltaTime);

        // 3. 마우스 입력 (시점 회전)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity; // <-- Time.deltaTime 삭제
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity; // <-- Time.deltaTime 삭제

        // 상하(Up/Down) 회전 - 카메라만
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 좌우(Left/Right) 회전 - 플레이어 몸 전체
        transform.Rotate(Vector3.up * mouseX);

        // 상하(Up/Down) 회전 - 카메라만
        xRotation -= mouseY; // 마우스를 올리면 카메라가 내려가는 것을 방지
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 0~360도 회전 방지
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 좌우(Left/Right) 회전 - 플레이어 몸 전체
        transform.Rotate(Vector3.up * mouseX);
    }

    // --- 외부 스크립트 호출용 함수 ---
    
    // PlayerController 스크립트가 이 함수를 호출하여 속도를 변경합니다.
    public void SetSpeed(float newSpeed)
    {
        currentSpeed = newSpeed;
    }
}