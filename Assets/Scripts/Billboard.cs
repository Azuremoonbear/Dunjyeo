using UnityEngine;

// 'Billboard'는 광고판처럼 항상 정면을 바라본다는 뜻입니다.
public class Billboard : MonoBehaviour
{
    private Transform mainCameraTransform;

    void Start()
    {
        // 1. 게임 시작 시 'Main Camera'를 찾아서 그 Transform을 저장
        mainCameraTransform = Camera.main.transform;
    }

    void LateUpdate()
    {
        // 2. 매 프레임, 카메라와 '같은 방향'을 바라보도록 자신을 회전
        //    (LateUpdate를 써야 카메라 이동 후 회전하므로 떨림이 없음)
        transform.LookAt(transform.position + mainCameraTransform.forward);
    }
}