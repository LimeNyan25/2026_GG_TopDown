using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMove : MonoBehaviour
{
    public string sceneName;
    public bool resetData;   // sceneName 줄 아래에 추가

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { Go(); }
    }
    public void Go()
    {
        if (resetData) { GameData.Reset(); }   // 이 줄 추가
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
