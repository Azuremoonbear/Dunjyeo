using UnityEngine;
using UnityEngine.SceneManagement; // 씬 관리를 위해 필수!

public class MainMenu : MonoBehaviour
{
    // 이 함수를 버튼이 호출할 것입니다.
    // public으로 선언해야 Inspector에서 보입니다.
    public void LoadGameScene()
    {
        // "GameScene"이라는 이름의 씬을 불러옵니다.
        // 여기에 실제로 이동할 씬의 파일 이름을 정확히 입력해야 합니다.
        SceneManager.LoadScene("StageScene1"); 
    }

    // (참고) 게임 종료 버튼용
    public void QuitGame()
    {
        Debug.Log("게임 종료!");
        Application.Quit();
    }
}