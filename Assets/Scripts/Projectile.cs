using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damageAmount = 25; // 이 발사체가 입힐 데미지

    // 1. Rigidbody가 무언가와 '충돌'했을 때 호출되는 함수 (물리적 충돌)
    void OnCollisionEnter(Collision collision)
    {
        // Debug.Log("무언가에 부딪힘: " + collision.gameObject.name);

        // 2. 부딪힌 물체의 태그(Tag)가 "Enemy"인지 확인
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 3. 적이 맞다면, 적의 EnemyHealth 스크립트를 가져옴
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();

            // 4. EnemyHealth 스크립트가 존재한다면 (안전장치)
            if (enemyHealth != null)
            {
                // 5. 적의 TakeDamage 함수를 호출하여 데미지를 입힘
                enemyHealth.TakeDamage(damageAmount);
            }
        }

        // 6. (중요) 적이든, 벽이든, 바닥이든 상관없이
        //    무언가에 부딪히면 발사체(자기 자신)를 즉시 파괴(삭제)
        Destroy(gameObject);
    }
}