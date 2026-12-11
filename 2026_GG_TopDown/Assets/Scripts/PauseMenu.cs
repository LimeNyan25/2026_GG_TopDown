
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;

    // [추가] 일시정지 중 숨길 게임 UI
    public GameObject uiPanel;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (panel.activeSelf)
            {
                Resume();
            }
            else if (Time.timeScale > 0f)
            {
                // [추가] 기존 게임 UI 끄기
                uiPanel.SetActive(false);

                // 일시정지 패널 켜기
                panel.SetActive(true);

                Time.timeScale = 0f;
            }
        }
    }

    public void Resume()
    {
        // 일시정지 패널 끄기
        panel.SetActive(false);

        // [추가] 기존 게임 UI 다시 켜기
        uiPanel.SetActive(true);

        Time.timeScale = 1f;
    }
}
