using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public int attackDamage = 10;
    public float attackRate = 3.0f; // 공격 주기 (3초)

    private float nextAttackTime = 0f; // 다음 공격이 가능한 시간
    private bool playerInRange = false; // 플레이어가 범위 내에 있는지
    private PlayerHealth playerHealthScript; // 플레이어의 체력 스크립트 참조

    // 1. 범위 감지 (Trigger 사용)
    
    // 무언가 내 트리거 범위에 들어왔을 때
    void OnTriggerEnter(Collider other)
    {
        // 들어온 것이 "Player" 태그를 가졌다면
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            
            // 플레이어의 체력 스크립트를 미리 저장해둠
            playerHealthScript = other.GetComponent<PlayerHealth>();
        }
    }

    // 범위에서 나갔을 때
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerHealthScript = null; // 참조 해제
        }
    }
    
    // 2. 공격 쿨다운 및 실행 (Update 사용)
    void Update()
    {
        // 플레이어가 범위 안에 있고(playerInRange)
        // 현재 시간이 다음 공격 가능 시간(nextAttackTime)을 지났다면
        if (playerInRange && Time.time >= nextAttackTime)
        {
            // 공격 실행
            Attack();
            
            // 다음 공격 시간 설정 (현재 시간 + 3초)
            nextAttackTime = Time.time + attackRate;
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