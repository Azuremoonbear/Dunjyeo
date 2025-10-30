using UnityEngine;

// CharacterController가 꼭 필요하다고 명시
[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public int attackDamage = 10;
    public float attackRate = 3.0f; // 공격 주기 (3초)
    public float attackRange = 2.0f; // 스크립트 기반 공격 범위

    [Header("추격 설정")]
    public float followRange = 15.0f; // 플레이어를 감지하는 범위
    public float moveSpeed = 3.0f;    // 적의 이동 속도

    private float nextAttackTime = 0f; // 다음 공격이 가능한 시간
    private Transform playerTransform; // 플레이어의 Transform을 저장할 변수
    private PlayerHealth playerHealthScript; // 플레이어의 체력 스크립트 참조
    private CharacterController controller; // CharacterController 컴포넌트

    void Start()
    {
        // 1. (중요) 게임 시작 시 "Player" 태그를 가진 오브젝트를 찾아 저장
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerHealthScript = player.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogError("EnemyAI: 'Player' 태그를 가진 플레이어를 찾을 수 없습니다!");
        }

        // 2. CharacterController 컴포넌트를 가져옴
        controller = GetComponent<CharacterController>();
    }
    
    void Update()
    {
        // 플레이어가 없으면 아무것도 안 함
        if (playerTransform == null) return;

        // (핵심) 적과 플레이어 사이의 거리를 계산
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        // [추격 로직] 플레이어가 '추격 범위' 안에 들어왔다면
        if (distanceToPlayer <= followRange)
        {
            // 3. (중요) 플레이어를 바라보게 회전 (Y축으로만)
            Vector3 targetDirection = playerTransform.position - transform.position;
            targetDirection.y = 0; // 위아래로 고개를 쳐들거나 숙이지 않게
            Quaternion lookRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f); // 부드럽게 회전

            // 4. [공격 로직] 플레이어가 '공격 범위' 밖이라면 -> 이동
            if (distanceToPlayer > attackRange)
            {
                // 플레이어 방향으로 이동
                Vector3 move = transform.forward * moveSpeed;
                controller.SimpleMove(move);
            }
            // 5. [공격 로직] 플레이어가 '공격 범위' 안이라면 -> 공격
            else if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackRate;
            }
        }
    }

    void Attack()
    {
        // (옵션) 적의 공격 애니메이션, 사운드 재생
        // Debug.Log("적이 플레이어를 공격!");
        
        // 플레이어 스크립트가 존재한다면(안전장치) 데미지를 입힘
        if (playerHealthScript != null)
        {
            playerHealthScript.TakeDamage(attackDamage);
        }
    }
}