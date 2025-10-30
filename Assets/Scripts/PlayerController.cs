using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public int currentAmmo = 0;
    public float normalSpeed = 5.0f;
    public float fastSpeed = 8.0f; // 탄약 0일 때의 속도
    
    [Header("상호작용 설정")]
    public float pickupDistance = 3.0f; // 아이템을 주울 수 있는 최대 거리
    public Camera playerCamera; // 플레이어의 1인칭 카메라 (PlayerMovement에서 쓸 것과 동일)

    private PlayerMovement playerMovement; // 이동 스크립트 참조

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        UpdateSpeed();

        // 만약 playerCamera가 비어있다면, 자식에서 찾아옴
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    void Update()
    {
        // 1. 발사 시도
        if (Input.GetMouseButtonDown(0))
        {
            if (currentAmmo > 0)
            {
                Fire(); // 발사 함수 실행
                currentAmmo--;
                UpdateSpeed(); // 탄약이 0이 되었는지 확인
            }
            else
            {
                // (소리) "찰칵" 같은 빈 발사 소리 재생
            }
        }

        // [임시 테스트 코드] T키로 탄약 0/10 토글
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (currentAmmo == 0)
            {
                currentAmmo = 10; // 0이면 10으로
            }
            else
            {
                currentAmmo = 0; // 10이면 0으로
            }

            UpdateSpeed(); // 속도 즉시 갱신
            Debug.Log("테스트: 탄약 " + currentAmmo + "로 변경"); // 콘솔에 로그
        }

        // --- 3. 물건 줍기 로직 (여기부터 통째로 추가) ---
        if (Input.GetKeyDown(KeyCode.E)) // 'E' 키를 눌렀을 때
        {
            TryPickupItem();
        }
    }

    // [아이템 줍기 시도 함수]
    void TryPickupItem()
    {
        // 카메라의 중앙에서(transform.position)
        // 카메라의 정면으로(transform.forward)
        // pickupDistance(3미터) 만큼 광선(Ray)을 쏨
        
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit; // 광선에 맞은 물체의 정보

        // Physics.Raycast()는 광선이 어딘가에 '부딪혔다면' true를 반환
        if (Physics.Raycast(ray, out hit, pickupDistance))
        {
            // 광선에 맞은 물체의 태그(Tag)가 "AmmoItem"인지 확인
            if (hit.collider.CompareTag("AmmoItem"))
            {
                Debug.Log("아이템을 주웠습니다!");
                
                // 1. 탄약 추가
                AddAmmo(1);

                // 2. 맞은 아이템(게임오브젝트)을 파괴(삭제)
                Destroy(hit.collider.gameObject);
            }
        }
    }

    // 2. 탄약 획득
    public void AddAmmo(int amount)
    {
        currentAmmo += amount;
        UpdateSpeed(); // 속도를 다시 원래대로
        Debug.Log("현재 탄약: " + currentAmmo);
    }

    // 3. 속도 조절 함수
    void UpdateSpeed()
    {
        if (currentAmmo == 0)
        {
            playerMovement.SetSpeed(fastSpeed); // 이동 스크립트에 빠른 속도 전달
        }
        else
        {
            playerMovement.SetSpeed(normalSpeed); // 기본 속도 전달
        }
    }

    void Fire()
    {
        // Instantiate로 물건 발사하는 로직...
    }
}