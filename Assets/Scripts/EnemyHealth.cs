using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("UI 설정")]
    public Slider healthSlider; // 적의 체력 바 슬라이더

    public int maxHealth = 50; // 적의 최대 체력
    private int currentHealth;

    // 1. 게임 시작 시 체력을 최대로 설정
    void Start()
    {
        currentHealth = maxHealth;

        // 체력 바를 100% (1)로 초기화
        if (healthSlider != null)
        {
            healthSlider.value = 1f; // 1f = 100%
        }
    }

    // 2. 데미지를 받는 함수 (이 함수를 발사체가 호출할 것임)
    //    public으로 선언해야 외부(발사체)에서 접근 가능
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("적 체력: " + currentHealth);

        // 체력 바의 값을 현재 체력 비율로 업데이트
        if (healthSlider != null)
        {
            // (float)를 써서 정수(current)를 실수(max)로 나눠 비율을 계산
            healthSlider.value = (float)currentHealth / (float)maxHealth;
        }

        // 3. 체력이 0 이하가 되면 죽음
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 4. 죽었을 때 실행될 함수
    private void Die()
    {
        Debug.Log("적이 처치되었습니다.");
        
        // (옵션) 여기에 폭발 이펙트나 사운드 재생 코드를 나중에 추가
        
        // 이 게임 오브젝트(적)를 씬에서 파괴(삭제)
        Destroy(gameObject);
    }
}