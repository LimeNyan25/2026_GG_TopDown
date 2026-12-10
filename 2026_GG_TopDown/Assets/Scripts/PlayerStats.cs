
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public GameObject uiCanvas;
    public GameObject gameOverPanel;

    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        // 게임 시작 시 패널 숨기기
        gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        Debug.Log("게임오버 실행!");

        // 인게임 UI 캔버스 끄기
        uiCanvas.SetActive(false);

        // 게임오버 패널 켜기
        gameOverPanel.SetActive(true);

        // 게임 정지
        Time.timeScale = 0f;

        Debug.Log("게임오버 패널 활성화 상태: " + gameOverPanel.activeInHierarchy);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameData.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // [추가] 타이틀 씬으로 이동
    public void GoToTitle()
    {
        Time.timeScale = 1f;
        GameData.Reset();
        SceneManager.LoadScene("Title");
    }
}
