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

    [Header("발사 설정")]
    public GameObject projectilePrefab; // 발사할 물체 (StoneProjectile 프리팹)
    public Transform firePoint;         // 발사 지점 (FirePoint 오브젝트)
    public float projectileSpeed = 50f; // 발사체 속도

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
        // 1. 발사 시도 (기존 로직 수정)
        if (Input.GetMouseButtonDown(0)) // 마우스 왼쪽 클릭을 누르면
        {
            // --- T키 테스트 로직을 이 안으로 옮기고 수정 ---
            if (currentAmmo > 0)
            {
                Fire(); // 발사 함수 실행
            }
            else
            {
                Debug.Log("탄약 없음!");
                // (옵션) "찰칵" 같은 빈 발사 소리 재생
            }
            // --- 여기까지 수정 ---
        }

        // --- 3. 물건 줍기 로직 (여기부터 통째로 추가) ---
        if (Input.GetKeyDown(KeyCode.E)) // 'E' 키를 눌렀을 때
        {
            TryPickupItem();
        }
    }

    // [발사 함수]
    void Fire()
    {
        // 1. 탄약 소모 및 속도 갱신
        currentAmmo--;
        UpdateSpeed(); // 탄약이 0이 되었는지 확인
        Debug.Log("발사! 남은 탄약: " + currentAmmo);

        // 2. 발사체 생성
        // projectilePrefab을 firePoint의 위치와 회전값으로 생성
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

        // 3. 발사체에 힘 가하기
        // 생성된 발사체의 Rigidbody 컴포넌트를 찾아서
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        
        // firePoint의 정면 방향(forward)으로 힘을 가함
        rb.AddForce(firePoint.forward * projectileSpeed, ForceMode.VelocityChange);
        
        // (옵션) 발사체가 3초 뒤에 자동으로 파괴되게 설정
        Destroy(projectile, 3.0f);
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
}