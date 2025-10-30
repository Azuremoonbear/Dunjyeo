using System.Collections; // Coroutine을 위해 필요
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public float healthRegenTime = 10.0f; // 회복 주기 (10초)
    public int healthRegenAmount = 1;      // 회복량 (1)

    void Start()
    {
        currentHealth = maxHealth;
        
        // 게임이 시작되면 체력 회복 코루틴을 바로 시작
        StartCoroutine(RegenerateHealth());
    }

    IEnumerator RegenerateHealth()
    {
        // 이 코루틴은 플레이어가 살아있는 동안 계속 반복됩니다.
        while (true)
        {
            // 1. healthRegenTime(10초)만큼 기다립니다.
            yield return new WaitForSeconds(healthRegenTime);

            // 2. 10초가 지나면 체력을 회복합니다.
            if (currentHealth < maxHealth)
            {
                currentHealth += healthRegenAmount;
                
                // (중요) 최대 체력을 넘지 않도록 보정
                if (currentHealth > maxHealth)
                {
                    currentHealth = maxHealth;
                }
                
                // (옵션) UI 업데이트, 회복 이펙트 재생 등
                // Debug.Log("체력 1 회복! 현재 체력: " + currentHealth);
            }
        }
    }
    
    // 적에게 맞았을 때 호출될 함수 (이전 단계에서 만듦)
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // 씬 재시작 로직...
    }
}