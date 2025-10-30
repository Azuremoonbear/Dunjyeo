using UnityEngine;
using TMPro; // TextMeshPro를 사용하기 위해 필수!

public class UIManager : MonoBehaviour
{
    // [Inspector]에 연결할 UI 텍스트
    public TextMeshProUGUI playerHealthText;
    
    // (나중에 추가) public TextMeshProUGUI ammoText;

    // PlayerHealth 스크립트가 이 함수를 호출하여 UI를 업데이트
    public void UpdatePlayerHealth(int current, int max)
    {
        if (playerHealthText != null)
        {
            playerHealthText.text = "HP: " + current + " / " + max;
            
            // (팁) C# 6.0 이상을 쓴다면 이게 더 깔끔합니다.
            // playerHealthText.text = $"HP: {current} / {max}";
        }
    }
}